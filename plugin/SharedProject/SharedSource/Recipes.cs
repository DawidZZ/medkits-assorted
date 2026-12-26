using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

internal static class Recipes
{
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
