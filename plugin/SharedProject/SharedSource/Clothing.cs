using Barotrauma;

namespace MedkitsAssorted;

internal static class Clothing
{
    private static readonly Dictionary<Identifier, bool> uniformCache = new();

    /// <summary>Clothing worn in the inner clothes (uniform) slot.</summary>
    public static bool IsUniform(Item item)
    {
        var id = item.Prefab.Identifier;
        if (uniformCache.TryGetValue(id, out bool cached)) { return cached; }
        bool result = item.AllowedSlots.Any(slot => slot.HasFlag(InvSlotType.InnerClothes));
        uniformCache[id] = result;
        return result;
    }

    public static bool IsMedicClothing(Item item) => Config.MedicClothes.Contains(item.Prefab.Identifier);

    public static bool FitsPocketOf(Identifier itemIdentifier, Item clothing)
    {
        if (itemIdentifier == Config.Medkit) { return IsMedicClothing(clothing); }
        if (itemIdentifier == Config.Ifak) { return IsUniform(clothing); }
        return false;
    }

    /// <summary>Does a comma-separated identifier list contain the identifier (case-insensitive)?</summary>
    public static bool ListContains(string? joined, string identifier) =>
        !string.IsNullOrEmpty(joined) &&
        joined.Split(',').Any(id => string.Equals(id.Trim(), identifier, StringComparison.OrdinalIgnoreCase));

    public static void Reset() => uniformCache.Clear();
}
