using System;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace LivingSoldiers.Behaviors
{
    /// <summary>Remembers the player's latest deed people talk about (a won battle, a tournament, a taken settlement) for 30 days, so lines can speak of it.</summary>
    internal sealed class DeedBehavior : CampaignBehaviorBase
    {
        public const int RememberDays = 30;
        private static int _kind;
        private static string _name = "";
        private static float _day = -1000f;

        public override void RegisterEvents()
        {
            CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnBattle);
            CampaignEvents.TournamentFinished.AddNonSerializedListener(this, OnTournament);
            CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OnOwner);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("LS_DeedKind", ref _kind);
            dataStore.SyncData("LS_DeedName", ref _name);
            dataStore.SyncData("LS_DeedDay", ref _day);
            _name ??= "";
        }

        public static Lines.Deed Latest => CampaignTime.Now.ToDays - _day <= RememberDays ? (Lines.Deed)_kind : Lines.Deed.None;

        private static void Set(Lines.Deed kind, string name)
        {
            _kind = (int)kind;
            _name = name ?? "";
            _day = (float)CampaignTime.Now.ToDays;
            // Only a man who was there may speak of it as his own.
            if (SoldierBehavior.Current is { } b)
                foreach (var r in b.Book.Soldiers) r.SawDeed = r.PartyId == MobileParty.MainParty?.StringId;
        }

        private static void OnBattle(MapEvent e)
        {
            try
            {
                if (e == null || e.WinningSide != e.PlayerSide) return;
                var enemy = e.GetLeaderParty(e.PlayerSide == BattleSideEnum.Attacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker);
                if (enemy != null) Set(Lines.Deed.Victory, enemy.Name?.ToString() ?? "");
            }
            catch (Exception ex) { Log.Error("Remembering a victory", ex); }
        }

        private static void OnTournament(CharacterObject winner, MBReadOnlyList<CharacterObject> _, Town town, ItemObject __)
        {
            if (winner != null && winner == CharacterObject.PlayerCharacter && town != null) Set(Lines.Deed.Tournament, town.Name.ToString());
        }

        private static void OnOwner(Settlement s, bool _, Hero newOwner, Hero __, Hero capturer, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
        {
            if (s != null && capturer == Hero.MainHero && detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege) Set(Lines.Deed.Conquest, s.Name.ToString());
        }

        /// <summary>Builds the English part with its id and fills the circumstance tokens.</summary>
        public static string Render(string id, bool female)
        {
            var t = new TextObject("{=" + id + "}" + Lines.English(id));
            if (Hero.MainHero?.CharacterObject is { } me) Helpers.StringHelpers.SetCharacterProperties("PLAYER", me, t);
            t.SetTextVariable("CLAN", Clan.PlayerClan?.Name ?? new TextObject(""));
            t.SetTextVariable("FEMALE", female ? 1 : 0);
            t.SetTextVariable("ENEMY", _name);
            t.SetTextVariable("PLACE", _name);
            t.SetTextVariable("DAYS", Math.Max(1, (int)(CampaignTime.Now.ToDays - _day)));
            return t.ToString();
        }
    }
}
