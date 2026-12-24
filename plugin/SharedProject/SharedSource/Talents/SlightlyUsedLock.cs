using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

[HarmonyPatch(typeof(Fabricator), nameof(Fabricator.MissingRequiredRecipe))]
internal static class SlightlyUsedLock
{
    private static void Postfix(FabricationRecipe fabricableItem, Character character, ref bool __result)
    {
        if (__result) { return; }
        try
        {
            if (fabricableItem?.TargetItem?.Identifier is not { } id || !Config.SlightlyUsedItems.Contains(id)) { return; }
            if (character == null || character.HasTalent(Config.SlightlyUsed) || !GameTalentTrees.IsInAnyTree(Config.SlightlyUsed)) { return; }
            __result = true;
        }
        catch (Exception e) { Log.ReportOnce("tree:lock", "Error while checking a perfusion container recipe", e); }
    }
}
