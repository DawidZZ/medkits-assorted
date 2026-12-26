using Barotrauma;

namespace MedkitsAssorted;

internal static class PocketKits
{
    public static bool IsKit(Item? item) => item is { Removed: false } && Clothing.IsPocketContainer(item);

    public static bool IsInPocketOf(Item item, Character character)
    {
        if (item.ParentInventory is not ItemInventory pocket) { return false; }
        if (pocket.Owner is not Item clothing) { return false; }
        if (!Clothing.FitsPocketOf(item, clothing)) { return false; }
        var owner = clothing.ParentInventory?.Owner;
        return owner != null && owner.ID == character.ID;
    }
}
