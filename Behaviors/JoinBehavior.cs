using System;
using System.Linq;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// A wanderer may ask to join you for free while you have a companion slot and room in your party; the chance rises with your clan's renown.
    /// One you have not met introduces himself first and asks at the end of his story; one you have met asks when you greet him.
    /// The most skilled wanderers never ask and still cost their price. Skill decides, not the price: a price is mostly gear, and mods that raise gear values left almost nobody asking.
    /// </summary>
    internal sealed class JoinBehavior : CampaignBehaviorBase
    {

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, AddDialogs);
            CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnEntered);
        }

        /// <summary>Wanderers who sought the player out: each asks once on arrival, and after that always asks when spoken to.</summary>
        private static readonly System.Collections.Generic.HashSet<string> Sought = new System.Collections.Generic.HashSet<string>();

        private static TaleWorlds.CampaignSystem.Settlements.Settlement? _entered;

        private static void OnEntered(MobileParty party, TaleWorlds.CampaignSystem.Settlements.Settlement settlement, Hero hero)
        {
            if (party == MobileParty.MainParty && settlement?.IsTown == true) _entered = settlement;
        }

        /// <summary>Entering a town can also open a talk of the game's own (a story quest), and a second map talk replaces it without ending it. So the wanderer waits until none is open.</summary>
        internal static void SeekWhenFree()
        {
            var town = _entered;
            if (town == null) return;
            if (Campaign.Current == null || MobileParty.MainParty?.CurrentSettlement != town) { _entered = null; return; }
            var talk = Campaign.Current.ConversationManager;
            if (talk == null || talk.IsConversationInProgress || talk.IsConversationFlowActive || !(Game.Current?.GameStateManager?.ActiveState is TaleWorlds.CampaignSystem.GameState.MapState)) return;
            // A popup already open may open a talk when answered, and one shown now would queue behind it.
            if (TaleWorlds.Library.InformationManager.IsAnyInquiryActive()) return;
            _entered = null;
            Seek(town);
        }

        private static void Seek(TaleWorlds.CampaignSystem.Settlements.Settlement settlement)
        {
            try
            {
                if (!Settings.ModSettings.JoinRequests || !Settings.ModSettings.SeekOut) return;
                if (Clan.PlayerClan.Renown < Settings.ModSettings.SeekRenown) return;
                var h = settlement.HeroesWithoutParty.FirstOrDefault(w => !Sought.Contains(w.StringId) && Eligible(w));
                if (h == null) return;
                Sought.Add(h.StringId);
                var body = new TaleWorlds.Localization.TextObject("{=LS_Seek_Body}{NAME} has heard you are in {TOWN} and asks to speak with you.");
                body.SetTextVariable("NAME", h.Name);
                body.SetTextVariable("TOWN", settlement.Name);
                TaleWorlds.Library.InformationManager.ShowInquiry(new TaleWorlds.Library.InquiryData(
                    new TaleWorlds.Localization.TextObject("{=LS_Seek_Title}A Wanderer Seeks You").ToString(), body.ToString(), true, true,
                    new TaleWorlds.Localization.TextObject("{=LS_Seek_Yes}Speak with them").ToString(), new TaleWorlds.Localization.TextObject("{=LS_Seek_No}Turn them away").ToString(),
                    () => TaleWorlds.CampaignSystem.Conversation.CampaignMapConversation.OpenConversation(
                        new TaleWorlds.CampaignSystem.Conversation.ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty),
                        new TaleWorlds.CampaignSystem.Conversation.ConversationCharacterData(h.CharacterObject)),
                    null), true);
            }
            catch (Exception ex) { Log.Error("Wanderer seeking the player", ex); }
        }

        // Built once per campaign start or load, so nothing carries into a reload or another campaign. A load then fills Sought from the save.
        public JoinBehavior() { RefusedToday.Clear(); Sought.Clear(); _entered = null; }

        public override void SyncData(IDataStore dataStore)
        {
            var list = Sought.ToList();
            dataStore.SyncData("LS_Sought", ref list);
            if (dataStore.IsLoading) { Sought.Clear(); foreach (var id in list ?? new System.Collections.Generic.List<string>()) Sought.Add(id); }
        }

        private static void AddDialogs(CampaignGameStarter s)
        {
            s.AddDialogLine("LS_join_ask", "start", "LS_join_reply", "{=!}{LS_JOIN_ASK}", () => Hero.OneToOneConversationHero?.HasMet == true && Asks(), null, 125);
            // Vanilla's introduction ends at wanderer_job_status; asking there lets a wanderer just met tell his story before he asks.
            s.AddDialogLine("LS_join_ask_intro", "wanderer_job_status", "LS_join_reply", "{=!}{LS_JOIN_ASK}", Asks, null, 200);
            // "Let's skip the pleasantries" goes straight to vanilla's options, so he asks there too.
            s.AddDialogLine("LS_join_ask_skip", "wanderer_skip_intro", "LS_join_reply", "{=!}{LS_JOIN_ASK}", Asks, null, 200);
            // A wanderer whose story the player already heard from another tells vanilla's short one, which also ends at the options.
            s.AddDialogLine("LS_join_generic", "wanderer_introduction_a", "wanderer_job_status", "{=!}{WANDERER_GENERIC_BACKSTORY}", () => StoryHeardBefore() && Asks(), null, 200);
            s.AddPlayerLine("LS_join_yes", "LS_join_reply", "close_window", "{=LS_Join_Yes}Welcome aboard.", null, Accept);
            s.AddPlayerLine("LS_join_no", "LS_join_reply", "hero_main_options", "{=LS_Join_No}Not now.", null, Refuse);
        }

        private static readonly System.Reflection.FieldInfo? MetTemplates =
            HarmonyLib.AccessTools.Field(typeof(TaleWorlds.CampaignSystem.CampaignBehaviors.LordConversationsCampaignBehavior), "_previouslyMetWandererTemplates");

        /// <summary>Vanilla's own test for the short story; false, so vanilla's talk is untouched, if the game no longer keeps that list.</summary>
        private static bool StoryHeardBefore()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                var b = Campaign.Current?.GetCampaignBehavior<TaleWorlds.CampaignSystem.CampaignBehaviors.LordConversationsCampaignBehavior>();
                return h?.Template != null && b != null && MetTemplates?.GetValue(b) is System.Collections.Generic.Dictionary<CharacterObject, CharacterObject> met
                    && met.TryGetValue(h.Template, out var first) && first != null && first != h.CharacterObject;
            }
            catch (Exception ex) { Log.Error("Wanderer story", ex); return false; }
        }

        // The roll holds all day, so without this a refused wanderer would ask again every time he is spoken to that day.
        private static readonly System.Collections.Generic.HashSet<string> RefusedToday = new System.Collections.Generic.HashSet<string>();

        private static string Key(Hero h) => h.StringId + "@" + (int)CampaignTime.Now.ToDays;

        private static void Refuse() { if (Hero.OneToOneConversationHero is { } h) RefusedToday.Add(Key(h)); }

        public static int Chance(float renown) => Math.Min(Settings.ModSettings.JoinMaxChance, Settings.ModSettings.JoinBaseChance + (int)(renown / 100f));

        private static bool Asks()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                if (!Settings.ModSettings.JoinRequests || h == null || !Eligible(h) || RefusedToday.Contains(Key(h))) return false;
                if (!Sought.Contains(h.StringId) && Roll.Percent("join" + h.StringId, (int)CampaignTime.Now.ToDays) >= Chance(Clan.PlayerClan.Renown)) return false;
                SetAsk(h);
                return true;
            }
            catch (Exception ex) { Log.Error("Join request", ex); return false; }
        }

        /// <summary>Who he is, what he heard of the player, how he sees the player and his offer, each from many variations.</summary>
        private static void SetAsk(Hero h)
        {
            int seed = Logic.Lines.Stable(h.StringId) + (int)CampaignTime.Now.ToDays;
            // A strong wanderer sees an equal; a high clan tier draws service; the rest want the road.
            var view = h.GetSkillValue(DefaultSkills.Leadership) + h.Level * 3 > Hero.MainHero.GetSkillValue(DefaultSkills.Leadership) + Hero.MainHero.Level * 3 ? Logic.Lines.View.Equal
                : Clan.PlayerClan.Tier >= 3 && Logic.Lines.Pick(3, seed, "tier") > 0 ? Logic.Lines.View.Superior
                : Logic.Lines.View.Ticket;
            var parts = Logic.Lines.JoinParts(seed, DeedBehavior.Latest, view).Select(id => DeedBehavior.Render(id, h.IsFemale));
            TaleWorlds.Localization.MBTextManager.SetTextVariable("LS_JOIN_ASK", string.Join(" ", parts));
        }

        private static bool Eligible(Hero h)
        {
            var clan = Clan.PlayerClan;
            var party = MobileParty.MainParty;
            if (!h.IsWanderer || !h.IsAlive || h.CompanionOf != null || h.PartyBelongedTo != null || h.IsPrisoner) return false;
            if (clan == null || clan.Companions.Count >= clan.CompanionLimit) return false;
            if (party == null || party.MemberRoster.TotalManCount >= party.Party.PartySizeLimit) return false;
            return !Logic.Lines.Skilled(SkillTotal(h), Hero.AllAliveHeroes.Where(w => w.IsWanderer && w.CompanionOf == null).Select(SkillTotal), Settings.ModSettings.SkilledShare);
        }

        private static int SkillTotal(Hero h) => TaleWorlds.CampaignSystem.Extensions.Skills.All.Sum(h.GetSkillValue);

        private static void Accept()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                AddCompanionAction.Apply(Clan.PlayerClan, h);
                AddHeroToPartyAction.Apply(h, MobileParty.MainParty);
            }
            catch (Exception ex) { Log.Error("Join accept", ex); }
        }
    }
}
