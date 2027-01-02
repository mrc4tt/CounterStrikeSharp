using System.Reflection;
using CounterStrikeSharp.API.Core;

namespace CounterStrikeSharp.API;

public class Api
{
    /// <summary>
    /// Returns the API version of CounterStrikeSharp running on the server
    /// </summary>
    /// <returns></returns>
    public static int GetVersion()
    {
        return Assembly.GetAssembly(typeof(BasePlugin))!.GetName().Version!.Build;
    }
    
    /// <summary>
    /// Returns the assembly version of CounterStrikeSharp running on the server as a string including git commit hash
    /// </summary>
    /// <example>1.0.0+9d8b6be</example>
    public static string GetVersionString()
    {
        return Assembly.GetAssembly(typeof(BasePlugin))!.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
            .InformationalVersion;
    }

    /// <summary>
    /// The release version as it is on the release page and in the zip names, e.g. "1.0.415". What
    /// every message to a user shows; <see cref="GetVersion"/> is only its last number.
    /// </summary>
    internal static string GetReleaseVersion() => ParseReleaseVersion(GetVersionString());

    /// <summary>"1.0.415+Branch.main.Sha.9d8b6be" gives "1.0.415". Pure.</summary>
    internal static string ParseReleaseVersion(string informationalVersion) => informationalVersion.Split('+', 2)[0];
}