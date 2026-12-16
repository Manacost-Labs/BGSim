using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Hearthpulse.Tests;

/// <summary>
/// BGSim's stand-in for Hearthpulse's TestDataFolder, which points the app's data folder at a scratch folder and reads
/// hearthpulse.log back. BGSim has no app log: its Diag shim writes to <see cref="Trace"/>, so this one listens to
/// Trace from the moment the test assembly loads and <see cref="ReadLog"/> returns everything written so far.
/// </summary>
internal static class TestDataFolder
{
    private static readonly StringBuilder Log = new();
    private static readonly Lock Gate = new();

    [ModuleInitializer]
    internal static void Initialize() => Trace.Listeners.Add(new LogListener());

    /// <summary>The simulator's log lines so far, from every test of the run.</summary>
    public static string ReadLog()
    {
        lock (Gate) return Log.ToString();
    }

    private sealed class LogListener : TraceListener
    {
        public override void Write(string? message)
        {
            lock (Gate) Log.Append(message);
        }

        public override void WriteLine(string? message)
        {
            lock (Gate) Log.AppendLine(message);
        }
    }
}
