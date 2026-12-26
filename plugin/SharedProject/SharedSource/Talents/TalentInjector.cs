using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Barotrauma;

namespace MedkitsAssorted;

internal static class TalentInjector
{
    private sealed record Injection(Identifier Talent, Identifier SubTree, Identifier Anchor, Func<bool> Enabled);

    private sealed class Built
    {
        public required ContentXElement Original;
        public required string Added;
    }

    private const string OrganTransportPackage = "Organ Transport Assorted";

    private static readonly Injection[] Injections =
    {
        new(Config.AlwaysPrepared, "medical_primary".ToIdentifier(), "blooddonor".ToIdentifier(), () => true),
        new(Config.FirstResponder, "medic".ToIdentifier(), "medicalexpertise".ToIdentifier(), () => true),
        new(Config.SlightlyUsed, "medic".ToIdentifier(), "drsubmarine".ToIdentifier(), OrganTransportEnabled),
        new(Config.OrganCourier, "medic".ToIdentifier(), "medicalassistance".ToIdentifier(), OrganTransportEnabled),
    };

    private static readonly ConditionalWeakTable<XElement, Built> built = new();

    public static ContentXElement OriginalOf(ContentXElement tree) =>
        built.TryGetValue(tree.Element, out var b) ? b.Original : tree;

    public static string AddedTo(ContentXElement tree) =>
        built.TryGetValue(tree.Element, out var b) ? b.Added : "";

    public static ContentXElement? Inject(ContentXElement tree, out string added)
    {
        added = "";
        var xml = new XElement(tree.Element);
        var names = new List<string>();
        foreach (var injection in Injections)
        {
            if (injection.Enabled() && TryAdd(xml, injection)) { names.Add(injection.Talent.Value); }
        }
        if (names.Count == 0) { return null; }
        added = string.Join(",", names);
        built.AddOrUpdate(xml, new Built { Original = tree, Added = added });
        return new ContentXElement(tree.ContentPackage, xml);
    }

    private static bool TryAdd(XElement tree, Injection injection)
    {
        if (tree.Descendants("TalentOption").Any(o => Is(o, injection.Talent))) { return false; }
        var rows = tree.Elements("SubTree").FirstOrDefault(s => Is(s, injection.SubTree))?.Elements("TalentOptions").ToList();
        if (rows == null || rows.Count == 0)
        {
            Log.ReportOnce("tree:nosubtree:" + injection.Talent,
                $"The medic tree has no '{injection.SubTree}' subtree, {injection.Talent} isn't added (its recipes are unlocked for everyone).");
            return false;
        }
        var row = rows.FirstOrDefault(r => r.Elements("TalentOption").Any(o => Is(o, injection.Anchor)));
        if (row == null)
        {
            row = rows[^1];
            Log.ReportOnce("tree:noanchor:" + injection.Talent,
                $"The '{injection.SubTree}' subtree was changed by another mod, {injection.Talent} goes into its last row.");
        }
        row.Add(new XElement("TalentOption", new XAttribute("identifier", injection.Talent.Value)));
        return true;
    }

    private static bool OrganTransportEnabled() =>
        ContentPackageManager.EnabledPackages.All.Any(p => string.Equals(p.Name, OrganTransportPackage, StringComparison.OrdinalIgnoreCase));

    private static bool Is(XElement element, Identifier identifier) =>
        string.Equals(element.Attribute("identifier")?.Value?.Trim(), identifier.Value, StringComparison.OrdinalIgnoreCase);
}
