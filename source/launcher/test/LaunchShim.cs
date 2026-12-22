// Test double for ComSpec used by contract-test.ps1. Records how the launcher
// invokes the command shell (arguments, working directory and LARP_* environment)
// so the launch contract can be checked without starting a real engine or game.
using System;
using System.IO;
using System.Linq;
using System.Text;

internal static class LaunchShim
{
    static int Main(string[] args)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("CMDLINE=" + Environment.CommandLine);
        sb.AppendLine("CWD=" + Environment.CurrentDirectory);
        foreach (string key in Environment.GetEnvironmentVariables().Keys.Cast<string>()
            .Where(k => k.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase))
            .OrderBy(k => k, StringComparer.OrdinalIgnoreCase))
        {
            sb.AppendLine("ENV " + key + "=" + Environment.GetEnvironmentVariable(key));
        }
        File.WriteAllText(Path.Combine(Environment.CurrentDirectory, "launch-capture.txt"), sb.ToString(), new UTF8Encoding(false));
        return 0;
    }
}
