using Barotrauma;
using Barotrauma.Items.Components;

namespace MedkitsAssorted;

internal static class KitRepaint
{
    private static readonly Action<Fabricator, Character?>? CancelFabricating =
        Reflect.Method<Action<Fabricator, Character?>>(typeof(Fabricator), "CancelFabricating");

    public static bool TryRepaint(Fabricator fabricator, FabricationRecipe recipe, Identifier source)
    {
        var oldKit = fabricator.InputContainer.Inventory.AllItems
            .FirstOrDefault(item => !item.Removed && item.Prefab.Identifier == source);
        if (oldKit == null || CancelFabricating == null) { return false; }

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
            catch (Exception) { }
        }
        Entity.Spawner.AddItemToRemoveQueue(oldKit);
    }
}
