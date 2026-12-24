using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Coolers Assorted defines the talent Slightly Used (not in any tree) and the perfusion containers. When that mod is
/// enabled, the talent is added to the medic specialization of whichever medic tree is loaded (vanilla, ours or
/// another mod's), so no mod has to override the tree for it, and the containers then need the talent.
/// The tree XML is never changed in place: the tree is built from a copy, so disabling Coolers restores it.
/// </summary>
internal static class CoolersTalent
{
    private const string PackageName = "Coolers Assorted";
    private static readonly Identifier Talent = "cla_slightlyused".ToIdentifier();
    private static readonly Identifier Job = "medicaldoctor".ToIdentifier();
    private static readonly Identifier SubTree = "medic".ToIdentifier();
    /// <summary>The talent joins the row with this talent (third row of the vanilla medic specialization).</summary>
    private static readonly Identifier AnchorTalent = "drsubmarine".ToIdentifier();

    public static readonly HashSet<Identifier> LockedItems = new()
    {
        "cla_perfusionunit".ToIdentifier(),
        "cla_perfusionbox".ToIdentifier(),
    };

    /// <summary>Copies built by <see cref="Inject"/> -> the original tree element.</summary>
    private static readonly ConditionalWeakTable<XElement, ContentXElement> originals = new();

    /// <summary>False while the plugin unloads, so the trees are rebuilt without the talent.</summary>
    private static bool active = true;

    private static bool CoolersEnabled() =>
        ContentPackageManager.EnabledPackages.All.Any(p => string.Equals(p.Name, PackageName, StringComparison.OrdinalIgnoreCase));

    /// <summary>The talent is in a tree, so the containers need it (otherwise they stay available to everyone).</summary>
    public static bool IsInTree() => TalentTree.JobTalentTrees.Any(tree => tree.TalentIsInTree(Talent));

    [HarmonyPatch(typeof(TalentTree), MethodType.Constructor, typeof(ContentXElement), typeof(TalentTreesFile))]
    private static class TalentTreeConstructorPatch
    {
        private static void Prefix(ref ContentXElement element)
        {
            try
            {
                if (originals.TryGetValue(element.Element, out var original)) { element = original; }
                if (active && CoolersEnabled() && Inject(element) is { } copy) { element = copy; }
            }
            catch (Exception e) { Log.ReportOnce("coolers:inject", "Failed to add the Slightly Used talent to the medic tree", e); }
        }
    }

    /// <returns>A copy of the tree element with the talent added, or null if this isn't the medic tree or it already has it.</returns>
    private static ContentXElement? Inject(ContentXElement tree)
    {
        if (tree.GetAttributeIdentifier("jobidentifier", Identifier.Empty) != Job) { return null; }
        var xml = new XElement(tree.Element);
        if (xml.Descendants("TalentOption").Any(o => Is(o, Talent))) { return null; }

        var subTree = xml.Elements("SubTree").FirstOrDefault(s => Is(s, SubTree));
        var rows = subTree?.Elements("TalentOptions").ToList();
        if (rows == null || rows.Count == 0)
        {
            Log.ReportOnce("coolers:nosubtree", "The medic tree has no 'medic' specialization, Slightly Used isn't added (its recipes stay unlocked).");
            return null;
        }
        var row = rows.FirstOrDefault(r => r.Elements("TalentOption").Any(o => Is(o, AnchorTalent)));
        if (row == null)
        {
            row = rows[^1];
            Log.ReportOnce("coolers:noanchor", "The medic specialization was changed by another mod, Slightly Used goes into its last row.");
        }
        row.Add(new XElement("TalentOption", new XAttribute("identifier", Talent.Value)));

        var copy = new ContentXElement(tree.ContentPackage, xml);
        originals.AddOrUpdate(xml, tree);
        return copy;
    }

    private static bool Is(XElement element, Identifier identifier) =>
        string.Equals(element.Attribute("identifier")?.Value?.Trim(), identifier.Value, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Rebuilds the loaded medic tree if it doesn't match the current state (it was built before the plugin started,
    /// or Coolers was enabled or disabled since). The constructor patch does the actual change.
    /// </summary>
    public static void Sync()
    {
        try
        {
            if (!TalentTree.JobTalentTrees.TryGet(Job, out TalentTree? tree) || tree == null) { return; }
            bool want = active && CoolersEnabled();
            bool has = tree.TalentIsInTree(Talent);
            bool ours = originals.TryGetValue(tree.ConfigElement.Element, out _);
            if (want == has || (has && !ours)) { return; } // nothing to do, or another mod has put the talent there itself
            if (tree.ContentFile is not TalentTreesFile file) { return; }

            bool isOverride = TalentTree.JobTalentTrees.IsOverride(tree);
            var rebuilt = new TalentTree(tree.ConfigElement, file);
            TalentTree.JobTalentTrees.Remove(tree);
            TalentTree.JobTalentTrees.Add(rebuilt, isOverride);
            Log.Info(rebuilt.TalentIsInTree(Talent) ? "Slightly Used (Coolers Assorted) added to the medic talent tree." : "Slightly Used removed from the medic talent tree.");
        }
        catch (Exception e) { Log.ReportOnce("coolers:sync", "Failed to update the medic talent tree for Coolers Assorted", e); }
    }

    public static void Unload()
    {
        active = false;
        Sync();
        active = true;
    }

    /// <summary>The perfusion containers need Slightly Used when it's in a tree.</summary>
    [HarmonyPatch(typeof(Fabricator), nameof(Fabricator.MissingRequiredRecipe))]
    private static class RecipeLockPatch
    {
        private static void Postfix(FabricationRecipe fabricableItem, Character character, ref bool __result)
        {
            if (__result) { return; }
            try
            {
                var target = fabricableItem?.TargetItem?.Identifier;
                if (target is not { } id || !LockedItems.Contains(id)) { return; }
                if (character == null || character.HasTalent(Talent) || !IsInTree()) { return; }
                __result = true;
            }
            catch (Exception e) { Log.ReportOnce("coolers:lock", "Error while checking a perfusion container recipe", e); }
        }
    }
}
