using System;

namespace LivingSoldiers.Logic
{
    /// <summary>Picks the female share for a culture: its own setting when set (0 to 100), otherwise the global share.</summary>
    internal static class FemaleShare
    {
        /// <summary>Main cultures with their own setting; the setting name is "FemaleShare" plus the capitalized id.</summary>
        public static readonly string[] Cultures = { "empire", "sturgia", "aserai", "vlandia", "battania", "khuzait", "nord" };

        public const int UseGlobal = -1;

        public static string SettingName(string cultureId) => "FemaleShare" + char.ToUpperInvariant(cultureId[0]) + cultureId.Substring(1);

        public static int For(string? cultureId, Func<string, int> read, int global)
        {
            if (cultureId == null || Array.IndexOf(Cultures, cultureId) < 0) return global;
            int v = read(SettingName(cultureId));
            return v < 0 ? global : Math.Min(v, 100);
        }
    }
}
