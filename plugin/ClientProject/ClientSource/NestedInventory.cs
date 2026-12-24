using System.Reflection;
using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace MedkitsAssorted;

/// <summary>
/// A pocket container (Medkit, IFAK or another mod's item with the pocket tags) in a uniform pocket opens when hovered, like an item in the main inventory, and is drawn to the
/// left of the pocket instead of below it. Runs after CharacterInventory.Update of the controlled character.
/// </summary>
[HarmonyPatch(typeof(CharacterInventory), nameof(CharacterInventory.Update), typeof(float), typeof(Camera), typeof(bool))]
internal static class NestedInventory
{
    /// <summary>Below this HideTimer the game is closing the sub-inventory, so it's treated as closed.</summary>
    private const float ClosedBelow = 0.25f;
    private const float Gap = 20f;

    private sealed class Entry
    {
        public required Inventory.SlotReference Slot;
        public required ItemContainer Container;
        public float? Width;
    }

    private static readonly Dictionary<ushort, Entry> open = new();
    private static readonly Dictionary<ushort, ItemContainer> frozen = new();

    private delegate void ShowSubInventoryFn(CharacterInventory inventory, Inventory.SlotReference slotRef, float deltaTime,
        Camera cam, List<Inventory.SlotReference> hideSubInventories, bool isEquippedSubInventory);

    private static readonly ShowSubInventoryFn? ShowSubInventory =
        Reflect.Method<ShowSubInventoryFn>(typeof(CharacterInventory), "ShowSubInventory");

    private static readonly FieldInfo? HideSubInventoriesField = Reflect.Field(typeof(CharacterInventory), "hideSubInventories");
    private static readonly FieldInfo? HighlightedSubInventorySlotsField = Reflect.Field(typeof(Inventory), "highlightedSubInventorySlots");

    private static bool Available => ShowSubInventory != null && HideSubInventoriesField != null && HighlightedSubInventorySlotsField != null;

    // Private static collections of the game, read on each use in case the game replaces them
    private static List<Inventory.SlotReference> HideSubInventories() =>
        (List<Inventory.SlotReference>)HideSubInventoriesField!.GetValue(null)!;

    private static HashSet<Inventory.SlotReference> HighlightedSubInventorySlots() =>
        (HashSet<Inventory.SlotReference>)HighlightedSubInventorySlotsField!.GetValue(null)!;

    private static void Postfix(CharacterInventory __instance, float deltaTime, Camera cam)
    {
        var character = Character.Controlled;
        if (!Available || character == null || __instance.Owner == null || __instance.Owner.ID != character.ID) { return; }
        try
        {
            RestoreFrames(character);
            OpenHoveredMedkit(__instance, character, deltaTime, cam);
            UpdateOpenMedkits(character, deltaTime, cam);
        }
        catch (Exception e) { Log.ReportOnce("nested", "Error while opening a Medkit in a uniform pocket", e); }
    }

    public static void Dispose()
    {
        foreach (var container in frozen.Values)
        {
            if (container.Item is { Removed: false }) { container.MovableFrame = true; }
        }
        foreach (var id in open.Keys.ToList()) { Close(id); }
        open.Clear();
        frozen.Clear();
    }

    // --- Which items ---

    private static bool IsMedkit(Item? item) => item is { Removed: false } && Clothing.IsPocketContainer(item);

    private static bool IsInCharactersPocket(Item item, Character character)
    {
        if (item.ParentInventory is not ItemInventory pocket) { return false; }
        if (pocket.Owner is not Item clothing) { return false; }
        if (!Clothing.FitsPocketOf(item, clothing)) { return false; }
        var owner = clothing.ParentInventory?.Owner;
        return owner != null && owner.ID == character.ID;
    }

    // --- Frames: the kit's window must not be dragged away while it follows the pocket ---

    private static void FreezeFrame(ItemContainer container)
    {
        if (!container.MovableFrame) { return; }
        container.MovableFrame = false;
        frozen[container.Item.ID] = container;
    }

    private static void RestoreFrames(Character character)
    {
        foreach (var (id, container) in frozen.ToList())
        {
            var item = container.Item;
            if (item == null || item.Removed || !IsInCharactersPocket(item, character))
            {
                if (item is { Removed: false }) { container.MovableFrame = true; }
                frozen.Remove(id);
                open.Remove(id);
            }
        }
    }

