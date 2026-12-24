using System.Reflection;
using Barotrauma;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// The Basic Surgical Kit enables the surgical tool buttons in the Neurotrauma CS health menu, like NTCS's own
/// surgery kit. NTCS is a LuaCs C# mod, not a plugin, so its type is looked up at runtime once LuaCs has loaded it.
/// If it isn't found by the first round, Inventory.FindItemByIdentifier("surgerykit") also accepts a basic kit.
/// </summary>
internal static class NtcsHealthMenu
{
    private const string ButtonsHuiType = "Neurotrauma.ClientSource.ButtonsHUI";
    private const string HasRequiredItemMethod = "HasRequiredItem";

    private static readonly Identifier[] BasicKits = { Config.BasicSurgicalKit, Config.BasicSurgicalKitWhite };

    private static bool patchedNtcs, patchedFallback;
    private static Barotrauma.PluginRoundStartedDelegate? roundStarted;

    public static void Init()
    {
        roundStarted = _ => OnRoundStarted();
        Plugin.Hooks.RegisterHook(roundStarted);
    }

    public static void Dispose()
    {
        if (roundStarted != null) { Plugin.Hooks.DeregisterHook(roundStarted); }
        roundStarted = null;
        patchedNtcs = patchedFallback = false;
    }

    /// <summary>Patches NTCS if it's loaded. Safe to call repeatedly.</summary>
    public static bool TryPatch()
    {
        if (patchedNtcs) { return true; }
        try
        {
            var type = FindType(ButtonsHuiType);
            var method = type == null ? null : AccessTools.Method(type, HasRequiredItemMethod, new[] { typeof(Identifier) });
            if (method == null) { return false; }
            Plugin.Harmony.GetHarmony().Patch(method,
                postfix: new HarmonyMethod(typeof(NtcsHealthMenu).GetMethod(nameof(HasRequiredItemPostfix), BindingFlags.Static | BindingFlags.NonPublic)));
            patchedNtcs = true;
        }
        catch (Exception e) { Log.ReportOnce("ntcs", "Failed to patch the Neurotrauma CS health menu", e); }
        return patchedNtcs;
    }

    private static void OnRoundStarted()
    {
        if (TryPatch() || patchedFallback || !Mods.HasNTCS) { return; }
        try
        {
            Plugin.Harmony.GetHarmony().Patch(
                AccessTools.Method(typeof(Inventory), nameof(Inventory.FindItemByIdentifier), new[] { typeof(Identifier), typeof(bool) }),
                postfix: new HarmonyMethod(typeof(NtcsHealthMenu).GetMethod(nameof(FindItemByIdentifierPostfix), BindingFlags.Static | BindingFlags.NonPublic)));
            patchedFallback = true;
            Log.Info("Neurotrauma CS health menu class not found, using the item lookup fallback for the Basic Surgical Kit.");
        }
        catch (Exception e) { Log.ReportOnce("ntcsfallback", "Failed to patch the item lookup for the Basic Surgical Kit", e); }
    }

    /// <summary>LuaCs loads C# mods into their own load contexts, all of which are listed by the AppDomain.</summary>
    private static Type? FindType(string fullName)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(fullName, throwOnError: false);
            if (type != null) { return type; }
        }
        return null;
    }

    private static Item? FindBasicKit(Inventory inventory, bool recursive)
    {
        foreach (var identifier in BasicKits)
        {
            var kit = inventory.FindItemByIdentifier(identifier, recursive);
            if (kit != null) { return kit; }
        }
        return null;
    }

    private static bool ControlledHasBasicKit()
    {
        var inventory = Character.Controlled?.Inventory;
        return inventory != null && FindBasicKit(inventory, recursive: true) != null;
    }

    private static void HasRequiredItemPostfix(ref bool __result)
    {
        if (__result) { return; }
        try
        {
            if (ControlledHasBasicKit()) { __result = true; }
        }
        catch (Exception e) { Log.ReportOnce("ntcsbutton", "Error while checking for the Basic Surgical Kit", e); }
    }

    private static void FindItemByIdentifierPostfix(Inventory __instance, Identifier identifier, bool recursive, ref Item? __result)
    {
        if (__result != null || identifier != Config.NtcsMarker) { return; }
        try { __result = FindBasicKit(__instance, recursive); }
        catch (Exception e) { Log.ReportOnce("ntcsfallback:find", "Error while looking for the Basic Surgical Kit", e); }
    }
}
