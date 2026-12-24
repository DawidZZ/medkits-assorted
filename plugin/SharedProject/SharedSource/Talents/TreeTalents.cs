using Barotrauma;
using HarmonyLib;

namespace MedkitsAssorted;

internal static class TreeTalents
{
    private static readonly Identifier Job = "medicaldoctor".ToIdentifier();

    private static bool active = true;

    public static void Patch(Harmony harmony)
    {
        if (!GameTalentTrees.Available) { return; }
        try
        {
            harmony.Patch(GameTalentTrees.Constructor, prefix: new HarmonyMethod(AccessTools.Method(typeof(TreeTalents), nameof(TreeConstructorPrefix))));
        }
        catch (Exception e) { Log.ReportOnce("tree:patch", "Failed to patch the TalentTree constructor", e); }
    }

    public static void Sync()
    {
        try
        {
            if (!GameTalentTrees.Available) { return; }
            var tree = GameTalentTrees.All().FirstOrDefault(t => t.Identifier == Job);
            if (tree == null) { return; }
            var config = GameTalentTrees.ConfigElement(tree);
            var original = TalentInjector.OriginalOf(config);
            Inject(original, out string wanted);
            if (wanted == TalentInjector.AddedTo(config)) { return; }
            var file = tree.ContentFile;
            if (file == null || !GameTalentTrees.IsTreesFile(file)) { return; }

            GameTalentTrees.Replace(tree, original, file);
            Log.Info(wanted.Length > 0 ? "Talents added to the medic talent tree: " + wanted : "Medic talent tree restored.");
        }
        catch (Exception e) { Log.ReportOnce("tree:sync", "Failed to update the medic talent tree", e); }
    }

    public static void Unload()
    {
        active = false;
        Sync();
        active = true;
    }

    private static void TreeConstructorPrefix(ref ContentXElement element)
    {
        try
        {
            element = TalentInjector.OriginalOf(element);
            if (Inject(element, out string _) is { } copy) { element = copy; }
        }
        catch (Exception e) { Log.ReportOnce("tree:inject", "Failed to add talents to the medic talent tree", e); }
    }

    private static ContentXElement? Inject(ContentXElement tree, out string added)
    {
        added = "";
        if (!active || tree.GetAttributeIdentifier("jobidentifier", Identifier.Empty) != Job) { return null; }
        return TalentInjector.Inject(tree, out added);
    }
}
