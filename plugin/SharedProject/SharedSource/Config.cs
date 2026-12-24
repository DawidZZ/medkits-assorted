using Barotrauma;

namespace MedkitsAssorted;

internal static class Config
{
    /// <summary>
    /// Items with this tag fit the pockets of medic uniforms (<see cref="MedicClothes"/>) and open from there.
    /// Other mods can use it too (the Medkit has it).
    /// </summary>
    public static readonly Identifier MedicPocketTag = "mka_medicpocket".ToIdentifier();

    /// <summary>Items with this tag fit the small-item pockets of any uniform and open from there (the IFAK has it).</summary>
    public static readonly Identifier UniformPocketTag = "mka_uniformpocket".ToIdentifier();

    /// <summary>Clothes whose pockets accept the Medkit. Missing ones (e.g. surgeonclothes without Surgery Plus) never show up.</summary>
    public static readonly HashSet<Identifier> MedicClothes = new()
    {
        "doctorsuniform1".ToIdentifier(),
        "doctorsuniform2".ToIdentifier(),
        "medicseparatistsuniform1".ToIdentifier(),
        "medicseparatistsuniform2".ToIdentifier(),
        "surgeonclothes".ToIdentifier(), // NT Surgery Plus / NTCS Surgery Plus
    };

    /// <summary>Uniform pocket rules that accept <see cref="UniformPocketTag"/> items: the ones for small items.</summary>
    public static readonly string[] PocketRuleTags = { "smallitem", "medical", "chem" };

    public static readonly Identifier LargeSurgicalKit = "mka_largesurgicalkit".ToIdentifier();
    public static readonly Identifier BasicSurgicalKit = "mka_basicsurgicalkit".ToIdentifier();
    public static readonly Identifier LargeSurgicalKitWhite = "mka_largesurgicalkit_white".ToIdentifier();
    public static readonly Identifier BasicSurgicalKitWhite = "mka_basicsurgicalkit_white".ToIdentifier();

    /// <summary>Repaint recipes: target kit -> the kit it is made from (SurgicalKits keeps the contents).</summary>
    public static readonly Dictionary<Identifier, Identifier> KitRepaints = new()
    {
        [LargeSurgicalKit] = LargeSurgicalKitWhite,
        [LargeSurgicalKitWhite] = LargeSurgicalKit,
        [BasicSurgicalKit] = BasicSurgicalKitWhite,
        [BasicSurgicalKitWhite] = BasicSurgicalKit,
    };

    public static readonly Identifier FirstResponder = "mka_firstresponder".ToIdentifier();
    public static readonly Identifier AlwaysPrepared = "mka_alwaysprepared".ToIdentifier();

    /// <summary>
    /// Recipes from each talent's &lt;AddedRecipe&gt; (Talents.xml), unlocked for everyone when the talent isn't in any tree.
    /// The Large Surgical Kit (Always Prepared, NT only) is handled in <see cref="Recipes"/>.
    /// </summary>
    public static readonly Dictionary<Identifier, Identifier[]> TalentRecipes = new()
    {
        [FirstResponder] = new[] { "mka_firstrespondervest".ToIdentifier(), "mka_medicalbackpack".ToIdentifier() },
        [AlwaysPrepared] = new[] { "mka_largemedicalbag".ToIdentifier() },
    };

    /// <summary>Tools put into a Large Surgical Kit made with the (kit) recipe (like NT's surgerytoolboxset).</summary>
    public static readonly string[] SurgicalKitTools =
        { "advscalpel", "advhemostat", "advretractors", "tweezers", "traumashears", "surgicaldrill", "surgerysaw" };

    // Items whose presence tells which medical mods are enabled
    public static readonly Identifier NeurotraumaMarker = "surgerytoolbox".ToIdentifier();
    public static readonly Identifier NtcsMarker = "surgerykit".ToIdentifier();
}
