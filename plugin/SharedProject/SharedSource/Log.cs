using Barotrauma.Plugins;

namespace MedkitsAssorted;

internal static class Log
{
    private static readonly IDebugConsole Console = PluginServiceProvider.GetService<IDebugConsole>();
    private static readonly HashSet<string> Reported = new();

    public static void Info(string message) => Console.NewMessage("[Medkits Assorted] " + message, null);

    /// <summary>Prints a message once per key, so an error in a per-frame patch doesn't flood the console.</summary>
    public static void ReportOnce(string key, string message)
    {
        if (Reported.Add(key)) { Info(message); }
    }

    public static void ReportOnce(string key, string context, Exception e) => ReportOnce(key, context + ": " + e);

    public static void Reset() => Reported.Clear();
}
