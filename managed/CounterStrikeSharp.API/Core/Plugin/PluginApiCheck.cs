using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Core.Plugin;

/// <summary>
/// Looks up every CounterStrikeSharp.API type and member a plugin was compiled against, before any of
/// its code runs. Without this a member that does not exist here (the plugin was built against a newer
/// or a different CounterStrikeSharp) shows up only when the method using it is first called, possibly
/// hours later, as a MissingMethodException in the middle of a round.
/// </summary>
internal static class PluginApiCheck
{
    private const string ApiName = "CounterStrikeSharp.API";

    internal sealed record Result(Version? BuiltAgainst, IReadOnlyList<string> Missing);

    /// <summary>Logs the members <paramref name="plugin"/> needs and this API does not have. Never throws.</summary>
    public static Result? Report(ILogger logger, Assembly plugin, string name)
    {
        try
        {
            var result = Check(plugin);
            if (result.Missing.Count > 0) logger.LogWarning("{Report}", Format(name, result, Api.GetReleaseVersion()));
            return result;
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Could not check which API members {Plugin} uses", name);
            return null;
        }
    }

    internal static string Format(string name, Result result, string version)
    {
        const int Shown = 10;
        var count = result.Missing.Count;
        var lines = new List<string>
        {
            $"Plugin {name} uses {count} CounterStrikeSharp API member{(count == 1 ? "" : "s")} that v{version} does not have." +
            " The parts of the plugin that use them will fail:",
        };
        lines.AddRange(result.Missing.Take(Shown).Select(member => "    " + member));
        if (count > Shown) lines.Add($"    and {count - Shown} more");

        // 1.0.0 is a local build without a version number.
        var built = result.BuiltAgainst is { } v && v != new Version(1, 0, 0, 0) ? $"It was built against API {v.ToString(3)}. " : "";
        lines.Add($"  {built}Update CounterStrikeSharp, or use a release of the plugin made for this version.");
        return string.Join('\n', lines);
    }

    internal static unsafe Result Check(Assembly plugin)
    {
        if (!plugin.TryGetRawMetadata(out var blob, out var length)) return new Result(null, Array.Empty<string>());

        var reader = new MetadataReader(blob, length);
        var api = default(AssemblyReferenceHandle);
        Version? builtAgainst = null;
        foreach (var handle in reader.AssemblyReferences)
        {
            var reference = reader.GetAssemblyReference(handle);
            if (!reader.StringComparer.Equals(reference.Name, ApiName)) continue;
            api = handle;
            builtAgainst = reference.Version;
            break;
        }

        if (api.IsNil) return new Result(null, Array.Empty<string>());

        var module = plugin.ManifestModule;
        var missing = new SortedSet<string>(StringComparer.Ordinal);
        var missingTypes = new HashSet<TypeReferenceHandle>();

        foreach (var handle in reader.TypeReferences)
        {
            if (!IsFromApi(reader, handle, api)) continue;
            try
            {
                module.ResolveType(MetadataTokens.GetToken(handle));
            }
            catch (TypeLoadException)
            {
                missingTypes.Add(handle);
                missing.Add(TypeName(reader, handle));
            }
            catch (Exception)
            {
                // Something other than a missing API type (a dependency that does not load): reported elsewhere.
            }
        }

        foreach (var handle in reader.MemberReferences)
        {
            var member = reader.GetMemberReference(handle);
            var parent = ParentType(reader, member.Parent);
            if (parent.IsNil || missingTypes.Contains(parent) || !IsFromApi(reader, parent, api)) continue;
            try
            {
                if (member.GetKind() == MemberReferenceKind.Field)
                {
                    // ResolveMember reports a missing field as a bad token, the same as one it cannot handle.
                    if (MissingField(reader, member, module.ResolveType(MetadataTokens.GetToken(parent))) is { } description)
                        missing.Add(description);
                    continue;
                }

                module.ResolveMember(MetadataTokens.GetToken(handle));
            }
            catch (MissingMemberException ex)
            {
                missing.Add(Describe(reader, parent, member, ex));
            }
            catch (Exception)
            {
                // Generic instantiations over the plugin's own type parameters cannot be resolved without
                // their context, and a signature may name a type from a dependency that does not load.
            }
        }

        return new Result(builtAgainst, missing.ToList());
    }

    /// <summary>The runtime wants a field with that name and exactly that type on that class.</summary>
    private static unsafe string? MissingField(MetadataReader reader, MemberReference member, Type type)
    {
        var name = reader.GetString(member.Name);
        var expected = member.DecodeFieldSignature(TypeNames.Instance, null);
        var field = type.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static |
                                        BindingFlags.Instance | BindingFlags.FlattenHierarchy);
        var description = $"{expected} {type.FullName}.{name}";
        if (field == null) return description;

