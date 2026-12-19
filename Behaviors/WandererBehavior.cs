using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// Keeps every town between the MCM fewest and most unhired wanderers (1 and 3 by default), where vanilla keeps at most one per town and about 0.6 overall.
    /// A town is topped up to the fewest as the player enters it, every town is filled to the fewest each day, and each day up to 2 towns below the most gain one more.
    /// Wanderers come from vanilla's own creation so templates and gear stay vanilla.
    /// </summary>
    internal sealed class WandererBehavior : CampaignBehaviorBase
    {
        public const int ExtraPerDay = 2;

        private static readonly MethodInfo? VanillaCreate = AccessTools.Method(typeof(CompanionsCampaignBehavior), "CreateCompanionAndAddToSettlement", new[] { typeof(Settlement) });
        private readonly Random _rng = new Random();

        public override void RegisterEvents()
        {
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDaily);
            CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnEntered);
        }

        public override void SyncData(IDataStore dataStore) { }

        private static bool IsFree(Hero h) => h.IsWanderer && h.IsAlive && h.CompanionOf == null && h.PartyBelongedTo == null;

        public static int FreeIn(Settlement s) => s.HeroesWithoutParty.Count(IsFree);

        /// <summary>Before the town's scene loads, so the wanderers added stand in it on this visit.</summary>
        private void OnEntered(MobileParty party, Settlement settlement, Hero hero)
        {
            try
            {
                if (!Settings.ModSettings.MoreWanderers || party == null || party != MobileParty.MainParty || settlement == null || !settlement.IsTown) return;
                FillTo(settlement, Settings.ModSettings.WanderersMin);
            }
            catch (Exception ex) { Log.Error("Adding wanderers on arrival", ex); }
        }

        private void OnDaily()
        {
            try
            {
                if (!Settings.ModSettings.MoreWanderers) return;
                int min = Settings.ModSettings.WanderersMin, max = Settings.ModSettings.WanderersMax;
                var here = Hero.MainHero?.CurrentSettlement;
                var towns = Town.AllTowns.Select(t => t.Settlement).Where(s => s != here && s.SiegeEvent == null).ToList();
                foreach (var town in towns) FillTo(town, min);
                foreach (var town in towns.Where(s => FreeIn(s) < max).OrderBy(_ => _rng.Next()).Take(ExtraPerDay).ToList()) AddOne(town);
            }
            catch (Exception ex) { Log.Error("Adding wanderers", ex); }
        }

        private void FillTo(Settlement town, int count)
        {
            // Bounded so a town where creation keeps failing cannot loop.
            for (int tries = 0; tries < count && FreeIn(town) < count; tries++) AddOne(town);
        }

        private void AddOne(Settlement town)
        {
            int before = FreeIn(town);
            var vanilla = Campaign.Current.GetCampaignBehavior<CompanionsCampaignBehavior>();
            if (vanilla != null && VanillaCreate != null) VanillaCreate.Invoke(vanilla, new object[] { town });
            // Vanilla spawns only templates with no living wanderer, so it adds nobody once those run out.
            if (FreeIn(town) == before) CreateOwn(town);
        }

        /// <summary>Used when vanilla's creation is missing or added nobody (every template of its chosen type already alive).</summary>
        private void CreateOwn(Settlement town)
        {
            var templates = MBObjectManager.Instance.GetObjectTypeList<CharacterObject>().Where(t => t.IsTemplate && t.Occupation == Occupation.Wanderer).ToList();
            if (templates.Count == 0) return;
            var hero = HeroCreator.CreateSpecialHero(templates[_rng.Next(templates.Count)], town, null, null, Campaign.Current.Models.AgeModel.HeroComesOfAge + 5 + _rng.Next(12));
            hero.ChangeState(Hero.CharacterStates.Active);
            TaleWorlds.CampaignSystem.Actions.EnterSettlementAction.ApplyForCharacterOnly(hero, town);
        }
    }
}
