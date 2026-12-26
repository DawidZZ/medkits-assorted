using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

[HarmonyPatch(typeof(Fabricator), nameof(Fabricator.MissingRequiredRecipe))]
internal static class TalentRecipeLock
{
    private static void Postfix(FabricationRecipe fabricableItem, Character character, ref bool __result)
    {
        if (__result) { return; }
        try
        {
            if (fabricableItem?.TargetItem?.Identifier is not { } id || !Config.TalentLockedItems.TryGetValue(id, out var talent)) { return; }
            if (character == null || character.HasTalent(talent) || !GameTalentTrees.IsInAnyTree(talent)) { return; }
            __result = true;
        }
        catch (Exception e) { Log.ReportOnce("tree:lock", "Error while checking a talent-locked recipe", e); }
    }
}
