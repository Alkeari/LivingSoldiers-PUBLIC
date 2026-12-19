using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using Path = System.IO.Path;

namespace LivingSoldiers.Services
{
    /// <summary>Writes to the game's debug log and to Configs\ModLogs\Living Soldiers\YYYYMMDD - HHMMSS - Living Soldiers.log, one file per launch, keeping the latest 5; a failure here never reaches the game.</summary>
    internal static class Log
    {
        private const string ModName = "Living Soldiers";
        private const int KeepLogs = 5;
        private static readonly Regex LogName = new Regex(@"^\d{8} - \d{6} - " + Regex.Escape(ModName) + @"\.log$", RegexOptions.CultureInvariant);
        private static readonly object Gate = new object();
        private static string? _file;
        private static bool _failed;

        public static void Info(string message) => Write("INFO " + message);

        public static void Error(string where, Exception ex) => Write("ERROR " + where + ": " + ex);

        private static void Write(string line)
        {
            try { Debug.Print("[Living Soldiers] " + line); } catch (Exception) { }
            try
            {
                lock (Gate)
                {
                    if (_failed) return;
                    if (_file == null)
                    {
                        var dir = Path.Combine(ConfigsFolder(), "ModLogs", ModName);
                        Directory.CreateDirectory(dir);
                        // Runs before this launch's file exists, so it keeps 4 old logs and 5 remain.
                        foreach (var old in Directory.GetFiles(dir, "*.log").Select(Path.GetFileName).Where(n => n != null && LogName.IsMatch(n))
                                     .OrderByDescending(n => n, StringComparer.Ordinal).Skip(KeepLogs - 1).ToList())
                            File.Delete(Path.Combine(dir, old!));
                        _file = Path.Combine(dir, DateTime.Now.ToString("yyyyMMdd - HHmmss", CultureInfo.InvariantCulture) + " - " + ModName + ".log");
                    }
                    File.AppendAllText(_file, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " " + line + Environment.NewLine);
                }
            }
            catch (Exception) { _failed = true; }
        }

        /// <summary>The game's own Configs folder: Documents\Mount and Blade II Bannerlord\Configs on a store install, the instance's UserData\Documents\Configs in a BEM instance.</summary>
        internal static string ConfigsFolder()
        {
            try
            {
                var file = Common.PlatformFileHelper.GetFileFullPath(new PlatformFilePath(EngineFilePaths.ConfigsPath, "x"));
                var dir = string.IsNullOrWhiteSpace(file) ? null : Path.GetDirectoryName(file);
                if (!string.IsNullOrWhiteSpace(dir)) return dir!;
            }
            catch (Exception) { }
            // The game could not say: a BEM instance keeps UserData beside its Game folder.
            var root = Path.GetFullPath(BasePath.Name).TrimEnd('\\', '/');
            var parent = Path.GetDirectoryName(root);
            if (parent != null && string.Equals(Path.GetFileName(root), "Game", StringComparison.OrdinalIgnoreCase) && Directory.Exists(Path.Combine(parent, "UserData"))) root = parent;
            return Path.Combine(root, "UserData", "Documents", "Configs");
        }
    }
}
