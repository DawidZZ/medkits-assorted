using Barotrauma;

namespace MedkitsAssorted;

internal static class Clothing
{
    private static readonly Dictionary<Identifier, bool> uniformCache = new();

    public static bool IsUniform(Item item)
    {
        var id = item.Prefab.Identifier;
        if (uniformCache.TryGetValue(id, out bool cached)) { return cached; }
        bool result = item.AllowedSlots.Any(slot => slot.HasFlag(InvSlotType.InnerClothes));
        uniformCache[id] = result;
        return result;
    }

    public static bool IsMedicClothing(Item item) => Config.MedicClothes.Contains(item.Prefab.Identifier);

    public static bool IsPocketContainer(Item item) =>
        item.HasTag(Config.MedicPocketTag) || item.HasTag(Config.UniformPocketTag);

    public static bool FitsPocketOf(Item item, Item clothing) =>
        (item.HasTag(Config.MedicPocketTag) && IsMedicClothing(clothing)) ||
        (item.HasTag(Config.UniformPocketTag) && IsUniform(clothing));

    public static bool ListContains(string? joined, string identifier) =>
        !string.IsNullOrEmpty(joined) &&
        joined.Split(',').Any(id => string.Equals(id.Trim(), identifier, StringComparison.OrdinalIgnoreCase));

    public static void Reset() => uniformCache.Clear();
}
