using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Commands;
using CounterStrikeSharp.API.Core.Hosting;
using CounterStrikeSharp.API.Core.Logging;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Core.Plugin.Host;
using CounterStrikeSharp.API.Core.Translations;
using CounterStrikeSharp.API.Modules.Admin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Serilog;

namespace CounterStrikeSharp.API;

public static class Bootstrap
{
    // The running Application, for Shutdown. Null until Run succeeds and after Shutdown.
    private static Application? _application;

    [UnmanagedCallersOnly]
    // Used by .NET Host in C++ to initiate loading
    public static int Run()
    {
        try
        {
            // Before the first line is logged: see RawStandardStreams.
            RawStandardStreams.Install();

            // Path to /game/csgo/addons/counterstrikesharp
            // Assembly lives at <addons>/counterstrikesharp/api/<dll>; Directory and Parent
            // are always present, so the null-forgiving derefs are safe.
            var contentRoot = new FileInfo(Assembly.GetExecutingAssembly().Location).Directory!.Parent!.FullName;

            using var host = Host.CreateDefaultBuilder()
                .UseContentRoot(contentRoot)
                .ConfigureServices(services =>
                {
                    services.AddLogging(builder =>
                    {
                        builder.ClearProviders();
                        builder.AddCoreLogging(contentRoot);
                    });

                    services.AddSingleton<IScriptHostConfiguration, ScriptHostConfiguration>();
                    services.AddScoped<Application>();
                    services.AddSingleton<IPluginManager, PluginManager>();
                    services.AddSingleton<IPlayerLanguageManager, PlayerLanguageManager>();
                    services.AddScoped<IPluginContextQueryHandler, PluginContextQueryHandler>();
                    services.AddSingleton<ICommandManager, CommandManager>();

                    services.TryAddSingleton<IStringLocalizerFactory, CoreJsonStringLocalizerFactory>();
                    services.TryAddTransient(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));
                    services.TryAddTransient(typeof(IStringLocalizer), typeof(StringLocalizer));

                    services.Scan(i => i.FromCallingAssembly()
                        .AddClasses(c => c.AssignableTo<IStartupService>())
                        .AsSelfWithInterfaces()
                        .WithSingletonLifetime());
                })
                .Build();

            using IServiceScope rootScope = host.Services.CreateScope();

            // TODO: Improve static singleton access
            GameData.GameDataProvider = rootScope.ServiceProvider.GetRequiredService<GameDataProvider>();
            AdminManager.CommandManagerProvider = rootScope.ServiceProvider.GetRequiredService<ICommandManager>();

            var application = rootScope.ServiceProvider.GetRequiredService<Application>();
            application.Start();
            _application = application;

            return 1;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            Log.Fatal(e, "Failed to start application");
            return 0;
        }
    }

    [UnmanagedCallersOnly]
    // Called from the native Unload (`meta unload`), before the native managers shut down.
    public static int Shutdown()
    {
        var application = _application;
        _application = null;
        if (application == null) return 1;

        try
        {
            application.Shutdown();
            return 1;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            Log.Error(e, "Failed to shut down application");
            return 0;
        }
    }
}
