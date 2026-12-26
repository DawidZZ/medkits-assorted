using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

[HarmonyPatch(typeof(Fabricator), "Fabricate")]
internal static class SurgicalKits
{
    private static bool Prefix(Fabricator __instance, FabricationRecipe? ___fabricatedItem)
    {
#if CLIENT
        if (GameMain.IsMultiplayer) { return true; }
#endif
        var recipe = ___fabricatedItem;
        if (recipe?.TargetItem == null) { return true; }
        try
        {
            if (!Mods.HasNT) { return true; }
            if (Recipes.RepaintSource(recipe) is Identifier source)
            {
                return !KitRepaint.TryRepaint(__instance, recipe, source);
            }
            if (recipe.TargetItem.Identifier == Config.LargeSurgicalKit && recipe.RequiredItems.Length > 1)
            {
                KitTools.BeginFabrication();
            }
        }
        catch (Exception e) { Log.ReportOnce("kitfab", "Error while fabricating a surgical kit", e); }
        return true;
    }

    private static void Finalizer() => KitTools.EndFabrication();
}
