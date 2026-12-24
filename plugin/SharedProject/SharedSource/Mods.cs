using Barotrauma;

namespace MedkitsAssorted;

internal static class Mods
{
    private const double CacheSeconds = 5.0;

    private static double checkedAt = double.NegativeInfinity;
    private static bool hasNt, hasNtcs;
    private static readonly HashSet<Identifier> missingTalents = new();
    private static readonly HashSet<Identifier> freeRecipes = new();
    private static readonly HashSet<Identifier> reportedMissing = new();

    public static bool HasNT { get { Refresh(); return hasNt; } }

    public static bool HasNTCS { get { Refresh(); return hasNtcs; } }

    public static bool IsTalentMissing(Identifier talent) { Refresh(); return missingTalents.Contains(talent); }

    public static bool IsFreeRecipe(Identifier recipe) { Refresh(); return freeRecipes.Contains(recipe); }

    public static void Reset()
    {
        checkedAt = double.NegativeInfinity;
        missingTalents.Clear();
        freeRecipes.Clear();
        reportedMissing.Clear();
    }

    private static void Refresh()
    {
        if (Timing.TotalTime - checkedAt < CacheSeconds && Timing.TotalTime >= checkedAt) { return; }
        checkedAt = Timing.TotalTime;

        hasNt = ItemPrefab.Prefabs.ContainsKey(Config.NeurotraumaMarker);
        hasNtcs = ItemPrefab.Prefabs.ContainsKey(Config.NtcsMarker);

        missingTalents.Clear();
        freeRecipes.Clear();
        try
        {
            foreach (var (talent, recipes) in Config.TalentRecipes)
            {
                if (GameTalentTrees.IsInAnyTree(talent)) { continue; }
                missingTalents.Add(talent);
                foreach (var recipe in recipes) { freeRecipes.Add(recipe); }
                if (reportedMissing.Add(talent))
                {
                    Log.Info($"Talent {talent} isn't in any talent tree (the plugin couldn't place it), its recipes are unlocked for everyone.");
                }
            }
        }
        catch (Exception e)
        {
            Log.ReportOnce("talenttree", "Error while checking the talent trees", e);
        }
    }
}
