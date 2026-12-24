using Barotrauma;
using Barotrauma.Plugins;

namespace MedkitsAssorted;

public sealed class Plugin : IBarotraumaPlugin
{
    internal static readonly IHarmonyProvider Harmony = PluginServiceProvider.GetService<IHarmonyProvider>();
    internal static readonly ISimpleHookService Hooks = PluginServiceProvider.GetService<ISimpleHookService>();

    public void Init()
    {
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
        TreeTalents.Unload();
        Mods.Reset();
        Clothing.Reset();
        Log.Reset();
#if CLIENT
        NtcsHealthMenu.Dispose();
        NestedInventory.Dispose();
#endif
    }
}
