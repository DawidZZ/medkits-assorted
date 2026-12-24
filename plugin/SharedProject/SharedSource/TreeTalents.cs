using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Barotrauma;
using Barotrauma.Items.Components;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Adds talents to whichever medic talent tree is loaded (vanilla or another mod's), instead of overriding the tree:
/// First Responder and Always Prepared of this mod, and Slightly Used of Coolers Assorted when that mod is enabled.
/// The tree XML is never changed in place: the tree is built from a modified copy, so disabling the plugin or
/// Coolers and rebuilding the tree restores it.
/// </summary>
internal static class TreeTalents
{
    private sealed record Injection(Identifier Talent, Identifier SubTree, Identifier Anchor, Func<bool> Enabled);

    private static readonly Identifier Job = "medicaldoctor".ToIdentifier();
    private const string CoolersPackage = "Coolers Assorted";
    public static readonly Identifier SlightlyUsed = "cla_slightlyused".ToIdentifier();

    /// <summary>Each talent joins the row of its anchor talent (as in the former tree override), or the subtree's last row.</summary>
    private static readonly Injection[] Injections =
    {
        new(Config.AlwaysPrepared, "medical_primary".ToIdentifier(), "blooddonor".ToIdentifier(), () => true),
        new(Config.FirstResponder, "medic".ToIdentifier(), "medicalexpertise".ToIdentifier(), () => true),
        new(SlightlyUsed, "medic".ToIdentifier(), "drsubmarine".ToIdentifier(), CoolersEnabled),
    };

    /// <summary>Coolers Assorted items that need Slightly Used when it's in a tree.</summary>
    public static readonly HashSet<Identifier> SlightlyUsedItems = new()
    {
        "cla_perfusionunit".ToIdentifier(),
        "cla_perfusionbox".ToIdentifier(),
    };

    private sealed class Built
    {
        public required ContentXElement Original;
        public required string Added;
    }

    /// <summary>Copies made by <see cref="Inject"/> -> the original tree element and the talents added.</summary>
    private static readonly ConditionalWeakTable<XElement, Built> built = new();

    /// <summary>False while the plugin unloads, so the tree is rebuilt as it was.</summary>
    private static bool active = true;

    private static bool CoolersEnabled() =>
        ContentPackageManager.EnabledPackages.All.Any(p => string.Equals(p.Name, CoolersPackage, StringComparison.OrdinalIgnoreCase));

    public static bool IsInAnyTree(Identifier talent) => TalentTree.JobTalentTrees.Any(tree => tree.TalentIsInTree(talent));

    [HarmonyPatch(typeof(TalentTree), MethodType.Constructor, typeof(ContentXElement), typeof(TalentTreesFile))]
    private static class TalentTreeConstructorPatch
    {
        private static void Prefix(ref ContentXElement element)
        {
            try
            {
                if (built.TryGetValue(element.Element, out var b)) { element = b.Original; }
                if (Inject(element, out string _) is { } copy) { element = copy; }
            }
            catch (Exception e) { Log.ReportOnce("tree:inject", "Failed to add talents to the medic talent tree", e); }
        }
    }

    /// <returns>A copy of the medic tree element with the talents added, or null if there's nothing to add.</returns>
    private static ContentXElement? Inject(ContentXElement tree, out string added)
    {
        added = "";
        if (!active || tree.GetAttributeIdentifier("jobidentifier", Identifier.Empty) != Job) { return null; }
        var xml = new XElement(tree.Element);
        var names = new List<string>();
        foreach (var injection in Injections)
        {
            if (!injection.Enabled()) { continue; }
            if (xml.Descendants("TalentOption").Any(o => Is(o, injection.Talent))) { continue; } // the tree has it already
            var rows = xml.Elements("SubTree").FirstOrDefault(s => Is(s, injection.SubTree))?.Elements("TalentOptions").ToList();
            if (rows == null || rows.Count == 0)
            {
                Log.ReportOnce("tree:nosubtree:" + injection.Talent,
                    $"The medic tree has no '{injection.SubTree}' subtree, {injection.Talent} isn't added (its recipes are unlocked for everyone).");
                continue;
            }
            var row = rows.FirstOrDefault(r => r.Elements("TalentOption").Any(o => Is(o, injection.Anchor)));
            if (row == null)
            {
                row = rows[^1];
                Log.ReportOnce("tree:noanchor:" + injection.Talent,
                    $"The '{injection.SubTree}' subtree was changed by another mod, {injection.Talent} goes into its last row.");
            }
            row.Add(new XElement("TalentOption", new XAttribute("identifier", injection.Talent.Value)));
            names.Add(injection.Talent.Value);
        }
        if (names.Count == 0) { return null; }
        added = string.Join(",", names);
        built.AddOrUpdate(xml, new Built { Original = tree, Added = added });
        return new ContentXElement(tree.ContentPackage, xml);
    }

    private static bool Is(XElement element, Identifier identifier) =>
        string.Equals(element.Attribute("identifier")?.Value?.Trim(), identifier.Value, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Rebuilds the loaded medic tree if it doesn't have the talents it should (it was built before the plugin
    /// started, or Coolers was enabled or disabled since). The constructor patch makes the actual change.
    /// </summary>
    public static void Sync()
    {
        try
        {
            if (!TalentTree.JobTalentTrees.TryGet(Job, out TalentTree? tree) || tree == null) { return; }
            var original = built.TryGetValue(tree.ConfigElement.Element, out var b) ? b.Original : tree.ConfigElement;
            string current = b?.Added ?? "";
            Inject(original, out string wanted); // dry run: the copy is discarded
            if (wanted == current) { return; }
            if (tree.ContentFile is not TalentTreesFile file) { return; }

            bool isOverride = TalentTree.JobTalentTrees.IsOverride(tree);
            var rebuilt = new TalentTree(original, file);
            TalentTree.JobTalentTrees.Remove(tree);
            TalentTree.JobTalentTrees.Add(rebuilt, isOverride);
            Log.Info(wanted.Length > 0 ? "Talents added to the medic talent tree: " + wanted : "Medic talent tree restored.");
        }
        catch (Exception e) { Log.ReportOnce("tree:sync", "Failed to update the medic talent tree", e); }
    }

    /// <summary>Restores the tree (before the game removes the patches).</summary>
    public static void Unload()
    {
        active = false;
        Sync();
        active = true;
    }

    /// <summary>The Coolers perfusion containers need Slightly Used when it's in a tree (their recipes need only skill).</summary>
    [HarmonyPatch(typeof(Fabricator), nameof(Fabricator.MissingRequiredRecipe))]
    private static class SlightlyUsedLockPatch
    {
        private static void Postfix(FabricationRecipe fabricableItem, Character character, ref bool __result)
        {
            if (__result) { return; }
            try
            {
                if (fabricableItem?.TargetItem?.Identifier is not { } id || !SlightlyUsedItems.Contains(id)) { return; }
                if (character == null || character.HasTalent(SlightlyUsed) || !IsInAnyTree(SlightlyUsed)) { return; }
                __result = true;
            }
            catch (Exception e) { Log.ReportOnce("tree:lock", "Error while checking a perfusion container recipe", e); }
        }
    }
}
