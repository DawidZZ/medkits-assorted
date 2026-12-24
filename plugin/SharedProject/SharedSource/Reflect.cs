using System.Reflection;
using HarmonyLib;

namespace MedkitsAssorted;

/// <summary>
/// Access to private game members. A member that no longer exists after a game update yields null and a console
/// message, so only the feature using it stops working (as a failing Lua script did), instead of the static
/// initializer throwing every frame.
/// </summary>
internal static class Reflect
{
    public static T? Method<T>(Type type, string name) where T : Delegate
    {
        try
        {
            var method = AccessTools.Method(type, name);
            if (method != null) { return AccessTools.MethodDelegate<T>(method); }
            Log.ReportOnce("reflect:" + type.Name + "." + name, $"Method {type.FullName}.{name} not found (game update?).");
        }
        catch (Exception e) { Log.ReportOnce("reflect:" + type.Name + "." + name, $"Can't access {type.FullName}.{name}", e); }
        return null;
    }

    public static FieldInfo? Field(Type type, string name)
    {
        var field = AccessTools.Field(type, name);
        if (field == null) { Log.ReportOnce("reflect:" + type.Name + "." + name, $"Field {type.FullName}.{name} not found (game update?)."); }
        return field;
    }

    /// <summary>
    /// Applies every [HarmonyPatch] class of this assembly separately: a patch whose target is gone only disables
    /// that feature. (IHarmonyProvider.PatchAll would stop at the first failing class.)
    /// </summary>
    public static void PatchAll(Harmony harmony)
    {
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(Reflect).Assembly))
        {
            if (!type.IsDefined(typeof(HarmonyPatch), inherit: false)) { continue; }
            try { harmony.CreateClassProcessor(type).Patch(); }
            catch (Exception e) { Log.ReportOnce("patch:" + type.Name, $"Failed to apply {type.Name}, that feature is disabled", e); }
        }
    }
}
