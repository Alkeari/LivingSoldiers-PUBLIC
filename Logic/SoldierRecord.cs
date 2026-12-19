using System;
using System.Collections.Generic;
using System.Globalization;

namespace LivingSoldiers.Logic
{
    /// <summary>One named soldier: who he is and what he has done. Keyed by party and troop.</summary>
    public sealed class SoldierRecord
    {
        public int Id;
        public string PartyId = "";
        public string TroopId = "";
        public string Name = "";
        public string Backstory = "";
        public int Kills;
        public int Battles;
        public int Wounds;
        /// <summary>True once the player said no to promoting him; he is never asked again.</summary>
        public bool Declined;
        /// <summary>A woman: her name, body and voice are a woman's whatever her troop's.</summary>
        public bool Female;
        /// <summary>He has introduced himself to the player.</summary>
        public bool Met;
        /// <summary>How far he has traveled in the clan's parties, in the map's own units.</summary>
        public float Distance;
        /// <summary>Ids of the settlements he has been to with the clan's parties, latest last.</summary>
        public readonly List<string> Places = new List<string>();
        public const int PlacesCap = 30;
        /// <summary>False for a man of a save older than the travel record: what he saw before is not known.</summary>
        public bool TravelKnown = true;
        /// <summary>He was in the player's party at the player's latest deed.</summary>
        public bool SawDeed;

        public void Visit(string place)
        {
            if (Places.Count > 0 && Places[Places.Count - 1] == place) return;
            Places.Remove(place);
            Places.Add(place);
            if (Places.Count > PlacesCap) Places.RemoveAt(0);
        }

        // Set from the settings at load; the defaults stand when nothing sets them (the tests).
        public static Func<int> KillsNeeded = () => 10;
        public static Func<int> BattlesNeeded = () => 5;
        public static int KillsToPromote => KillsNeeded();
        public static int BattlesToPromote => BattlesNeeded();
        public bool HasEarnedPromotion => !Declined && Kills >= KillsToPromote && Battles >= BattlesToPromote;

        /// <summary>His relation with the player when made a companion: 2 per battle shared and 1 per 2 kills, at most 50.</summary>
        public int StartingRelation => Math.Min(50, Battles * 2 + Kills / 2);

        private const char Sep = '\u001f';

        public string Save() => string.Join(Sep.ToString(), Id.ToString(CultureInfo.InvariantCulture), PartyId, TroopId, Name, Backstory,
            Kills.ToString(CultureInfo.InvariantCulture), Battles.ToString(CultureInfo.InvariantCulture), Wounds.ToString(CultureInfo.InvariantCulture), Declined ? "1" : "0", Female ? "1" : "0", Met ? "1" : "0",
            Distance.ToString("0.#", CultureInfo.InvariantCulture), string.Join(",", Places), TravelKnown ? "1" : "0", SawDeed ? "1" : "0");

        /// <summary>Null when the line is not one this mod wrote.</summary>
        public static SoldierRecord? Load(string line)
        {
            var p = (line ?? "").Split(Sep);
            if (p.Length < 8 || !int.TryParse(p[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)) return null;
            int.TryParse(p[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out var k);
            int.TryParse(p[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b);
            int.TryParse(p[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out var w);
            var r = new SoldierRecord { Id = id, PartyId = p[1], TroopId = p[2], Name = p[3], Backstory = p[4], Kills = k, Battles = b, Wounds = w, Declined = p.Length > 8 && p[8] == "1", Female = p.Length > 9 && p[9] == "1", Met = p.Length > 10 && p[10] == "1", TravelKnown = p.Length > 13 && p[13] == "1", SawDeed = p.Length > 14 && p[14] == "1" };
            if (p.Length > 11) float.TryParse(p[11], NumberStyles.Float, CultureInfo.InvariantCulture, out r.Distance);
            if (p.Length > 12) r.Places.AddRange(p[12].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            return r;
        }
    }
}