    // --- Opening and closing ---

    private static void Close(ushort id)
    {
        if (!open.Remove(id, out var entry)) { return; }
        entry.Container.Inventory.HideTimer = 0f;
        if (Available) { HighlightedSubInventorySlots().Remove(entry.Slot); }
    }

    private static void OpenHoveredMedkit(CharacterInventory inventory, Character character, float deltaTime, Camera cam)
    {
        var slot = Inventory.SelectedSlot;
        if (slot == null || !IsMedkit(slot.Item) || !IsInCharactersPocket(slot.Item, character)) { return; }

        ushort id = slot.Item.ID;
        if (open.TryGetValue(id, out var existing) && existing.Container.Inventory.HideTimer >= ClosedBelow) { return; }

        var container = slot.Item.GetComponent<ItemContainer>();
        if (container == null) { return; }

        foreach (var otherId in open.Keys.Where(other => other != id).ToList()) { Close(otherId); }

        FreezeFrame(container);
        slot.Inventory = container.Inventory;
        ShowSubInventory!(inventory, slot, deltaTime, cam, HideSubInventories(), false);
        open[id] = new Entry { Slot = slot, Container = container };
    }

    private static void UpdateOpenMedkits(Character character, float deltaTime, Camera cam)
    {
        foreach (var (id, entry) in open.ToList())
        {
            var item = entry.Container.Item;
            var pocket = entry.Slot.ParentInventory;
            bool stillThere = IsMedkit(item) && IsInCharactersPocket(item, character) && pocket.GetItemAt(entry.Slot.SlotIndex)?.ID == id;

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
                UpdateBesidePocket(entry, pocket, deltaTime, cam);
                subInventory.HideTimer = hideTimer;
                pocket.HideTimer = 1f;
            }
        }
    }

    // --- Layout: the sub-inventory is placed to the left of the pocket, top-aligned with the kit's slot ---

    private static float EstimateWidth(ItemContainer container, int slotWidth)
    {
        int columns = (int)MathF.Floor(MathF.Sqrt(container.Inventory.Capacity));
        columns = Math.Max(1, Math.Min(columns, container.SlotsPerRow));
        return slotWidth * columns + 10 * Inventory.UIScale * (columns - 1);
    }

    private static (int Min, int Max)? HorizontalExtent(Inventory inventory)
    {
        if (inventory.visualSlots == null || inventory.visualSlots.Length == 0) { return null; }
        int min = int.MaxValue, max = int.MinValue;
        foreach (var visualSlot in inventory.visualSlots)
        {
            min = Math.Min(min, visualSlot.Rect.X);
            max = Math.Max(max, visualSlot.Rect.Right);
        }
        return (min, max);
    }

    private static void UpdateBesidePocket(Entry entry, Inventory pocket, float deltaTime, Camera cam)
    {
        var visualSlot = entry.Slot.Slot;
        var original = visualSlot.Rect;
        float scale = Inventory.UIScale;

        float width = entry.Width ?? EstimateWidth(entry.Container, original.Width);
        float pocketLeft = HorizontalExtent(pocket)?.Min ?? original.X;
        float targetStartX = pocketLeft - Gap * scale - width;
        float dx = targetStartX + width / 2 - original.Center.X;

        float currentStartY = visualSlot.SubInventoryDir < 0
            ? visualSlot.EquipButtonRect.Y - original.Height - 35 * scale
            : visualSlot.EquipButtonRect.Bottom + 10 * scale;
        float targetStartY = original.Y + visualSlot.DrawOffset.Y;
        float dy = targetStartY - currentStartY;

        visualSlot.Rect = new Rectangle(Round(original.X + dx), Round(original.Y + dy), original.Width, original.Height);
        try
        {
            pocket.UpdateSubInventory(deltaTime, entry.Slot.SlotIndex, cam);
        }
        finally
        {
            visualSlot.Rect = original;
        }

        var extent = HorizontalExtent(entry.Container.Inventory);
        entry.Width = extent is { } e ? e.Max - e.Min : width;
    }

    private static int Round(float value) => (int)MathF.Floor(value + 0.5f);
}
