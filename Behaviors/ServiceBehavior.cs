using System;
using System.Collections.Generic;
using System.Linq;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Localization;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// Counts, for every hero who fights beside the player, the battles shared and the enemies brought down in them, so a companion,
    /// lord or lady asked about the travels together can tell it. A count that began after the hero was already with the player says so.
    /// </summary>
    internal sealed class ServiceBehavior : CampaignBehaviorBase
    {
        private Dictionary<string, int> _battles = new Dictionary<string, int>();
        private Dictionary<string, int> _kills = new Dictionary<string, int>();
        // A save older than this feature: what any hero did beside the player before is not known, except a promoted soldier's, whose record came with him.
        private bool _oldSave;
        private List<string> _whole = new List<string>();
        private bool _started;

        public static ServiceBehavior? Current;

        public ServiceBehavior() { Current = this; }

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Launched);
            CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnBattleEnd);
            // A campaign begun with this feature has counted everything from the start.
            CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, _ => _started = true);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("LS_SharedBattles", ref _battles);
            dataStore.SyncData("LS_SharedKills", ref _kills);
            dataStore.SyncData("LS_SharedOldSave", ref _oldSave);
            dataStore.SyncData("LS_SharedWhole", ref _whole);
            dataStore.SyncData("LS_SharedStarted", ref _started);
            _battles ??= new Dictionary<string, int>();
            _kills ??= new Dictionary<string, int>();
            _whole ??= new List<string>();
        }

        private void Launched(CampaignGameStarter s)
        {
            try
            {
                // Loaded without the feature's data: a save older than it.
                if (!_started) { _started = true; _oldSave = true; }
            }
            catch (Exception ex) { Log.Error("Shared service start", ex); }
            AddDialogs(s);
        }

        /// <summary>A promoted soldier brings his record with him.</summary>
        public void Seed(Hero hero, int battles, int kills)
        {
            _battles[hero.StringId] = battles;
            _kills[hero.StringId] = kills;
            if (!_whole.Contains(hero.StringId)) _whole.Add(hero.StringId);
        }

        /// <summary>An enemy brought down by a hero in the player's battle.</summary>
        public static void Kill(Hero hero)
        {
            if (Current == null || hero == Hero.MainHero || !Settings.ModSettings.SharedService) return;
            Current._kills[hero.StringId] = Current.Get(Current._kills, hero) + 1;
        }

        private int Get(Dictionary<string, int> d, Hero h) => d.TryGetValue(h.StringId, out var n) ? n : 0;

        private void OnBattleEnd(MapEvent mapEvent)
        {
            try
            {
                if (!Settings.ModSettings.SharedService || mapEvent == null || !mapEvent.IsPlayerMapEvent) return;
                // Every hero on the player's side who fought, lords of an army included.
                foreach (var h in mapEvent.PartiesOnSide(mapEvent.PlayerSide).SelectMany(p => BattleHeroes.Of(p, mapEvent))
                    .Where(h => h != Hero.MainHero).Distinct().ToList())
                    _battles[h.StringId] = Get(_battles, h) + 1;
            }
            catch (Exception ex) { Log.Error("Counting shared battles", ex); }
        }

        private void AddDialogs(CampaignGameStarter s)
        {
            s.AddPlayerLine("LS_shared_ask", "hero_main_options", "LS_shared_reply", "{=LS_Shared_Ask}Tell me about our travels together.", CanAsk, null, 101);
            s.AddDialogLine("LS_shared_reply", "LS_shared_reply", "lord_pretalk", "{LS_SHARED}", Reply, null);
        }

        private bool CanAsk()
        {
            var h = Hero.OneToOneConversationHero;
            // A companion always has a tale with the player; a lord or lady once a battle was shared.
            return Settings.ModSettings.SharedService && h != null && h != Hero.MainHero && h.IsAlive
                && (h.CompanionOf == Clan.PlayerClan || Get(_battles, h) > 0);
        }

        private bool Reply()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                if (h == null) return false;
                int battles = Get(_battles, h), kills = Get(_kills, h);
                int seed = h.StringId.GetHashCode() + (int)CampaignTime.Now.ToDays * 7919;
                var said = new List<string>();
                if (_oldSave && !_whole.Contains(h.StringId)) said.Add(Say(h, "SharedSince", 0, Talk.SharedSince, seed, battles, kills));
                said.Add(Say(h, "Shared", Talk.SharedIndex(battles), Talk.Shared, seed, battles, kills));
                if (battles > 0) said.Add(Say(h, "SharedKills", Talk.SharedKillsIndex(kills), Talk.SharedKills, seed, battles, kills));
                MBTextManager.SetTextVariable("LS_SHARED", string.Join(" ", said));
                return true;
            }
            catch (Exception ex) { Log.Error("Shared travels reply", ex); return false; }
        }

        private static string Say(Hero h, string topic, int index, string[] english, int seed, int battles, int kills)
        {
            var (id, text) = TalkVariations.Pick(topic, index, english[index], seed);
            var t = new TextObject("{=" + id + "}" + text);
            if (Hero.MainHero?.CharacterObject is { } me) Helpers.StringHelpers.SetCharacterProperties("PLAYER", me, t);
            t.SetTextVariable("FEMALE", h.IsFemale ? 1 : 0);
            t.SetTextVariable("BATTLES", battles);
            t.SetTextVariable("KILLS", kills);
            return t.ToString();
        }
    }
}
