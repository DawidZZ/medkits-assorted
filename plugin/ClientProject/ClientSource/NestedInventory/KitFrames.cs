using Barotrauma;
using Barotrauma.Items.Components;

namespace MedkitsAssorted;

internal static class KitFrames
{
    private static readonly Dictionary<ushort, ItemContainer> frozen = new();

    public static void Freeze(ItemContainer container)
    {
        if (!container.MovableFrame) { return; }
        container.MovableFrame = false;
        frozen[container.Item.ID] = container;
    }

    public static List<ushort> RestoreOutsidePockets(Character character)
    {
        var restored = new List<ushort>();
        foreach (var (id, container) in frozen.ToList())
        {
            var item = container.Item;
            if (item == null || item.Removed || !PocketKits.IsInPocketOf(item, character))
            {
                Restore(container);
                frozen.Remove(id);
                restored.Add(id);
            }
        }
        return restored;
    }

    public static void RestoreAll()
    {
        foreach (var container in frozen.Values) { Restore(container); }
        frozen.Clear();
    }

    private static void Restore(ItemContainer container)
    {
        if (container.Item is { Removed: false }) { container.MovableFrame = true; }
    }
}
