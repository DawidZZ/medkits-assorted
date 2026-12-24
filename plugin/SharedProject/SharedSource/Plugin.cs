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
        // Every [HarmonyPatch] class in this assembly, one at a time; client-only ones exist in the client build only.
        Reflect.PatchAll(Harmony.GetHarmony());
        TreeTalents.Patch(Harmony.GetHarmony());
        UniformPockets.ApplyToExistingItems();
        TreeTalents.Sync();
#if CLIENT
        NtcsHealthMenu.Init();
#endif
    }

    public void OnContentLoaded()
    {
        TreeTalents.Sync();
#if CLIENT
        NtcsHealthMenu.TryPatch();
#endif
    }

    public void Dispose()
    {
        // Harmony patches and hooks registered through the plugin services are removed by the game.
        TreeTalents.Unload(); // before the game removes the patches
        Mods.Reset();
        Clothing.Reset();
        Log.Reset();
#if CLIENT
        NtcsHealthMenu.Dispose();
        NestedInventory.Dispose();
#endif
    }
}
