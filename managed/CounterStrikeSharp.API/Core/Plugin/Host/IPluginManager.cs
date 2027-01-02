using System.Collections.Generic;

namespace CounterStrikeSharp.API.Core.Plugin.Host;

public interface IPluginManager
{
    public void Load();
    public void LoadPlugin(string path);

    // Has a body because upstream's interface has no such member: without one, a class compiled
    // against upstream that implements this interface does not load.
    public void RemovePlugin(IPluginContext plugin) =>
        throw new System.NotSupportedException($"{GetType().FullName} does not implement RemovePlugin");

    public IEnumerable<PluginContext> GetLoadedPlugins();
}