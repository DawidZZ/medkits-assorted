using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// The fabricator groups recipes by the target item's category, so the repaint recipes would sit with the kits in
/// Equipment. A recipe has no category of its own (and the red kit's repaint shares its target with the regular
/// recipes), so the category filter is corrected afterwards: repaints are hidden under Equipment and shown under Misc.
/// </summary>
[HarmonyPatch(typeof(Fabricator), "FilterEntities")]
internal static class FabricatorList
{
    private const MapEntityCategory RepaintCategory = MapEntityCategory.Misc;

    private static readonly Func<Fabricator, FabricationRecipe, IReadOnlyDictionary<Identifier, List<Item>>, Character?, bool>? CanBeFabricated =
        Reflect.Method<Func<Fabricator, FabricationRecipe, IReadOnlyDictionary<Identifier, List<Item>>, Character?, bool>>(
            typeof(Fabricator), "CanBeFabricated");

    private static readonly Action<Fabricator>? HideEmptyItemListCategories =
        Reflect.Method<Action<Fabricator>>(typeof(Fabricator), "HideEmptyItemListCategories");

    private static void Prefix() => Recipes.FilteringFabricator = true;

    private static void Postfix(
        Fabricator __instance, MapEntityCategory? category, string filter,
        GUIListBox ___itemList, GUITickBox? ___availableOnlyTickBox,
        Dictionary<Identifier, List<Item>> ___availableIngredients, GUITextBlock? ___nothingToShowText)
    {
        Recipes.FilteringFabricator = false;
        if (category == null) { return; } // "All": nothing to correct
        try
        {
            if (!Mods.HasNT || CanBeFabricated == null || HideEmptyItemListCategories == null) { return; }
            bool showRepaints = category == RepaintCategory;
            bool onlyAvailable = ___availableOnlyTickBox is { Selected: true };
            bool changed = false;
            foreach (var child in ___itemList.Content.Children)
            {
                if (child.UserData is not FabricationRecipe recipe || Recipes.RepaintSource(recipe) == null) { continue; }
                bool visible = showRepaints && Unlocked(recipe) && MatchesFilter(recipe, filter) &&
                    (!onlyAvailable || CanBeFabricated(__instance, recipe, ___availableIngredients, Character.Controlled));
                if (child.Visible != visible)
                {
                    child.Visible = visible;
                    changed = true;
                }
            }
            if (!changed) { return; }
            HideEmptyItemListCategories(__instance);
            if (___nothingToShowText != null)
            {
                ___nothingToShowText.Visible = !___itemList.Content.Children.Any(c => c.Visible && c.UserData is FabricationRecipe);
            }
        }
        catch (Exception e) { Log.ReportOnce("repaintlist", "Error while sorting repaint recipes in the fabricator", e); }
    }

    /// <summary>Clears the flag even if the original method throws.</summary>
    private static void Finalizer() => Recipes.FilteringFabricator = false;

    private static bool MatchesFilter(FabricationRecipe recipe, string? filter) =>
        string.IsNullOrWhiteSpace(filter) ||
        recipe.DisplayName.Value.Contains(filter, StringComparison.OrdinalIgnoreCase);

    /// <summary>Same rule as the recipe unlocks: the Basic Surgical Kit needs NTCS.</summary>
    private static bool Unlocked(FabricationRecipe recipe)
    {
        var target = recipe.TargetItem.Identifier;
        if (target == Config.BasicSurgicalKit || target == Config.BasicSurgicalKitWhite) { return Mods.HasNTCS; }
        return true;
    }
}
