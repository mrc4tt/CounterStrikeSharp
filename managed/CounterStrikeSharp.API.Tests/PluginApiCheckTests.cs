using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Loader;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Plugin;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

public class PluginApiCheckTests
{
    private sealed class PluginContextStub : AssemblyLoadContext
    {
        public PluginContextStub() : base(isCollectible: true)
        {
        }

        protected override Assembly? Load(AssemblyName name) =>
            name.Name == "CounterStrikeSharp.API" ? typeof(BasePlugin).Assembly : null;
    }

    // A plugin compiled against an API 1.0.999 that has members this one does not.
    private static Assembly PluginBuiltAgainstNewerApi(bool useMissing)
    {
        var apiName = new AssemblyName("CounterStrikeSharp.API") { Version = new Version(1, 0, 999, 0) };
        var api = new PersistedAssemblyBuilder(apiName, typeof(object).Assembly);
        var apiModule = api.DefineDynamicModule("CounterStrikeSharp.API");
        var server = apiModule.DefineType("CounterStrikeSharp.API.Server", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed);
        MethodBuilder Method(TypeBuilder type, string name, Type returns, params Type[] parameters)
        {
            var method = type.DefineMethod(name, MethodAttributes.Public | MethodAttributes.Static, returns, parameters);
            method.GetILGenerator().Emit(OpCodes.Ret);
            return method;
        }

        var existing = Method(server, "ExecuteCommand", typeof(void), typeof(string));
        var missing = Method(server, "AddedLater", typeof(int), typeof(string));
        var newType = apiModule.DefineType("CounterStrikeSharp.API.Modules.AddedLater", TypeAttributes.Public);
        var onNewType = Method(newType, "Run", typeof(void));
        server.CreateType();
        newType.CreateType();

        var plugin = new PersistedAssemblyBuilder(new AssemblyName("NewerPlugin"), typeof(object).Assembly);
        var pluginType = plugin.DefineDynamicModule("NewerPlugin").DefineType("NewerPlugin", TypeAttributes.Public);
        var il = pluginType.DefineMethod("Go", MethodAttributes.Public | MethodAttributes.Static, typeof(void), Type.EmptyTypes).GetILGenerator();
        il.Emit(OpCodes.Ldstr, "x");
        il.Emit(OpCodes.Call, existing);
        if (useMissing)
        {
            il.Emit(OpCodes.Ldstr, "x");
            il.Emit(OpCodes.Call, missing);
            il.Emit(OpCodes.Pop);
            il.Emit(OpCodes.Call, onNewType);
        }

        il.Emit(OpCodes.Ret);
        pluginType.CreateType();

        using var stream = new MemoryStream();
        plugin.Save(stream);
        stream.Position = 0;
        return new PluginContextStub().LoadFromStream(stream);
    }

    [Fact]
    public void NamesEveryMemberThisApiLacks()
    {
        var result = PluginApiCheck.Check(PluginBuiltAgainstNewerApi(useMissing: true));

        Assert.Equal(new Version(1, 0, 999, 0), result.BuiltAgainst);
        Assert.Equal(new[] { "CounterStrikeSharp.API.Modules.AddedLater", "Int32 CounterStrikeSharp.API.Server.AddedLater(System.String)" },
            result.Missing);

        var report = PluginApiCheck.Format("NewerPlugin", result, "1.0.415");
        Assert.StartsWith("Plugin NewerPlugin uses 2 CounterStrikeSharp API members that v1.0.415 does not have.", report);
        Assert.Contains("It was built against API 1.0.999.", report);
    }

    [Fact]
    public void FieldWithAnotherTypeCountsAsMissing()
    {
        // VirtualFunctions.CBaseEntity_TakeDamageOldFunc had two type arguments up to 1.0.345. The runtime
        // does not accept the field that is there now.
        var api = new PersistedAssemblyBuilder(new AssemblyName("CounterStrikeSharp.API") { Version = new Version(1, 0, 228, 0) }, typeof(object).Assembly);
        var functions = api.DefineDynamicModule("CounterStrikeSharp.API")
            .DefineType("CounterStrikeSharp.API.Modules.Memory.VirtualFunctions", TypeAttributes.Public);
        var field = functions.DefineField("CBaseEntity_TakeDamageOldFunc", typeof(string), FieldAttributes.Public | FieldAttributes.Static);
        functions.CreateType();

        var plugin = new PersistedAssemblyBuilder(new AssemblyName("OldPlugin"), typeof(object).Assembly);
        var type = plugin.DefineDynamicModule("OldPlugin").DefineType("OldPlugin", TypeAttributes.Public);
        var il = type.DefineMethod("Go", MethodAttributes.Public | MethodAttributes.Static, typeof(void), Type.EmptyTypes).GetILGenerator();
        il.Emit(OpCodes.Ldsfld, field);
        il.Emit(OpCodes.Pop);
        il.Emit(OpCodes.Ret);
        type.CreateType();

        using var stream = new MemoryStream();
        plugin.Save(stream);
        stream.Position = 0;
        var loaded = new PluginContextStub().LoadFromStream(stream);

        var missing = Assert.Single(PluginApiCheck.Check(loaded).Missing);
        Assert.EndsWith("VirtualFunctions.CBaseEntity_TakeDamageOldFunc (has another type here)", missing);
        Assert.IsType<MissingFieldException>(Assert.ThrowsAny<Exception>(
            () => loaded.GetType("OldPlugin")!.GetMethod("Go")!.Invoke(null, null)).GetBaseException());
    }

    [Fact]
    public void NewerVersionAloneIsNotAProblem()
    {
        Assert.Empty(PluginApiCheck.Check(PluginBuiltAgainstNewerApi(useMissing: false)).Missing);
    }

    [Fact]
    public void AssembliesThatMatchHaveNothingMissing()
    {
        // Uses several hundred API members, generic ones included.
        Assert.Empty(PluginApiCheck.Check(typeof(PluginApiCheckTests).Assembly).Missing);
        Assert.Empty(PluginApiCheck.Check(typeof(object).Assembly).Missing);
    }

    [Fact]
    public void LongListsAreCut()
    {
        IReadOnlyList<string> many = Enumerable.Range(0, 14).Select(i => "M" + i).ToList();
        var report = PluginApiCheck.Format("P", new PluginApiCheck.Result(new Version(1, 0, 0, 0), many), "1.0.415");
        Assert.Contains("and 4 more", report);
        Assert.DoesNotContain("built against API", report);
    }

    [Fact]
    public void LoadFailureFromAMissingMemberIsReportedAsAVersionProblem()
    {
        var plugin = PluginBuiltAgainstNewerApi(useMissing: true).GetType("NewerPlugin")!;
        var ex = Assert.ThrowsAny<Exception>(() => plugin.GetMethod("Go")!.Invoke(null, null)).GetBaseException();

        var report = PluginContext.BuildLoadFailureReportFromPath(ex, "NewerPlugin.dll");
        Assert.Contains("Blame:     Version", report);
        Assert.Contains("AddedLater", report);
    }
}
