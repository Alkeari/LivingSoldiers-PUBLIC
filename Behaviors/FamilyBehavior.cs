using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// From a companion's conversation: adopt as son or daughter, take as sibling, or found a branch clan in the player's kingdom.
    /// Parent links and clans are the game's own saved data, so a reload keeps them.
    /// </summary>
    internal sealed class FamilyBehavior : CampaignBehaviorBase
    {
        private const string BranchId = "_ls_branch_";
        private static readonly Random Rng = new Random();

        /// <summary>Branch clans that already got their family, so one that dies out is not given another.</summary>
        private static List<string> _served = new List<string>();

        public FamilyBehavior() => _served = new List<string>();

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, AddDialogs);
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, _ => ClanLateFather());
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, JoinLoneFounders);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("LS_FamilyClans", ref _served);
            _served ??= new List<string>();
        }

        /// <summary>A branch clan founded before relatives came along, its leader still alone, gets them now.</summary>
        private static void JoinLoneFounders()
        {
            if (!Settings.ModSettings.Family || !Settings.ModSettings.ClanFamily) return;
            foreach (var clan in Clan.All.Where(c => c.StringId.Contains(BranchId) && !c.IsEliminated && !_served.Contains(c.StringId)).ToList())
            {
                var lead = clan.Leader;
                if (lead == null || !lead.IsAlive) continue;
                if (clan.Heroes.Any(h => h != lead && h != lead.Father)) { _served.Add(clan.StringId); continue; }
                BringFamily(lead, clan);
            }
        }

        private static void BringFamily(Hero lead, Clan clan)
        {
            var home = clan.HomeSettlement;
            if (home == null || home.MapFaction != clan.MapFaction) home = clan.Kingdom?.Settlements.FirstOrDefault(s => s.IsTown) ?? home;
            if (home == null) return;
            MoveHousehold(lead, clan, home);
            // A leader adopted by the player has the player's parents or the player as his own. New kin come without links then, since a link would make them the player's kin too.
            bool linked = lead.Father == null && lead.Mother == null;
            Hero? father = null, mother = null, uncle = null;
            int adult = Campaign.Current.Models.AgeModel.HeroComesOfAge;
            foreach (var (role, female, age) in Kin.Plan((int)lead.Age, Settings.ModSettings.ClanRelatives, adult, Rng))
            {
                try
                {
                    var h = Relative(lead, clan, home, female, age);
                    if (h == null) return;
                    if (!_served.Contains(clan.StringId)) _served.Add(clan.StringId);
                    if (!linked) continue;
                    switch (role)
                    {
                        case KinRole.Father: father = h; lead.Father = h; break;
                        case KinRole.Mother: mother = h; lead.Mother = h; if (father != null) h.Spouse = father; break;
                        case KinRole.Sibling: h.Father = father; h.Mother = mother; break;
                        case KinRole.Uncle:
                            // The game knows an uncle only as a parent's sibling, so the two share a late father.
                            if (father == null) break;
                            if (father.Father == null) father.Father = LateFather(h.Age > father.Age ? h : father);
                            h.Father = father.Father;
                            uncle ??= h;
                            break;
                        case KinRole.Cousin:
                            if (uncle == null) break;
                            if (uncle.IsFemale) h.Mother = uncle; else h.Father = uncle;
                            break;
                    }
                }
                catch (Exception ex) { Log.Error("Bringing a relative into a clan", ex); }
            }
        }

        /// <summary>His spouse, children and theirs leave the player's clan with him. The player's own spouse, children and their households stay.</summary>
        private static void MoveHousehold(Hero lead, Clan clan, Settlement home)
        {
            var me = Hero.MainHero;
            // The player or a child of the player; a founder the player adopted still takes his own household.
            bool Players(Hero? x) => x != null && x != lead && (x == me || x.Father == me || x.Mother == me);
            var house = new List<Hero> { lead };
            for (int i = 0; i < house.Count; i++)
                foreach (var k in house[i].Children.Append(house[i].Spouse))
                    if (k != null && k.IsAlive && k.Clan == Clan.PlayerClan && !Players(k) && !Players(k.Spouse) && !Players(k.Father) && !Players(k.Mother) && !house.Contains(k)) house.Add(k);
            foreach (var k in house.Skip(1))
            {
                try
                {
                    if (k.CompanionOf != null) RemoveCompanionAction.ApplyByByTurningToLord(Clan.PlayerClan, k);
                    if (k.GovernorOf != null) ChangeGovernorAction.RemoveGovernorOf(k);
                    if (!k.IsLord) k.SetNewOccupation(Occupation.Lord);
                    var party = k.PartyBelongedTo;
                    bool led = party?.LeaderHero == k;
                    party?.MemberRoster.RemoveTroop(k.CharacterObject);
                    k.Clan = clan;
                    if (party == null) continue;
                    if (led && party.IsLordParty) DisbandPartyAction.StartDisband(party);
                    k.ChangeState(Hero.CharacterStates.Active);
                    EnterSettlementAction.ApplyForCharacterOnly(k, home);
                }
                catch (Exception ex) { Log.Error("Moving a founder's household", ex); }
            }
        }

        private static Hero? Relative(Hero lead, Clan clan, Settlement home, bool female, int age)
        {
            var culture = lead.Culture;
            var templates = culture?.LordTemplates?.Where(c => c.Occupation == Occupation.Lord && c.Culture == culture).ToList();
            // The game's own are all men; a mod's may hold women, and a man is never made from one.
            if (templates != null) templates = templates.Any(c => c.IsFemale == female) ? templates.Where(c => c.IsFemale == female).ToList() : templates.Where(c => !c.IsFemale).ToList();
            var template = templates?.Count > 0 ? templates[Rng.Next(templates.Count)] : culture?.EliteBasicTroop ?? culture?.BasicTroop;
            if (culture == null || template == null) return null;
            var h = HeroCreator.CreateSpecialHero(template, home, clan, null, age);
            h.Culture = culture;
            h.SetNewOccupation(Occupation.Lord);
            if (female != h.IsFemale)
            {
                h.IsFemale = female;
                if (female) h.StaticBodyProperties = GenderPatch.Body(template, null, Rng.Next(1, 100000)).StaticProperties;
                NameGenerator.Current.GenerateHeroNameAndHeroFullName(h, out var first, out var full, false);
                h.SetName(full, first);
            }
            // Dressed as a lord of the same culture and sex dresses, since the templates hold men's gear.
            var model = Hero.AllAliveHeroes.Where(x => x != h && x.IsLord && x.Clan != clan && x.Clan != Clan.PlayerClan && x.Culture == culture && x.IsFemale == female && x.Age >= Campaign.Current.Models.AgeModel.HeroComesOfAge).ToList();
            if (model.Count > 0)
            {
                var m = model[Rng.Next(model.Count)];
                EquipmentHelper.AssignHeroEquipmentFromEquipment(h, m.CivilianEquipment);
                EquipmentHelper.AssignHeroEquipmentFromEquipment(h, m.BattleEquipment);
            }
            h.ChangeState(Hero.CharacterStates.Active);
            EnterSettlementAction.ApplyForCharacterOnly(h, home);
            return h;
        }

        private static void AddDialogs(CampaignGameStarter s)
        {
            s.AddPlayerLine("LS_fam_child", "hero_main_options", "LS_fam_child_ok", "{=LS_Fam_Child}I would be proud to call you my {?COMPANION.GENDER}daughter{?}son{\\?}.", CanChild, null);
            s.AddDialogLine("LS_fam_child_ok", "LS_fam_child_ok", "hero_main_options", "{=LS_Fam_ChildOk}Then I am yours, and glad of it.", null, MakeChild);
            s.AddPlayerLine("LS_fam_sib", "hero_main_options", "LS_fam_sib_ok", "{=LS_Fam_Sib}From today you are my {?COMPANION.GENDER}sister{?}brother{\\?}.", CanSibling, null);
            s.AddDialogLine("LS_fam_sib_ok", "LS_fam_sib_ok", "hero_main_options", "{=LS_Fam_SibOk}Then family we are.", null, MakeSibling);
            s.AddPlayerLine("LS_fam_clan", "hero_main_options", "LS_fam_clan_ok", "{=LS_Fam_Clan}I want you to found a clan of your own, under my banner.", CanClan, null);
            s.AddDialogLine("LS_fam_clan_ok", "LS_fam_clan_ok", "close_window", "{=LS_Fam_ClanOk}I will not let you down.", null, FoundClan);
        }

        private static Hero? Companion()
        {
            var h = Hero.OneToOneConversationHero;
            if (!Settings.ModSettings.Family || h == null || h.CompanionOf != Clan.PlayerClan || !h.IsAlive || h.IsPrisoner) return null;
            if (h.GetRelationWithPlayer() < Settings.ModSettings.FamilyRelation) return null;
            StringHelpers.SetCharacterProperties("COMPANION", h.CharacterObject);
            return h;
        }

        private static bool IsFamily(Hero h, Hero m) =>
            h.Father == m || h.Mother == m || m.Father == h || m.Mother == h || h == m.Spouse
            || (h.Father != null && h.Father == m.Father) || (h.Mother != null && h.Mother == m.Mother);

        private static bool CanChild()
        {
            var h = Companion();
            var m = Hero.MainHero;
            return h != null && !IsFamily(h, m) && m.Age - h.Age >= Settings.ModSettings.AdoptAgeGap && (m.IsFemale ? h.Mother == null : h.Father == null);
        }

        private static bool CanSibling()
        {
            var h = Companion();
            var m = Hero.MainHero;
            return h != null && !IsFamily(h, m) && ((m.Father != null && h.Father == null) || (m.Mother != null && h.Mother == null) || (m.Father == null && m.Mother == null && h.Father == null && h.Mother == null));
        }

        private static bool CanClan() => Companion() is Hero c && c.Spouse != Hero.MainHero && (c.PartyBelongedTo == null || c.PartyBelongedTo == MobileParty.MainParty) && Clan.PlayerClan.Kingdom != null && Clan.PlayerClan.HomeSettlement != null;

        private static void MakeChild()
        {
            try
            {
            var h = Hero.OneToOneConversationHero;
            var m = Hero.MainHero;
            if (m.IsFemale) h.Mother = m; else h.Father = m;
            var sp = m.Spouse;
            if (sp != null) { if (sp.IsFemale) { if (h.Mother == null) h.Mother = sp; } else if (h.Father == null) h.Father = sp; }
            }
            catch (Exception ex) { Log.Error("Adopting a child", ex); }
        }

        private static void MakeSibling()
        {
            try
            {
            var h = Hero.OneToOneConversationHero;
            var m = Hero.MainHero;
            // A player with no parents (a sandbox start) gets a late father, the only way the game links two heroes as siblings.
            if (m.Father == null && m.Mother == null) m.Father = LateFather(m);
            if (h.Father == null && m.Father != null) h.Father = m.Father;
            if (h.Mother == null && m.Mother != null) h.Mother = m.Mother;
            }
            catch (Exception ex) { Log.Error("Adopting a sibling", ex); }
        }

        // Saves from 1.4.0 and earlier hold a late father with no clan, which crashes the wedding cutscene: give him the clan of his child.
        private static void ClanLateFather()
        {
            try
            {
                // The player's late father first, so a sibling's branch clan never takes him; then a branch clan's late grandfather.
                var f = Hero.MainHero?.Father;
                if (f != null && f.Clan == null && f.IsDead) f.Clan = Clan.PlayerClan;
                // A late father of the player's family, for when an heir has taken over; companions are not family.
                foreach (var h in Clan.PlayerClan.Heroes.Where(h => h.IsAlive && h.CompanionOf == null).ToList())
                    if (h.Father is { Clan: null, IsDead: true } pf) pf.Clan = Clan.PlayerClan;
                foreach (var h in Hero.AllAliveHeroes.Where(h => h.Clan?.StringId.Contains(BranchId) == true).ToList())
                    if (h.Father is { Clan: null, IsDead: true } late) late.Clan = h.Clan;
            }
            catch (Exception ex) { Log.Error("Late father clan", ex); }
        }

        private static Hero? LateFather(Hero m)
        {
            try
            {
                var template = m.Culture?.LordTemplates?.FirstOrDefault(c => !c.IsFemale);
                if (template == null) return null;
                var father = HeroCreator.CreateSpecialHero(template, null, m.Clan, null, (int)m.Age + 25);
                // The wedding cutscene shows the groom's father's clan banner; a clanless father crashed it natively (runs 93 to 99).
                if (father.Clan == null) father.Clan = m.Clan;
                father.ChangeState(Hero.CharacterStates.Dead);
                // Without a death day his age counts to the end of time.
                father.SetDeathDay(CampaignTime.Now);
                return father;
            }
            catch (Exception ex) { Log.Error("Late father", ex); return null; }
        }

        private static void FoundClan()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                var player = Clan.PlayerClan;
                var home = player.HomeSettlement;
                RemoveCompanionAction.ApplyByByTurningToLord(player, h);
                h.SetNewOccupation(Occupation.Lord);
                var name = GameTexts.FindText("str_generic_clan_name");
                name.SetTextVariable("CLAN_NAME", h.FirstName ?? h.Name);
                var clan = Clan.CreateClan(player.StringId + BranchId + h.StringId);
                clan.ChangeClanName(name, name);
                // A bandit culture has no lord party template or noble kin, so a founder from one takes his kingdom's culture.
                if (h.Culture == null || !h.Culture.IsMainCulture) h.Culture = player.Kingdom?.Culture ?? player.Culture;
                clan.Culture = h.Culture;
                clan.Banner = new Banner(player.Banner);
                clan.Kingdom = player.Kingdom;
                clan.SetInitialHomeSettlement(home);
                h.Clan = clan;
                clan.SetLeader(h);
                clan.IsNoble = true;
                CampaignEventDispatcher.Instance.OnClanCreated(clan, true);
                if (h.PartyBelongedTo == MobileParty.MainParty) MobileParty.MainParty.MemberRoster.AddToCounts(h.CharacterObject, -1);
                if (h.PartyBelongedTo == null)
                    LordPartyComponent.CreateLordParty(h.CharacterObject.StringId, h, MobileParty.MainParty.Position, 3f, home, h);
                if (Settings.ModSettings.ClanFamily) BringFamily(h, clan);
            }
            catch (Exception ex) { Log.Error("Founding a branch clan", ex); }
        }
    }
}
