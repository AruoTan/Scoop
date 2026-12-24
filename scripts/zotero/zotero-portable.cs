using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

internal static class ZoteroPortable
{
    // Escape arguments using Windows command-line quoting rules, without a shell.
    private static string Quote(string value)
    {
        string escaped = Regex.Replace(value, "(\\\\*)\"", "$1$1\\\"");
        return "\"" + Regex.Replace(escaped, @"(\\+)$", "$1$1") + "\"";
    }

    private static void Main(string[] args)
    {
        string directory = AppDomain.CurrentDomain.BaseDirectory;
        string persistDirectory = Path.GetFullPath(Path.Combine(directory, "..", "..", "..", "persist", "zotero"));
        string profileDirectory = Path.Combine(persistDirectory, "profile");
        string dataDirectory = Path.Combine(persistDirectory, "data");
        string appDataDirectory = Path.Combine(persistDirectory, "appdata");
        string localAppDataDirectory = Path.Combine(persistDirectory, "localappdata");

        Directory.CreateDirectory(profileDirectory);
        Directory.CreateDirectory(dataDirectory);
        Directory.CreateDirectory(appDataDirectory);
        Directory.CreateDirectory(localAppDataDirectory);

        var start = new ProcessStartInfo(Path.Combine(directory, "zotero.exe"));
        start.UseShellExecute = false;
        start.WorkingDirectory = directory;
        start.EnvironmentVariables["APPDATA"] = appDataDirectory;
        start.EnvironmentVariables["LOCALAPPDATA"] = localAppDataDirectory;
        start.Arguments = "-profile " + Quote(profileDirectory)
            + " -datadir " + Quote(dataDirectory);
        foreach (string argument in args)
        {
            start.Arguments += " " + Quote(argument);
        }
        using (Process process = Process.Start(start)) { }
    }
}
