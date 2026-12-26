using Barotrauma;

namespace MedkitsAssorted;

internal static class Config
{
    public static readonly Identifier MedicPocketTag = "mka_medicpocket".ToIdentifier();

    public static readonly Identifier UniformPocketTag = "mka_uniformpocket".ToIdentifier();

    public static readonly HashSet<Identifier> MedicClothes = new()
    {
        "doctorsuniform1".ToIdentifier(),
        "doctorsuniform2".ToIdentifier(),
        "medicseparatistsuniform1".ToIdentifier(),
        "medicseparatistsuniform2".ToIdentifier(),
        "surgeonclothes".ToIdentifier(),
    };

    public static readonly string[] PocketRuleTags = { "smallitem", "medical", "chem" };

    public static readonly Identifier LargeSurgicalKit = "mka_largesurgicalkit".ToIdentifier();
    public static readonly Identifier BasicSurgicalKit = "mka_basicsurgicalkit".ToIdentifier();
    public static readonly Identifier LargeSurgicalKitWhite = "mka_largesurgicalkit_white".ToIdentifier();
    public static readonly Identifier BasicSurgicalKitWhite = "mka_basicsurgicalkit_white".ToIdentifier();

    public static readonly Dictionary<Identifier, Identifier> KitRepaints = new()
    {
        [LargeSurgicalKit] = LargeSurgicalKitWhite,
        [LargeSurgicalKitWhite] = LargeSurgicalKit,
        [BasicSurgicalKit] = BasicSurgicalKitWhite,
        [BasicSurgicalKitWhite] = BasicSurgicalKit,
    };

    public static readonly Identifier FirstResponder = "mka_firstresponder".ToIdentifier();
    public static readonly Identifier AlwaysPrepared = "mka_alwaysprepared".ToIdentifier();
    public static readonly Identifier SlightlyUsed = "cla_slightlyused".ToIdentifier();
    public static readonly Identifier OrganCourier = "cla_organcourier".ToIdentifier();

    public static readonly Dictionary<Identifier, Identifier> TalentLockedItems = new()
    {
        ["cla_limbperfusionbox".ToIdentifier()] = SlightlyUsed,
        ["cla_perfusionbox".ToIdentifier()] = SlightlyUsed,
        ["cla_transplantbackpack".ToIdentifier()] = OrganCourier,
    };

    public static readonly Dictionary<Identifier, Identifier[]> TalentRecipes = new()
    {
        [FirstResponder] = new[] { "mka_firstrespondervest".ToIdentifier(), "mka_medicalbackpack".ToIdentifier() },
        [AlwaysPrepared] = new[] { "mka_largemedicalbag".ToIdentifier() },
    };

    public static readonly string[] SurgicalKitTools =
        { "advscalpel", "advhemostat", "advretractors", "tweezers", "traumashears", "surgicaldrill", "surgerysaw" };

    public static readonly Identifier NeurotraumaMarker = "surgerytoolbox".ToIdentifier();
    public static readonly Identifier NtcsMarker = "surgerykit".ToIdentifier();
}
