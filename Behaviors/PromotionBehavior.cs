using System;
using System.Linq;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// After a battle, asks once whether a soldier who has earned it becomes a companion. Never automatic.
    /// The question waits until the map is the active screen: asked over the post-battle loot screen, the new companion
    /// joined a roster that screen had already drawn and did not show there.
    /// </summary>
    internal sealed class PromotionBehavior : CampaignBehaviorBase
    {
        private readonly Random _rng = new Random();
        private bool _pending;

        public override void RegisterEvents()
        {
            CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, OnBattleEnd);
            CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, AddDialogs);
        }

        public override void SyncData(IDataStore dataStore) { }

        private void OnBattleEnd(MapEvent mapEvent)
        {
            _pending = true;
            try
            {
                // Companions who fought beside the player gain relation; the battle's own roster, since a wounded one is still in the party.
                if (!Settings.ModSettings.SharedBattleRelation || mapEvent == null) return;
                var side = mapEvent.PartiesOnSide(mapEvent.PlayerSide);
                foreach (var h in side.Where(p => p.Party == PartyBase.MainParty).SelectMany(p => BattleHeroes.Of(p, mapEvent))
                    .Where(h => h != Hero.MainHero && h.IsAlive && h.CompanionOf == Clan.PlayerClan).Distinct().ToList())
                    ChangeRelationAction.ApplyPlayerRelation(h, Settings.ModSettings.RelationPerBattle, false, false);
            }
            catch (Exception ex) { Log.Error("Shared battle relation", ex); }
        }

        private void OnTick(float dt)
        {
            if (!_pending || !(Game.Current?.GameStateManager?.ActiveState is TaleWorlds.CampaignSystem.GameState.MapState) || PlayerEncounter.Current != null) return;
            _pending = false;
            if (!Settings.ModSettings.Names || !Settings.ModSettings.Promotion) return;
            Ask(Settings.ModSettings.PromotionsPerBattle);
        }

        /// <summary>Asks about one earned soldier, then about the next once answered, up to <paramref name="left"/> in all.</summary>
        private void Ask(int left)
        {
            try
            {
                var owner = SoldierBehavior.Current;
                var clan = Clan.PlayerClan;
                var party = MobileParty.MainParty;
                if (left <= 0 || owner == null || clan == null || party == null || clan.Companions.Count >= clan.CompanionLimit) return;
                owner.Reconcile();
                var r = owner.Book.Soldiers.Where(x => x.PartyId == party.StringId && x.HasEarnedPromotion).OrderByDescending(RecordBook.Seasoning).FirstOrDefault();
                if (r == null) return;
                var body = new TextObject("{=LS_Promote_Body}{NAME} has fought {BATTLES} battles and taken {KILLS} lives under you. Make {NAME} a companion?");
                body.SetTextVariable("NAME", r.Name);
                body.SetTextVariable("BATTLES", r.Battles);
                body.SetTextVariable("KILLS", r.Kills);
                InformationManager.ShowInquiry(new InquiryData(new TextObject("{=LS_Promote_Title}Promotion").ToString(), body.ToString(),
                    true, true, GameTexts.FindText("str_yes").ToString(), GameTexts.FindText("str_no").ToString(),
                    () => { Promote(r); Ask(left - 1); }, () => { r.Declined = true; Ask(left - 1); }), true);
            }
            catch (Exception ex) { Log.Error("Promotion prompt", ex); }
        }

        private void Promote(SoldierRecord r)
        {
            Hero? hero = null;
            CharacterObject? troop = null;
            var removed = false;
            var owner = SoldierBehavior.Current;
            var party = MobileParty.MainParty;
            try
            {
                troop = CharacterObject.Find(r.TroopId);
                if (owner == null || party == null || troop == null || party.MemberRoster.GetTroopRoster().All(e => e.Character != troop)) return;
                // Born where his story says he comes from.
                Backstory.TryParse(r.Backstory, out _, out _, out var place);
                var born = (place.Length > 0 ? TaleWorlds.CampaignSystem.Settlements.Settlement.Find(place) : null) ?? party.CurrentSettlement ?? party.HomeSettlement;
                hero = HeroCreator.CreateSpecialHero(troop, born, null, null,
                    Campaign.Current.Models.AgeModel.HeroComesOfAge + 4 + _rng.Next(14));
                foreach (var skill in TaleWorlds.CampaignSystem.Extensions.Skills.All)
                    if (troop.GetSkillValue(skill) > hero.GetSkillValue(skill)) hero.SetSkillValue(skill, troop.GetSkillValue(skill));
                if (r.Female && !hero.IsFemale)
                {
                    hero.IsFemale = true;
                    hero.StaticBodyProperties = GenderPatch.Body(troop, null, r.Id).StaticProperties;
                }
                var name = new TextObject("{=!}" + r.Name);
                hero.SetName(name, name);
                hero.EncyclopediaText = new TextObject("{=!}" + StoryText.Render(r.Backstory));
                hero.SetNewOccupation(Occupation.Wanderer);
                hero.ChangeState(Hero.CharacterStates.Active);
                owner.Book.Soldiers.Remove(r);
                party.MemberRoster.AddToCounts(troop, -1);
                removed = true;
                AddCompanionAction.Apply(Clan.PlayerClan, hero);
                AddHeroToPartyAction.Apply(hero, party);
                ServiceBehavior.Current?.Seed(hero, r.Battles, r.Kills);
                // Set exactly: ApplyPlayerRelation lets the player's Charm raise it above the soldier's earned value.
                if (r.StartingRelation > 0) hero.SetPersonalRelation(Hero.MainHero, r.StartingRelation);
            }
            catch (Exception ex)
            {
                Log.Error("Promoting a soldier", ex);
                Undo(hero, party, troop, owner, r, removed);
            }
        }

        /// <summary>A promotion that failed halfway (another mod's listener throwing, an odd troop) must not leave a live hero with no party, which crashes later ticks.</summary>
        private static void Undo(Hero? hero, MobileParty? party, CharacterObject? troop, SoldierBehavior? owner, SoldierRecord r, bool removed)
        {
            try
            {
                if (hero == null || (party != null && hero.PartyBelongedTo == party)) return;
                if (removed && party != null && troop != null) party.MemberRoster.AddToCounts(troop, 1);
                // The record comes off before the roster count, so it is put back whenever it is missing, not only when both steps ran.
                if (owner != null && !owner.Book.Soldiers.Contains(r)) owner.Book.Soldiers.Add(r);
                r.Declined = true;
                // AddCompanionAction sets CompanionOf, which Hero.Clan returns first; clearing only Clan left him a companion of the player.
                if (hero.CompanionOf == Clan.PlayerClan) hero.CompanionOf = null;
                if (hero.Clan == Clan.PlayerClan) hero.Clan = null;
                hero.ChangeState(Hero.CharacterStates.Disabled);
                Log.Info("Promotion of " + r.Name + " undone after an error; he stays in the ranks.");
            }
            catch (Exception ex) { Log.Error("Undoing a failed promotion", ex); }
        }

        /// <summary>
        /// Vanilla's wanderer introduction reads texts keyed by the hero's wanderer template; a promoted soldier's template is
        /// his troop, which has none, so "Tell me about yourself" and "What's your story again?" showed ERROR lines. These answer first, with his own story.
        /// </summary>
        private static void AddDialogs(CampaignGameStarter s)
        {
            s.AddDialogLine("LS_promoted_intro", "wanderer_preintroduction", "hero_main_options", "{=!}{LS_PROMOTED_STORY}", PromotedIntro, null, 200);
            s.AddDialogLine("LS_promoted_story", "wanderer_introduction_a", "hero_main_options", "{=!}{LS_PROMOTED_STORY}", PromotedIntro, null, 200);

            // Courtship: vanilla opens it through lord-only diplomacy talk, so a promoted soldier is asked from his own options.
            // The persuasion stages after it are vanilla's own; only the end differs, since his clan leader is the player.
            s.AddPlayerLine("LS_court_open", "hero_main_options", "LS_court_open_reply", "{=LS_Court_Open}I find myself thinking of you more than a commander should.", CanOpenCourtship,
                () => ChangeRomanticStateAction.Apply(Hero.MainHero, Hero.OneToOneConversationHero, Romance.RomanceLevelEnum.CourtshipStarted), 101);
            s.AddDialogLine("LS_court_open_reply", "LS_court_open_reply", "lord_pretalk", "{=LS_Court_Reply}I had hoped you might say so. Let us get to know each other better, then.", null, null);
            s.AddDialogLine("LS_court_wed", "lord_conclude_courtship_stage_2", "close_window", "{=LS_Court_Wed}Then there is no one else to ask. Let us be wed.",
                () => MarriagePatch.Courtable(Hero.OneToOneConversationHero) && Hero.OneToOneConversationHero.Clan == Clan.PlayerClan,
                () => MarriagePatch.Wed(Hero.OneToOneConversationHero), 200);
        }

        private static bool CanOpenCourtship()
        {
            var h = Hero.OneToOneConversationHero;
            if (!MarriagePatch.Courtable(h)) return false;
            var level = Romance.GetRomanticLevel(Hero.MainHero, h);
            // As vanilla: a first try, or another chance after a failed one.
            return level == Romance.RomanceLevelEnum.Untested || level == Romance.RomanceLevelEnum.FailedInCompatibility || level == Romance.RomanceLevelEnum.FailedInPracticalities;
        }

        public static bool IsPromoted(Hero? hero) =>
            hero != null && hero.IsWanderer && (hero.Template == null || !hero.Template.IsTemplate || hero.Template.Occupation != Occupation.Wanderer);

        private static bool PromotedIntro()
        {
            try
            {
                var hero = Hero.OneToOneConversationHero;
                if (!IsPromoted(hero)) return false;
                var story = hero!.EncyclopediaText?.ToString() ?? "";
                var t = new TextObject(story.Length == 0
                    ? "{=LS_Promoted_NoStory}You know me, {?PLAYER.GENDER}my lady{?}my lord{\\?}. I stood in your ranks before you raised me up."
                    : "{=LS_Promoted_Story}You know me, {?PLAYER.GENDER}my lady{?}my lord{\\?}. I stood in your ranks before you raised me up. {STORY}");
                if (Hero.MainHero?.CharacterObject is { } me) Helpers.StringHelpers.SetCharacterProperties("PLAYER", me, t);
                t.SetTextVariable("STORY", story);
                MBTextManager.SetTextVariable("LS_PROMOTED_STORY", t.ToString());
                return true;
            }
            catch (Exception ex) { Log.Error("Promoted soldier introduction", ex); return false; }
        }
    }
}
