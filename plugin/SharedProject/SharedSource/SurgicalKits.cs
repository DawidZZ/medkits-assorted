using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Fabricating surgical kits (Neurotrauma), on the server or in singleplayer:
/// a Large Surgical Kit made with the (kit) recipe gets its tools, and a repaint keeps the contents of the kit.
/// </summary>
[HarmonyPatch(typeof(Fabricator), "Fabricate")]
internal static class SurgicalKits
{
    private const float KitFillDelay = 0.5f; // seconds, lets the spawned kit appear in the output first

    private static readonly Action<Fabricator, Character?> CancelFabricating =
        AccessTools.MethodDelegate<Action<Fabricator, Character?>>(AccessTools.Method(typeof(Fabricator), "CancelFabricating"));

    /// <returns>false to skip the original Fabricate (a repaint is done here instead)</returns>
    private static bool Prefix(Fabricator __instance, FabricationRecipe? ___fabricatedItem)
    {
#if CLIENT
        if (GameMain.IsMultiplayer) { return true; } // the server does it
#endif
        var recipe = ___fabricatedItem;
        if (recipe?.TargetItem == null) { return true; }
        try
        {
            if (!Mods.HasNT) { return true; }
            if (Recipes.RepaintSource(recipe) is Identifier source)
            {
                return !TryRepaint(__instance, recipe, source);
            }
            if (recipe.TargetItem.Identifier == Config.LargeSurgicalKit && recipe.RequiredItems.Length > 1)
            {
                ScheduleKitFill(__instance);
            }
        }
        catch (Exception e) { Log.ReportOnce("kitfab", "Error while fabricating a surgical kit", e); }
        return true;
    }

    // --- Large Surgical Kit with tools ---

    private static void ScheduleKitFill(Fabricator fabricator)
    {
        var inventory = fabricator.OutputContainer.Inventory;
        var before = KitIdsIn(inventory);
        CoroutineManager.Invoke(() =>
        {
            try { FillNewKits(inventory, before); }
            catch (Exception e) { Log.ReportOnce("kitfill", "Error while equipping the kit", e); }
        }, KitFillDelay);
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

    // --- Repaint (keeps the contents) ---

    private static bool TryRepaint(Fabricator fabricator, FabricationRecipe recipe, Identifier source)
    {
        var oldKit = fabricator.InputContainer.Inventory.AllItems
            .FirstOrDefault(item => !item.Removed && item.Prefab.Identifier == source);
        if (oldKit == null) { return false; }

        CancelFabricating(fabricator, null);

        var prefab = recipe.TargetItem;
        var output = fabricator.OutputContainer.Inventory;
        void OnSpawned(Item newKit)
        {
            try { FinishRepaint(oldKit, newKit); }
            catch (Exception e) { Log.ReportOnce("repaint:finish", "Error while finishing a repaint", e); }
        }
        if (output.HowManyCanBePut(prefab, oldKit.Condition) > 0)
        {
            Entity.Spawner.AddItemToSpawnQueue(prefab, output, oldKit.Condition, oldKit.Quality, OnSpawned);
        }
        else
        {
            var machine = fabricator.Item;
            Entity.Spawner.AddItemToSpawnQueue(prefab, machine.Position, machine.Submarine, oldKit.Condition, oldKit.Quality, OnSpawned);
        }
        return true;
    }

    private static List<(Item Item, int Slot)> ContentsBySlot(Item kit)
    {
        var contents = new List<(Item, int)>();
        var inventory = kit.OwnInventory;
        if (inventory == null) { return contents; }
        for (int slot = 0; slot < inventory.Capacity; slot++)
        {
            foreach (var item in inventory.GetItemsAt(slot).ToList()) { contents.Add((item, slot)); }
        }
        return contents;
    }

    private static void MoveContents(Item oldKit, Item newKit)
    {
        foreach (var (item, slot) in ContentsBySlot(oldKit))
        {
            var target = newKit.OwnInventory;
            bool moved = target != null &&
                (target.TryPutItem(item, slot, allowSwapping: false, allowCombine: true, user: null) ||
                 target.TryPutItem(item, user: null));
            if (!moved)
            {
                item.Drop(dropper: null);
                Log.ReportOnce("repaint:drop", "An item didn't fit into the repainted kit and was dropped: " + item.Name);
            }
        }
    }

    private static void FinishRepaint(Item oldKit, Item newKit)
    {
        if (oldKit.Removed)
        {
            Entity.Spawner.AddItemToRemoveQueue(newKit);
            Log.ReportOnce("repaint:gone", "The kit being repainted disappeared before the new one spawned; the new kit was removed.");
            return;
        }
        try { MoveContents(oldKit, newKit); }
        catch (Exception e) { Log.ReportOnce("repaint:move", "Error while moving the contents into the repainted kit", e); }
        foreach (var (item, _) in ContentsBySlot(oldKit))
        {
            try { item.Drop(dropper: null); }
            catch (Exception) { /* best effort, as in the Lua version */ }
        }
        Entity.Spawner.AddItemToRemoveQueue(oldKit);
    }
}
