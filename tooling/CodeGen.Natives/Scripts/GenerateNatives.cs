using System.Text;
using YamlDotNet.Serialization;

namespace CodeGen.Natives.Scripts;

public partial class Generators
{
    public static void GenerateNatives()
    {
        var pathToSearch = Path.Join(Helpers.GetRootDirectory(), "src/scripting/natives");

        var deserializer = new DeserializerBuilder()
            .Build();

        var natives = new List<NativeDefinition>();
        foreach (string file in Directory.EnumerateFiles(pathToSearch, "natives*yaml", SearchOption.AllDirectories)
                     .OrderBy(Path.GetFileName))
        {
            var yaml = File.ReadAllText(file);
            var deserialized = deserializer.Deserialize<Dictionary<string, string>>(yaml);
            var annotations = ReadAnnotations(yaml);

            foreach (var nativeName in deserialized.Keys)
            {
                var parts = deserialized[nativeName].Split(new string[] { "->" }, StringSplitOptions.None);
                var returnType = parts[1].Trim();
                var parameterString = parts[0].Trim();

                var parameters = new Dictionary<string, string>();

                if (!string.IsNullOrEmpty(parameterString))
                {
                    // Get each parameter, then map its type to the dictionary
                    // i.e. callback: pointer, name: string
                    parameters = parameterString
                        .Split(',')
                        .Select(part => part.Split(':'))
                        .ToDictionary(
                            pair => pair[0].Trim().ToCamelCase(),
                            pair => pair[1].Trim()
                        );
                }

                natives.Add(new(nativeName, parameters, returnType)
                {
                    Annotations = annotations.GetValueOrDefault(nativeName, Array.Empty<string>())
                });
            }
        }

        var nativesString = string.Join("\n", natives.Select(native =>
        {
            var arguments = string.Join(", ",
                native.Arguments.Select(pair => $"{Mapping.GetCSharpType(pair.Value)} {pair.Key}"));

            var hasGenerics = native.ReturnType == "any" || native.Arguments.Any(pair => pair.Value == "any");
            var returnStr = new StringBuilder("\n");
            foreach (var line in native.Annotations)
            {
                returnStr.Append($"        {line}\n");
            }

            returnStr.Append(
                $"        public static {Mapping.GetCSharpType(native.ReturnType)} {native.NameCamelCase}{(hasGenerics ? "<T>" : "")}({arguments}){{\n");

            // No lock and a single read of the context: GlobalScriptContext is [ThreadStatic], so a
            // lock on it could never be contended, and every property read is a thread-static lookup.
            // The class comment in the generated file has the full reasoning.
            returnStr.Append("\t\t\tvar _ctx = ScriptContext.GlobalScriptContext;\n");
            returnStr.Append("\t\t\t_ctx.Reset();\n");
            foreach (var kv in native.Arguments)
            {
                if (kv.Value == "object[]")
                {
                    returnStr.Append($"\t\t\tforeach (var obj in {kv.Key})\n");
                    returnStr.Append("\t\t\t{\n");
                    returnStr.Append("\t\t\t\t_ctx.Push(obj);\n");
                    returnStr.Append("\t\t\t}\n");
                }
                else
                {
                    returnStr.Append($"\t\t\t_ctx.{Mapping.GetPushType(kv.Value)}{kv.Key});\n");
                }
            }

            returnStr.Append($"\t\t\t_ctx.SetIdentifier({$"0x{native.Hash:X}"});\n");
            returnStr.Append("\t\t\t_ctx.Invoke();\n");
            returnStr.Append("\t\t\t_ctx.CheckErrors();\n");

            if (native.ReturnType != "void")
            {
                if (Mapping.IsPrimitiveReturnType(native.ReturnType))
                {
                    returnStr.Append(
                        $"\t\t\treturn _ctx.GetResultPrimitive<{Mapping.GetCSharpType(native.ReturnType)}>();\n");
                }
                else if (native.ReturnType == "string")
                {
                    returnStr.Append("\t\t\treturn _ctx.GetResultString();\n");
                }
                else if (native.ReturnType == "any")
                {
                    // Reads the common primitives without boxing; any other T goes through GetResult(typeof(T)).
                    returnStr.Append("\t\t\treturn _ctx.GetResultArg<T>();\n");
                }
                else
                {
                    returnStr.Append(
                        $"\t\t\treturn ({Mapping.GetCSharpType(native.ReturnType)})_ctx.GetResult(typeof({Mapping.GetCSharpType(native.ReturnType)}));\n");
                }
            }

            returnStr.Append("\t\t}");

            return returnStr.ToString();
        }));

        var result = $@"using System;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.UserMessages;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Utils;

namespace CounterStrikeSharp.API.Core
{{
    /// <summary>
    /// Managed -> native entry points. Every method follows the same shape:
    /// grab the per-thread <see cref=""ScriptContext.GlobalScriptContext""/>, reset it,
    /// push arguments, set the native id, invoke, read the result.
    ///
    /// PERF: these bodies used to open with
    ///   <c>lock (ScriptContext.GlobalScriptContext.Lock) {{ ... }}</c>
    /// and then re-read the <c>GlobalScriptContext</c> property once per statement.
    /// Both were pure overhead:
    ///   * <c>GlobalScriptContext</c> is <c>[ThreadStatic]</c>, so the monitor being
    ///     taken belongs to the calling thread's own context object. No other thread
    ///     can ever contend it, and Monitor is reentrant, so a nested native call on
    ///     the same thread walked straight through. The lock guarded nothing while
    ///     costing an interlocked acquire + release on EVERY native call.
    ///   * Each <c>ScriptContext.GlobalScriptContext</c> read is a thread-static
    ///     lookup; a 6-statement native call did six of them.
    /// Both collapse to one TLS read into the <c>_ctx</c> local. Cross-thread native
    /// calls were never safe here (each thread gets its own context, and the engine
    /// requires game-thread access) -- the lock did not make them safe, so removing it
    /// changes no guarantee that actually held.
    /// </summary>
    public class NativeAPI {{
{nativesString}
    }}
}}
";

        Console.WriteLine($"Generated C# bindings for {natives.Count} methods successfully.");

        File.WriteAllText(Path.Join(Helpers.GetRootDirectory(), "managed/CounterStrikeSharp.API/Generated/Natives/API.cs"),
            result);
    }

    /// <summary>
    /// Lines starting with "#!" directly above a native in the yaml are copied verbatim above its
    /// generated method: an attribute such as [Obsolete("...")], or a "//" comment.
    /// </summary>
    private static Dictionary<string, string[]> ReadAnnotations(string yaml)
    {
        var result = new Dictionary<string, string[]>();
        var pending = new List<string>();

        foreach (var rawLine in yaml.Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.StartsWith("#!"))
            {
                pending.Add(line.Substring(2).Trim());
                continue;
            }

            var separator = line.IndexOf(':');
            if (pending.Count > 0 && separator > 0 && !line.StartsWith("#"))
            {
                result[line.Substring(0, separator).Trim()] = pending.ToArray();
            }

            pending.Clear();
        }

        return result;
    }
}
