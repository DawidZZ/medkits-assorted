using Barotrauma;
using Barotrauma.Items.Components;
using Microsoft.Xna.Framework;

namespace MedkitsAssorted;

internal static class BesidePocketLayout
{
    private const float Gap = 20f;

    public static void Update(OpenKit kit, Inventory pocket, float deltaTime, Camera cam)
    {
        var visualSlot = kit.Slot.Slot;
        var original = visualSlot.Rect;
        float scale = Inventory.UIScale;

        float width = kit.Width ?? EstimateWidth(kit.Container, original.Width);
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
            pocket.UpdateSubInventory(deltaTime, kit.Slot.SlotIndex, cam);
        }
        finally
        {
            visualSlot.Rect = original;
        }

        var extent = HorizontalExtent(kit.Container.Inventory);
        kit.Width = extent is { } e ? e.Max - e.Min : width;
    }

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

    private static int Round(float value) => (int)MathF.Floor(value + 0.5f);
}
