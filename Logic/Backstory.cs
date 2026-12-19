using System;

namespace LivingSoldiers.Logic
{
    /// <summary>
    /// A backstory is saved as "trade|reason|place": two indexes and a place name, so it is shown in the player's language.
    /// The English texts here are the defaults; StoryText renders them through the game's localization by id.
    /// </summary>
    public static class Backstory
    {
        public static readonly string[] Trades =
        {
            "farmhand", "shepherd", "smith's apprentice", "fisherman", "miller", "carter", "hunter", "potter",
            "stable hand", "woodcutter", "tanner", "mason", "brewer", "caravan guard", "beggar", "carpenter"
        };

        public static readonly string[] Reasons =
        {
            "joined for the pay", "ran from a debt", "followed a sibling to war", "lost the family land to raiders",
            "wanted to see the world", "was hungry", "owed a lord a service", "left after a quarrel at home",
            "wants to buy a farm one day", "has nothing to go back to"
        };

        public static string Make(string place, Random rng) =>
            rng.Next(Trades.Length) + "|" + rng.Next(Reasons.Length) + "|" + (place ?? "").Replace("|", " ");

        /// <summary>False for a value this mod did not write.</summary>
        public static bool TryParse(string stored, out int trade, out int reason, out string place)
        {
            trade = reason = -1;
            place = "";
            var p = (stored ?? "").Split('|');
            if (p.Length != 3 || !int.TryParse(p[0], out trade) || !int.TryParse(p[1], out reason)) return false;
            place = p[2];
            return trade >= 0 && trade < Trades.Length && reason >= 0 && reason < Reasons.Length;
        }
    }
}
