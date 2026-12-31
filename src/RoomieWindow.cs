using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

internal static class RoomieWindow {
    // Anchor the entire caption. A document or browser tab mentioning the brand is not enough.
    static readonly Regex Caption = new Regex(
        @"\A\s*(?:Roomie\s*Home(?:\s*[-–—|:]\s*DOHAGI\s+TECH)?|DOHAGI\s+TECH\s*[-–—|:]\s*Roomie\s*Home)\s*\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static bool Matches(string title, string exe) {
        if (String.IsNullOrEmpty(title) || !Caption.IsMatch(title) || String.IsNullOrEmpty(exe))
            return false;
        string[] roots = {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs"),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
        };
        foreach (string root in roots) {
            if (String.IsNullOrEmpty(root) || !Path.IsPathRooted(root)) continue;
            foreach (string folder in new [] { "dohagi-tech", "DOHAGI TECH", "RoomieHome" }) {
                string expected = Path.Combine(root, folder, "DOHAGI TECH.exe");
                if (String.Equals(exe, expected, StringComparison.OrdinalIgnoreCase)) return true;
            }
        }
        return false;
    }

    internal static bool Valid(Process p) {
        try {
            p.Refresh();
            return p.MainWindowHandle != IntPtr.Zero && Matches(p.MainWindowTitle, p.MainModule.FileName);
        } catch (InvalidOperationException) { return false; }
          catch (System.ComponentModel.Win32Exception) { return false; }
    }
}

