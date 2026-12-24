using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Recipe unlocks: talent recipes when the talent isn't in any tree, and the surgical kits (Neurotrauma):
/// Basic Surgical Kit with NTCS, the white Large Surgical Kit for everyone, the red one with Always Prepared.
/// </summary>
internal static class Recipes
{
    /// <summary>Set while the fabricator UI filters its list (client), so every kit recipe shows up there.</summary>
    internal static bool FilteringFabricator { get; set; }

    public static bool IsUnlocked(Character character, Identifier id)
    {
        if (Mods.IsFreeRecipe(id)) { return true; }
        if (!Mods.HasNT) { return false; }

        if (id == Config.BasicSurgicalKit || id == Config.BasicSurgicalKitWhite) { return Mods.HasNTCS; }
        if (id == Config.LargeSurgicalKitWhite) { return true; }
        if (id == Config.LargeSurgicalKit)
        {
            return FilteringFabricator || Mods.IsTalentMissing(Config.AlwaysPrepared) || character.HasTalent(Config.AlwaysPrepared);
        }
        return false;
    }

    /// <summary>The kit a repaint recipe is made from, or null if the recipe isn't a repaint (one ingredient: the other kit).</summary>
    public static Identifier? RepaintSource(FabricationRecipe recipe)
    {
        if (recipe.TargetItem == null || !Config.KitRepaints.TryGetValue(recipe.TargetItem.Identifier, out var source)) { return null; }
        if (recipe.RequiredItems.Length != 1) { return null; }
        return recipe.RequiredItems[0].ItemPrefabs.Any(prefab => prefab.Identifier == source) ? source : null;
    }

    [HarmonyPatch(typeof(Character), nameof(Character.HasRecipeForItem))]
    private static class HasRecipeForItemPatch
    {
        private static void Postfix(Character __instance, Identifier recipeIdentifier, ref bool __result)
        {
            if (__result) { return; }
            try
            {
                if (IsUnlocked(__instance, recipeIdentifier)) { __result = true; }
            }
            catch (Exception e) { Log.ReportOnce("recipes", "Error while checking a recipe", e); }
        }
    }

    /// <summary>The red kit's repaint recipe needs no talent (the regular red kit recipe does).</summary>
    [HarmonyPatch(typeof(Fabricator), nameof(Fabricator.MissingRequiredRecipe))]
    private static class MissingRequiredRecipePatch
    {
        private static void Postfix(FabricationRecipe fabricableItem, ref bool __result)
        {
            if (!__result) { return; }
            try
            {
                if (fabricableItem?.TargetItem?.Identifier == Config.LargeSurgicalKit && Mods.HasNT && RepaintSource(fabricableItem) != null)
                {
                    __result = false;
                }
            }
            catch (Exception e) { Log.ReportOnce("repaintrecipe", "Error while checking a repaint recipe", e); }
        }
    }
}
