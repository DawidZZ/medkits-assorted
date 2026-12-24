using System.Reflection;
using Barotrauma;
using HarmonyLib;

namespace MedkitsAssorted;

internal static class KitTools
{
    private static bool fabricatingKit;

    public static void BeginFabrication() => fabricatingKit = true;

    public static void EndFabrication() => fabricatingKit = false;

    private static void FillKit(Item kit)
    {
        if (kit.Removed || kit.OwnInventory == null || kit.OwnInventory.AllItems.Any()) { return; }
        foreach (string identifier in Config.SurgicalKitTools)
        {
            if (!ItemPrefab.Prefabs.TryGet(identifier, out ItemPrefab? tool))
            {
                Log.ReportOnce("kitfill:" + identifier, "Failed to put " + identifier + " into the kit: no such item");
                continue;
            }
            Entity.Spawner.AddItemToSpawnQueue(tool, kit.OwnInventory);
        }
    }

    [HarmonyPatch]
    private static class SpawnFabricatedKitPatch
    {
        private static IEnumerable<MethodBase> TargetMethods() =>
            AccessTools.GetDeclaredMethods(typeof(EntitySpawner)).Where(method => method.Name == nameof(EntitySpawner.AddItemToSpawnQueue));

        private static void Prefix(ItemPrefab itemPrefab, ref Action<Item>? onSpawned)
        {
            if (!fabricatingKit || itemPrefab?.Identifier != Config.LargeSurgicalKit) { return; }
            var original = onSpawned;
            onSpawned = kit =>
            {
                original?.Invoke(kit);
                try { FillKit(kit); }
                catch (Exception e) { Log.ReportOnce("kitfill", "Error while equipping the kit", e); }
            };
        }
    }
}
