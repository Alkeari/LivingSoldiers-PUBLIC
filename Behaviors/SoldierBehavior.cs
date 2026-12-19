using System;
using System.Collections.Generic;
using System.Linq;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// Owns the record book: saves it, keeps it equal to the rosters of every party and garrison of the player's clan,
    /// and counts battles, deaths, wounds and kills for battles nobody fought in person (auto-resolve, AI clan parties).
    /// </summary>
    internal sealed class SoldierBehavior : CampaignBehaviorBase
    {
        public static SoldierBehavior? Current { get; private set; }
        public readonly RecordBook Book = new RecordBook();
        private readonly Random _rng = new Random();

        /// <summary>Set by NamingLogic for the map event whose battle the player fought in person; its kills, deaths and wounds were counted there.</summary>
        public static MapEvent? FoughtInPerson;

        public SoldierBehavior() { Current = this; FoughtInPerson = null; }

        public override void RegisterEvents()
        {
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Travel);
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Reconcile);
            CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnSettlementEntered);
            CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
        }

        public override void SyncData(IDataStore dataStore)
        {
            var lines = dataStore.IsSaving ? Book.Save() : new List<string>();
            dataStore.SyncData("LS_Soldiers", ref lines);
            if (dataStore.IsLoading) Book.Load(lines);
        }

        public static List<MobileParty> ClanParties()
        {
            var clan = Clan.PlayerClan;
            if (clan == null) return new List<MobileParty>();
            var list = clan.WarPartyComponents.Select(w => w.MobileParty).ToList();
            list.AddRange(clan.Settlements.Where(s => s.Town != null).Select(s => s.Town.GarrisonParty));
            if (MobileParty.MainParty != null) list.Add(MobileParty.MainParty);
            return list.Where(p => p != null && p.IsActive).Distinct().ToList();
        }

        // Where each clan party was an hour ago. A party that was away (its leader a prisoner) starts over, so a jump is never counted as travel.
        private Dictionary<string, Vec2> _lastPositions = new Dictionary<string, Vec2>();

        private void Travel()
        {
            try
            {
                var now = new Dictionary<string, Vec2>();
                var moved = new Dictionary<string, float>();
                foreach (var p in ClanParties())
                {
                    var at = now[p.StringId] = p.GetPosition2D;
                    if (_lastPositions.TryGetValue(p.StringId, out var was)) moved[p.StringId] = at.Distance(was);
                }
                _lastPositions = now;
                foreach (var r in Book.Soldiers)
                    if (moved.TryGetValue(r.PartyId, out var d)) r.Distance += d;
            }
            catch (Exception ex) { Log.Error("Recording travel", ex); }
        }

        private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero _)
        {
            try
            {
                if (party == null || settlement == null || settlement.IsHideout || party.ActualClan != Clan.PlayerClan) return;
                foreach (var r in Book.Soldiers)
                    if (r.PartyId == party.StringId) r.Visit(settlement.StringId);
            }
            catch (Exception ex) { Log.Error("Recording a place", ex); }
        }

        /// <summary>Matches the records to every clan roster at once, so upgrades and transfers keep each man's name.</summary>
        public void Reconcile()
        {
            try
            {
                var counts = new Dictionary<string, Dictionary<string, int>>();
                foreach (var p in ClanParties())
                {
                    var c = new Dictionary<string, int>();
                    foreach (var e in p.MemberRoster.GetTroopRoster())
                        if (e.Character != null && !e.Character.IsHero && e.Number > 0)
                            c[e.Character.StringId] = (c.TryGetValue(e.Character.StringId, out var n) ? n : 0) + e.Number;
                    counts[p.StringId] = c;
                }
                Book.KeepMissing = Settings.ModSettings.KeepCaptured;
                Book.Reconcile(counts,
                    id => CharacterObject.Find(id)?.UpgradeTargets?.Where(u => u != null).Select(u => u.StringId) ?? Enumerable.Empty<string>(),
                    Make);
            }
            catch (Exception ex) { Log.Error("Reconciling soldiers", ex); }
        }

        private void OnMapEventEnded(MapEvent mapEvent)
        {
            try
            {
                if (mapEvent == null) return;
                bool inPerson = mapEvent == FoughtInPerson;
                if (inPerson) FoughtInPerson = null;
                if (mapEvent.IsPlayerMapEvent) Log.Info("Battle counted: " + (inPerson ? "fought in person" : "on the map"));
                foreach (var side in new[] { BattleSideEnum.Attacker, BattleSideEnum.Defender })
                {
                    var ours = mapEvent.PartiesOnSide(side).Where(x => x.Party?.MobileParty != null && x.Party.MobileParty.ActualClan == Clan.PlayerClan).ToList();
                    if (ours.Count == 0) continue;
                    var named = new List<SoldierRecord>();
                    foreach (var mp in ours)
                    {
                        string pid = mp.Party.MobileParty.StringId;
                        if (!inPerson)
                        {
                            foreach (var e in mp.DiedInBattle.GetTroopRoster())
                                if (e.Character != null && !e.Character.IsHero) foreach (var dead in Book.RemoveLeastSeasoned(pid, e.Character.StringId, e.Number)) Fallen.Tell(dead);
                            foreach (var e in mp.WoundedInBattle.GetTroopRoster())
                                if (e.Character != null && !e.Character.IsHero)
                                    foreach (var r in Book.For(pid, e.Character.StringId).OrderBy(_ => _rng.Next()).Take(e.Number).ToList()) r.Wounds++;
                        }
                        named.AddRange(Book.Soldiers.Where(r => r.PartyId == pid));
                    }
                    foreach (var r in named) r.Battles++;
                    if (inPerson || named.Count == 0) continue;
                    // Auto-resolve names no killer, so each enemy killed is credited to a random man of this side; ours get their share by numbers.
                    int sideMen = mapEvent.PartiesOnSide(side).Sum(x => x.Party?.MemberRoster.TotalManCount ?? 0) + mapEvent.PartiesOnSide(side).Sum(x => x.DiedInBattle.TotalManCount);
                    int enemyDead = mapEvent.PartiesOnSide(side == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker).Sum(x => x.DiedInBattle.TotalManCount);
                    for (int i = 0; i < enemyDead; i++)
                        if (sideMen > 0 && _rng.Next(sideMen) < named.Count) named[_rng.Next(named.Count)].Kills++;
                }
                Reconcile();
            }
            catch (Exception ex) { Log.Error("Counting a battle", ex); }
        }

        private SoldierRecord Make(string troopId)
        {
            var troop = CharacterObject.Find(troopId);
            string name = troop?.Name?.ToString() ?? troopId;
            string place = "";
            var culture = troop?.Culture;
            bool female = troop?.IsFemale == true || _rng.Next(100) < Settings.ModSettings.FemaleShareFor(culture?.StringId);
            if (culture != null)
            {
                var names = female ? culture.FemaleNameList : culture.MaleNameList;
                if (names != null && names.Count > 0)
                {
                    // Two men sharing a name could not be told apart on the party screen or in the kill feed, so a name in use is drawn again.
                    var used = new HashSet<string>(Book.Soldiers.Select(r => r.Name));
                    for (int i = 0; i < 20; i++) { name = names[_rng.Next(names.Count)].ToString(); if (!used.Contains(name)) break; }
                }
                var homes = Settlement.All.Where(s => (s.IsTown || s.IsVillage) && s.Culture == culture).ToList();
                if (homes.Count > 0) place = homes[_rng.Next(homes.Count)].StringId;
            }
            return new SoldierRecord { Name = name, Backstory = Backstory.Make(place, _rng), Female = female };
        }
    }
}
