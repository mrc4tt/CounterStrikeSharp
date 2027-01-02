using System.Text.RegularExpressions;

namespace CounterStrikeSharp.API.Tests;

// Generated/Natives/API.cs comes from src/scripting/natives/*.yaml (tooling/CodeGen.Natives; CI fails
// when the checked-in file differs from what the generator writes), but nothing ties a name in the
// .yaml, and so the identifier the managed native passes to SetIdentifier, to a handler the native
// side registers.
// A wrong one compiles, ships, and fails on a server the first time a plugin calls it:
// "Native Handler was requested but not found". This test reads both sides from source.
//
// It found VectorLength2dSqr that way: its identifier was the hash of "VECTOR_LENGTH_2d_SQR"
// (a typo in the .yaml the generator once read), while native registers "VECTOR_LENGTH_2D_SQR".
public class NativeIdentifierDriftTests
{
    // Managed natives with no native handler, kept because NativeAPI is public and ApiCompat
    // forbids removing members. Calling one fails at runtime. Do not add to this list to make
    // the test pass for a new native: register the handler instead.
    private static readonly HashSet<string> KnownDeadManagedNatives = new()
    {
        // The old ray-trace natives; tracing lives in Modules/Utils/Trace.cs now.
        "CreateRay1", "CreateRay2", "TraceRay", "NewSimpleTraceFilter", "NewTraceFilterProxy",
        "TraceFilterProxySetTraceTypeCallback", "TraceFilterProxySetShouldHitEntityCallback", "NewTraceResult",
    };

    // script_engine.h hash_string: djb2 with xor, truncated to 32 bits.
    private static uint HashString(string name)
    {
        uint result = 5381;
        foreach (var c in System.Text.Encoding.ASCII.GetBytes(name))
            result = ((result << 5) + result) ^ c;
        return result;
    }

    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "scripting", "natives")) &&
                Directory.Exists(Path.Combine(dir.FullName, "managed", "CounterStrikeSharp.API")))
                return dir.FullName;
        }

        throw new InvalidOperationException(
            $"Repository sources not found above '{AppContext.BaseDirectory}': this test reads src/scripting/natives and the API sources.");
    }

    private static Dictionary<uint, string> NativeHandlers(string root)
    {
        var handlers = new Dictionary<uint, string>();
        var pattern = new Regex("RegisterNativeHandler(?:<[^>]*>)?\\(\\s*\"([^\"]+)\"");
        foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "src"), "*.*", SearchOption.AllDirectories)
                     .Where(f => f.EndsWith(".cpp") || f.EndsWith(".h")))
        {
            foreach (Match match in pattern.Matches(File.ReadAllText(file)))
            {
                var name = match.Groups[1].Value;
                var hash = HashString(name);
                if (handlers.TryGetValue(hash, out var other) && other != name)
                    Assert.Fail($"Native names '{other}' and '{name}' hash to the same identifier 0x{hash:X8}");
                handlers[hash] = name;
            }
        }

        return handlers;
    }

    // (managed method name, identifier) for every `SetIdentifier(0x...)` in API.cs.
    private static List<(string Method, uint Id)> ManagedNatives(string root)
    {
        var text = File.ReadAllText(Path.Combine(root, "managed", "CounterStrikeSharp.API", "Generated", "Natives", "API.cs"));
        var method = new Regex(@"public static [^\(\r\n=]*?\b(\w+)(?:<[^>]*>)?\(");
        var identifier = new Regex(@"SetIdentifier\(0x([0-9A-Fa-f]+)\)");

        var natives = new List<(string, uint)>();
        var current = "?";
        foreach (var line in text.Split('\n'))
        {
            var m = method.Match(line);
            if (m.Success) current = m.Groups[1].Value;

            var id = identifier.Match(line);
            if (id.Success) natives.Add((current, Convert.ToUInt32(id.Groups[1].Value, 16)));
        }

        return natives;
    }

    [Fact]
    public void EveryManagedNativeHasANativeHandler()
    {
        var root = RepositoryRoot();
        var handlers = NativeHandlers(root);
        var natives = ManagedNatives(root);

        // Guards against the parsing silently matching nothing.
        Assert.True(handlers.Count > 200, $"only {handlers.Count} native handlers found in src/");
        Assert.True(natives.Count > 200, $"only {natives.Count} managed natives found in API.cs");

        var missing = natives
            .Where(native => !handlers.ContainsKey(native.Id) && !KnownDeadManagedNatives.Contains(native.Method))
            .Select(native => $"NativeAPI.{native.Method} (0x{native.Id:X8})")
            .ToList();

        Assert.True(missing.Count == 0,
            "Managed natives whose identifier no native handler is registered for " +
            "(identifier = hash_string of the name passed to RegisterNativeHandler):\n  " + string.Join("\n  ", missing));
    }

    [Fact]
    public void KnownDeadListHoldsOnlyDeadNatives()
    {
        var root = RepositoryRoot();
        var handlers = NativeHandlers(root);
        var natives = ManagedNatives(root);

        foreach (var name in KnownDeadManagedNatives)
        {
            var matches = natives.Where(native => native.Method == name).ToList();
            Assert.True(matches.Count > 0, $"'{name}' is in the known-dead list but not in API.cs");
            Assert.All(matches, native => Assert.False(handlers.ContainsKey(native.Id),
                $"'{name}' has a native handler now ({handlers.GetValueOrDefault(native.Id)}): remove it from the known-dead list"));
        }
    }

    [Fact]
    public void HashMatchesNative()
    {
        // Pinned against identifiers that are known to work on a live server.
        Assert.Equal(0x376A0359u, HashString("EXECUTE_VIRTUAL_FUNCTION"));
        Assert.Equal(0xE8B1BD59u, HashString("VECTOR_LENGTH_2D_SQR"));
    }
}
