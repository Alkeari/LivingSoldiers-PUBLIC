using System;
using System.Collections.Generic;
using System.Linq;

namespace LivingSoldiers.Logic
{
    /// <summary>Every named soldier, kept equal in number to the men of each troop in each of the player's clan parties.</summary>
    public sealed class RecordBook
    {
        public readonly List<SoldierRecord> Soldiers = new List<SoldierRecord>();
        /// <summary>Men lost without a known cause (taken prisoner, most often), newest last; one comes back when his troop rejoins a clan party.</summary>
        public readonly List<SoldierRecord> Missing = new List<SoldierRecord>();
        public const string MissingParty = "~missing";
        public const int MissingCap = 300;
        /// <summary>Off: men lost without a known cause are forgotten, and every man who joins is new.</summary>
        public bool KeepMissing = true;
        private int _nextId = 1;
        // The last rosters matched and the record count they left; equal again means nothing moved, so the hourly check costs nothing.
        private Dictionary<string, Dictionary<string, int>>? _lastCounts;
        private int _lastTotal = -1;

        public IEnumerable<SoldierRecord> For(string partyId, string troopId) =>
            Soldiers.Where(r => r.PartyId == partyId && r.TroopId == troopId);

        /// <summary>
        /// Makes the records match every party's roster at once, keeping each man's name and record wherever the game moved him:
        /// 1. an upgrade (troop A shrank, its upgrade B grew, same party) moves A's most seasoned records to B;
        /// 2. a transfer (troop shrank in one party, grew in another) moves records between parties;
        /// 3. only then are men lost without a known cause dropped, least seasoned first, and new men named.
        /// counts: party id to (troop id to men). upgrades: troop id to the troop ids it upgrades into.
        /// </summary>
        public void Reconcile(IDictionary<string, Dictionary<string, int>> counts, Func<string, IEnumerable<string>> upgrades, Func<string, SoldierRecord> make)
        {
            if (Soldiers.Count == _lastTotal && SameCounts(counts, _lastCounts)) return;
            Soldiers.RemoveAll(r => !counts.ContainsKey(r.PartyId));
            int Have(string p, string t) => Soldiers.Count(r => r.PartyId == p && r.TroopId == t);
            int Want(string p, string t) => counts.TryGetValue(p, out var c) && c.TryGetValue(t, out var n) ? n : 0;
            IEnumerable<string> TroopsWithSurplus(string p) => Soldiers.Where(r => r.PartyId == p).Select(r => r.TroopId).Distinct().Where(t => Have(p, t) > Want(p, t)).ToList();

            // 1. Upgrades, up to three steps, so a man who climbed several tiers between checks keeps his record.
            // The tiers in between may never be in the roster, so every descendant counts, nearest first.
            IEnumerable<string> Descendants(string troop)
            {
                var seen = new HashSet<string> { troop };
                var level = new List<string> { troop };
                for (int depth = 0; depth < 3; depth++)
                {
                    level = level.SelectMany(t => upgrades(t) ?? Enumerable.Empty<string>()).Where(seen.Add).ToList();
                    foreach (var t in level) yield return t;
                }
            }
            foreach (var p in counts.Keys)
                    foreach (var from in TroopsWithSurplus(p))
                        foreach (var to in Descendants(from).ToList())
                        {
                            int n = Math.Min(Have(p, from) - Want(p, from), Want(p, to) - Have(p, to));
                            foreach (var r in Soldiers.Where(x => x.PartyId == p && x.TroopId == from).OrderByDescending(Seasoning).Take(Math.Max(0, n)).ToList())
                                r.TroopId = to;
                        }

            // 2. Transfers between parties.
            foreach (var from in counts.Keys)
                foreach (var t in TroopsWithSurplus(from))
                    foreach (var to in counts.Keys.Where(x => x != from))
                    {
                        int n = Math.Min(Have(from, t) - Want(from, t), Want(to, t) - Have(to, t));
                        foreach (var r in Soldiers.Where(x => x.PartyId == from && x.TroopId == t).OrderByDescending(Seasoning).Take(Math.Max(0, n)).ToList())
                            r.PartyId = to;
                    }

            // 3. Unknown losses, then new men.
            foreach (var p in counts.Keys)
                foreach (var t in TroopsWithSurplus(p))
                    foreach (var r in Soldiers.Where(x => x.PartyId == p && x.TroopId == t).OrderBy(Seasoning).ThenByDescending(x => x.Id).Take(Have(p, t) - Want(p, t)).ToList())
                    {
                        Soldiers.Remove(r);
                        if (KeepMissing) Missing.Add(r);
                    }
            if (Missing.Count > MissingCap) Missing.RemoveRange(0, Missing.Count - MissingCap);
            foreach (var kv in counts)
                foreach (var t in kv.Value)
                    for (int i = Have(kv.Key, t.Key); i < t.Value; i++)
                    {
                        // A missing man of this troop comes back as himself, most seasoned first.
                        var back = KeepMissing ? Missing.Where(x => x.TroopId == t.Key).OrderByDescending(Seasoning).FirstOrDefault() : null;
                        if (back != null)
                        {
                            Missing.Remove(back);
                            back.PartyId = kv.Key;
                            Soldiers.Add(back);
                            continue;
                        }
                        var r = make(t.Key);
                        r.Id = _nextId++;
                        r.PartyId = kv.Key;
                        r.TroopId = t.Key;
                        Soldiers.Add(r);
                    }
            _lastCounts = counts.ToDictionary(kv => kv.Key, kv => new Dictionary<string, int>(kv.Value));
            _lastTotal = Soldiers.Count;
        }

        private static bool SameCounts(IDictionary<string, Dictionary<string, int>> a, Dictionary<string, Dictionary<string, int>>? b) =>
            b != null && a.Count == b.Count && a.All(kv => b.TryGetValue(kv.Key, out var o) && o.Count == kv.Value.Count
                && kv.Value.All(t => o.TryGetValue(t.Key, out var n) && n == t.Value));

        /// <summary>Removes count records of one troop in one party, least seasoned first; used for deaths the game reports by number only.</summary>
        public List<SoldierRecord> RemoveLeastSeasoned(string partyId, string troopId, int count)
        {
            var gone = For(partyId, troopId).OrderBy(Seasoning).ThenByDescending(x => x.Id).Take(Math.Max(0, count)).ToList();
            foreach (var r in gone) Soldiers.Remove(r);
            return gone;
        }

        public static int Seasoning(SoldierRecord r) => r.Battles * 3 + r.Kills;

        public List<string> Save()
        {
            foreach (var r in Missing) r.PartyId = MissingParty;
            return Soldiers.Concat(Missing).Select(r => r.Save()).ToList();
        }

        public void Load(IEnumerable<string>? lines)
        {
            Soldiers.Clear();
            Missing.Clear();
            _lastCounts = null;
            foreach (var l in lines ?? Enumerable.Empty<string>())
                if (SoldierRecord.Load(l) is { } r) (r.PartyId == MissingParty ? Missing : Soldiers).Add(r);
            _nextId = Soldiers.Concat(Missing).Select(r => r.Id).DefaultIfEmpty(0).Max() + 1;
        }
    }
}
