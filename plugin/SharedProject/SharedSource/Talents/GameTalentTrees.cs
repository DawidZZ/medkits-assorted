using System.Collections;
using System.Reflection;
using Barotrauma;
using HarmonyLib;

namespace MedkitsAssorted;

internal static class GameTalentTrees
{
    private static readonly Type? TreeType = AccessTools.TypeByName("Barotrauma.TalentTree");
    private static readonly Type? TreesFileType = AccessTools.TypeByName("Barotrauma.TalentTreesFile");
    private static readonly ConstructorInfo? TreeConstructor = TreeType == null || TreesFileType == null ? null
        : AccessTools.Constructor(TreeType, new[] { typeof(ContentXElement), TreesFileType });
    private static readonly FieldInfo? JobTalentTreesField = TreeType == null ? null : AccessTools.Field(TreeType, "JobTalentTrees");
    private static readonly MethodInfo? TalentIsInTreeMethod = TreeType == null ? null : AccessTools.Method(TreeType, "TalentIsInTree", new[] { typeof(Identifier) });
    private static readonly PropertyInfo? ConfigElementProperty = TreeType == null ? null : AccessTools.Property(TreeType, "ConfigElement");

    public static bool Available
    {
        get
        {
            bool ok = TreeConstructor != null && JobTalentTreesField != null && TalentIsInTreeMethod != null && ConfigElementProperty != null;
            if (!ok) { Log.ReportOnce("tree:reflect", "The game's TalentTree changed (game update?), talents can't be added to the medic tree."); }
            return ok;
        }
    }

    public static ConstructorInfo Constructor => TreeConstructor!;

    private static object? Collection => JobTalentTreesField?.GetValue(null);

    public static IEnumerable<Prefab> All() => (Collection as IEnumerable)?.OfType<Prefab>() ?? Enumerable.Empty<Prefab>();

    public static bool IsInAnyTree(Identifier talent) => Available && All().Any(tree => TalentIsInTree(tree, talent));

    public static ContentXElement ConfigElement(Prefab tree) => (ContentXElement)ConfigElementProperty!.GetValue(tree)!;

    public static bool IsTreesFile(ContentFile file) => TreesFileType!.IsInstanceOfType(file);

    public static void Replace(Prefab tree, ContentXElement element, ContentFile file)
    {
        bool isOverride = (bool)CallCollection("IsOverride", tree)!;
        var rebuilt = (Prefab)Constructor.Invoke(new object[] { element, file });
        CallCollection("Remove", tree);
        CallCollection("Add", rebuilt, isOverride);
    }

    private static bool TalentIsInTree(Prefab tree, Identifier talent) => (bool)TalentIsInTreeMethod!.Invoke(tree, new object[] { talent })!;

    private static object? CallCollection(string method, params object[] args)
    {
        var collection = Collection ?? throw new InvalidOperationException("TalentTree.JobTalentTrees is null");
        var m = AccessTools.Method(collection.GetType(), method, args.Select(a => a.GetType() == typeof(bool) ? typeof(bool) : TreeType!).ToArray())
            ?? throw new MissingMethodException(collection.GetType().FullName, method);
        return m.Invoke(collection, args);
    }
}
