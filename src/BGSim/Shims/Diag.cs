using System.Diagnostics;

namespace Hearthpulse.Core;

/// <summary>
/// BGSim's stand-in for Hearthpulse's <c>Diag</c> (AppPaths.cs), which appends to the app's log file under its data
/// folder. A library has no such folder, so the simulator's rare notes go to <see cref="Trace"/>; a host that wants
/// them adds a trace listener.
/// </summary>
internal static class Diag
{
    public static void Info(string message) => Trace.TraceInformation(message);

    public static void Debug(string message) => Trace.WriteLine(message, "DEBUG");

    public static void Error(string message, Exception? ex = null) =>
        Trace.TraceError(ex is null ? message : $"{message}: {ex}");
}
