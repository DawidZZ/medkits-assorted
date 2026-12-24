using Barotrauma;
using Barotrauma.Plugins;

namespace MedkitsAssorted;

/// <summary>
/// Entry point of the Medkits Assorted plugin. Replaces the former LuaCs scripts (Lua/ folder, up to 1.2.0).
/// </summary>
public sealed class Plugin : IBarotraumaPlugin
{
    internal static readonly IHarmonyProvider Harmony = PluginServiceProvider.GetService<IHarmonyProvider>();
    internal static readonly ISimpleHookService Hooks = PluginServiceProvider.GetService<ISimpleHookService>();

    public void Init()
    {
        // Every [HarmonyPatch] class in this assembly; client-only ones are compiled into the client build only.
        Harmony.PatchAll();
        UniformPockets.ApplyToExistingItems();
#if CLIENT
        NtcsHealthMenu.Init();
#endif
    }

    public void OnContentLoaded()
    {
#if CLIENT
        NtcsHealthMenu.TryPatch();
#endif
    }

    public void Dispose()
    {
        // Harmony patches and hooks registered through the plugin services are removed by the game.
        Mods.Reset();
        Clothing.Reset();
        Log.Reset();
#if CLIENT
        NtcsHealthMenu.Dispose();
        NestedInventory.Dispose();
#endif
    }
}
