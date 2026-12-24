using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

[HarmonyPatch(typeof(CharacterInventory), nameof(CharacterInventory.Update), typeof(float), typeof(Camera), typeof(bool))]
internal static class NestedInventory
{
    private const float ClosedBelow = 0.25f;

    private static readonly Dictionary<ushort, OpenKit> open = new();

    private static void Postfix(CharacterInventory __instance, float deltaTime, Camera cam)
    {
        var character = Character.Controlled;
        if (!SubInventoryAccess.Available || character == null || __instance.Owner == null || __instance.Owner.ID != character.ID) { return; }
        try
        {
            foreach (var id in KitFrames.RestoreOutsidePockets(character)) { open.Remove(id); }
            OpenHoveredMedkit(__instance, character, deltaTime, cam);
            UpdateOpenMedkits(character, deltaTime, cam);
        }
        catch (Exception e) { Log.ReportOnce("nested", "Error while opening a Medkit in a uniform pocket", e); }
    }

    public static void Dispose()
    {
        KitFrames.RestoreAll();
        foreach (var id in open.Keys.ToList()) { Close(id); }
        open.Clear();
    }

    private static void Close(ushort id)
    {
        if (!open.Remove(id, out var entry)) { return; }
        entry.Container.Inventory.HideTimer = 0f;
        if (SubInventoryAccess.Available) { SubInventoryAccess.RemoveHighlight(entry.Slot); }
    }

    private static void OpenHoveredMedkit(CharacterInventory inventory, Character character, float deltaTime, Camera cam)
    {
        var slot = Inventory.SelectedSlot;
        if (slot == null || !PocketKits.IsKit(slot.Item) || !PocketKits.IsInPocketOf(slot.Item, character)) { return; }

        ushort id = slot.Item.ID;
        if (open.TryGetValue(id, out var existing) && existing.Container.Inventory.HideTimer >= ClosedBelow) { return; }

        var container = slot.Item.GetComponent<ItemContainer>();
        if (container == null) { return; }

        foreach (var otherId in open.Keys.Where(other => other != id).ToList()) { Close(otherId); }

        KitFrames.Freeze(container);
        slot.Inventory = container.Inventory;
        SubInventoryAccess.Show(inventory, slot, deltaTime, cam);
        open[id] = new OpenKit { Slot = slot, Container = container };
    }

    private static void UpdateOpenMedkits(Character character, float deltaTime, Camera cam)
    {
        foreach (var (id, entry) in open.ToList())
        {
            var item = entry.Container.Item;
            var pocket = entry.Slot.ParentInventory;
            bool stillThere = PocketKits.IsKit(item) && PocketKits.IsInPocketOf(item, character) && pocket.GetItemAt(entry.Slot.SlotIndex)?.ID == id;

            var subInventory = entry.Container.Inventory;
            if (!stillThere)
            {
                Close(id);
            }
            else if (subInventory.HideTimer < ClosedBelow)
            {
                open.Remove(id);
            }
            else
            {
                float hideTimer = subInventory.HideTimer;
                subInventory.HideTimer = 1f;
                subInventory.OpenState = 1f;
                BesidePocketLayout.Update(entry, pocket, deltaTime, cam);
                subInventory.HideTimer = hideTimer;
                pocket.HideTimer = 1f;
            }
        }
    }
}
