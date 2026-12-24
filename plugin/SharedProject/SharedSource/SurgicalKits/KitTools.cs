using Barotrauma;
using Barotrauma.Items.Components;

namespace MedkitsAssorted;

internal static class KitTools
{
    private const float FillDelay = 0.5f;

    public static void ScheduleFill(Fabricator fabricator)
    {
        var inventory = fabricator.OutputContainer.Inventory;
        var before = KitIdsIn(inventory);
        CoroutineManager.Invoke(() =>
        {
            try { FillNewKits(inventory, before); }
            catch (Exception e) { Log.ReportOnce("kitfill", "Error while equipping the kit", e); }
        }, FillDelay);
    }

    private static HashSet<ushort> KitIdsIn(Inventory inventory) =>
        inventory.AllItems.Where(item => item.Prefab.Identifier == Config.LargeSurgicalKit).Select(item => item.ID).ToHashSet();

    private static void FillNewKits(Inventory inventory, HashSet<ushort> before)
    {
        foreach (var kit in inventory.AllItems.ToList())
        {
            if (kit.Removed || kit.Prefab.Identifier != Config.LargeSurgicalKit || before.Contains(kit.ID)) { continue; }
            if (kit.OwnInventory == null || kit.OwnInventory.AllItems.Any()) { continue; }
            before.Add(kit.ID);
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
    }
}