        if (!field.Module.Assembly.TryGetRawMetadata(out var blob, out var length)) return null;
        var definition = new MetadataReader(blob, length)
            .GetFieldDefinition((FieldDefinitionHandle)MetadataTokens.EntityHandle(field.MetadataToken));
        return definition.DecodeSignature(TypeNames.Instance, null) == expected ? null : description + " (has another type here)";
    }

    /// <summary>Writes the type of a field as text, the same way for both assemblies.</summary>
    private sealed class TypeNames : ISignatureTypeProvider<string, object?>
    {
        public static readonly TypeNames Instance = new();

        public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

        public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
        {
            var type = reader.GetTypeDefinition(handle);
            var name = reader.GetString(type.Name);
            return type.GetDeclaringType() is { IsNil: false } outer ? GetTypeFromDefinition(reader, outer, rawTypeKind) + "+" + name
                : type.Namespace.IsNil ? name : reader.GetString(type.Namespace) + "." + name;
        }

        public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind) => TypeName(reader, handle);

        public string GetTypeFromSpecification(MetadataReader reader, object? context, TypeSpecificationHandle handle, byte rawTypeKind) =>
            reader.GetTypeSpecification(handle).DecodeSignature(this, context);

        public string GetGenericInstantiation(string type, System.Collections.Immutable.ImmutableArray<string> arguments) =>
            type.Split('`')[0] + "<" + string.Join(", ", arguments) + ">";

        public string GetGenericMethodParameter(object? context, int index) => "!!" + index;
        public string GetGenericTypeParameter(object? context, int index) => "!" + index;
        public string GetArrayType(string element, ArrayShape shape) => element + "[" + new string(',', shape.Rank - 1) + "]";
        public string GetSZArrayType(string element) => element + "[]";
        public string GetByReferenceType(string element) => element + "&";
        public string GetPointerType(string element) => element + "*";
        public string GetPinnedType(string element) => element;
        public string GetModifiedType(string modifier, string unmodified, bool required) => unmodified;
        public string GetFunctionPointerType(MethodSignature<string> signature) =>
            "method(" + string.Join(", ", signature.ParameterTypes) + ") " + signature.ReturnType;
    }

    // The runtime's message quotes the full signature: Method not found: 'Void X.Y.Foo(Int32)'.
    private static string Describe(MetadataReader reader, TypeReferenceHandle parent, MemberReference member, Exception ex)
    {
        var message = ex.Message;
        var start = message.IndexOf('\'');
        var end = message.LastIndexOf('\'');
        return start >= 0 && end > start + 1
            ? message.Substring(start + 1, end - start - 1)
            : TypeName(reader, parent) + "." + reader.GetString(member.Name);
    }

    private static TypeReferenceHandle ParentType(MetadataReader reader, EntityHandle parent)
    {
        if (parent.Kind == HandleKind.TypeReference) return (TypeReferenceHandle)parent;
        if (parent.Kind != HandleKind.TypeSpecification) return default;

        // Member of a generic type: GENERICINST (CLASS | VALUETYPE) <type> ...
        var signature = reader.GetBlobReader(reader.GetTypeSpecification((TypeSpecificationHandle)parent).Signature);
        if (signature.ReadSignatureTypeCode() != SignatureTypeCode.GenericTypeInstance) return default;
        signature.ReadCompressedInteger();
        var type = signature.ReadTypeHandle();
        return type.Kind == HandleKind.TypeReference ? (TypeReferenceHandle)type : default;
    }

    private static bool IsFromApi(MetadataReader reader, TypeReferenceHandle type, AssemblyReferenceHandle api)
    {
        var scope = reader.GetTypeReference(type).ResolutionScope;
        while (scope.Kind == HandleKind.TypeReference)
            scope = reader.GetTypeReference((TypeReferenceHandle)scope).ResolutionScope;
        return scope == api;
    }

    private static string TypeName(MetadataReader reader, TypeReferenceHandle handle)
    {
        var type = reader.GetTypeReference(handle);
        var name = reader.GetString(type.Name);
        if (type.ResolutionScope.Kind == HandleKind.TypeReference)
            return TypeName(reader, (TypeReferenceHandle)type.ResolutionScope) + "+" + name;
        return type.Namespace.IsNil ? name : reader.GetString(type.Namespace) + "." + name;
    }
}
