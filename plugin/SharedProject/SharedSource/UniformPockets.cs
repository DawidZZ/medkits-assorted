using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Items tagged <c>mka_medicpocket</c> (the Medkit) fit the pockets of medic uniforms, and items tagged
/// <c>mka_uniformpocket</c> (the IFAK) the small-item pockets of any uniform: the tags are added to the uniforms'
/// containable item rules when the containers load. Other mods can tag their items to use this.
/// </summary>
[HarmonyPatch(typeof(ItemContainer), nameof(ItemContainer.OnItemLoaded))]
internal static class UniformPockets
{
    private static void Prefix(ItemContainer __instance)
    {
        try { AllowKitsInPockets(__instance); }
        catch (Exception e) { Log.ReportOnce("pockets", "Failed to add medkits to uniform pockets", e); }
    }

    /// <summary>Items that loaded before the plugin (e.g. the mod enabled mid-session).</summary>
    public static void ApplyToExistingItems()
    {
        foreach (var item in Item.ItemList.ToList())
        {
            var container = item.GetComponent<ItemContainer>();
            if (container == null) { continue; }
            try { AllowKitsInPockets(container); }
            catch (Exception e) { Log.ReportOnce("pockets", "Failed to add medkits to uniform pockets", e); }
        }
    }

    private static void AllowKitsInPockets(ItemContainer container)
    {
        var clothing = container.Item;
        if (clothing == null) { return; }
        bool medic = Clothing.IsMedicClothing(clothing);
        bool uniform = Clothing.IsUniform(clothing);
        if (!medic && !uniform) { return; }

        foreach (var rule in container.ContainableItems)
        {
            if (medic) { AddToRule(rule, Config.MedicPocketTag.Value); }
            if (uniform && IsPocketRule(rule))
            {
                AddToRule(rule, Config.UniformPocketTag.Value);
                Log.ReportOnce("pocket:" + clothing.Prefab.Identifier, "Uniform pocket items fit the pockets of: " + clothing.Prefab.Identifier);
            }
        }
    }

    private static void AddToRule(RelatedItem rule, string identifier)
    {
        string joined = rule.JoinedIdentifiers;
        if (Clothing.ListContains(joined, identifier)) { return; }
        rule.JoinedIdentifiers = string.IsNullOrEmpty(joined) ? identifier : joined + "," + identifier;
    }

    private static bool IsPocketRule(RelatedItem rule) =>
        Config.PocketRuleTags.Any(tag => Clothing.ListContains(rule.JoinedIdentifiers, tag));
}
