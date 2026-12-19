using System;
using HarmonyLib;
using LivingSoldiers.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameComponents;

namespace LivingSoldiers.Services
{
    /// <summary>
    /// Vanilla lets only lords marry. A promoted soldier is made marriageable through the game's own model, so courtship, its persuasion and
    /// every mod that changes who may marry whom (same-sex, more than one spouse) work on him as on a lord: this mod decides only that he may marry.
    /// </summary>
    internal static class MarriagePatch
    {
        public static void Patch(Harmony harmony) =>
            harmony.Patch(AccessTools.Method(typeof(DefaultMarriageModel), nameof(DefaultMarriageModel.IsSuitableForMarriage)),
                postfix: new HarmonyMethod(typeof(MarriagePatch), nameof(Postfix)));

        public static void Postfix(Hero maidenOrSuitor, ref bool __result)
        {
            try
            {
                var h = maidenOrSuitor;
                if (__result || !Settings.ModSettings.MarrySoldiers || !PromotionBehavior.IsPromoted(h)) return;
                // Vanilla's own conditions for a lord, less being one.
                var model = Campaign.Current.Models.MarriageModel;
                __result = h.IsActive && h.Spouse == null && !h.IsTemplate && h.PartyBelongedTo?.MapEvent == null && h.PartyBelongedTo?.Army == null
                    && h.Age >= (h.IsFemale ? model.MinimumMarriageAgeFemale : model.MinimumMarriageAgeMale);
            }
            catch (Exception ex) { Log.Error("Soldier marriage check", ex); }
        }

        /// <summary>A promoted soldier who may be courted by the player now: vanilla's own couple check, so other mods' rules hold.</summary>
        public static bool Courtable(Hero? h) =>
            Settings.ModSettings.MarrySoldiers && h != null && Hero.MainHero != null && PromotionBehavior.IsPromoted(h)
            && Campaign.Current.Models.MarriageModel.IsCoupleSuitableForMarriage(Hero.MainHero, h);

        /// <summary>Weds the player and the soldier. He has no clan leader to bargain with but the player, so no barter: he joins the family as a vanilla spouse does.</summary>
        public static void Wed(Hero h)
        {
            try
            {
                MarriageAction.Apply(Hero.MainHero, h);
                if (h.Spouse != Hero.MainHero) return;
                // A spouse is family, not a hired companion.
                h.CompanionOf = null;
                // Hero.Clan reads CompanionOf first, so a companion has no clan of his own until it is set.
                h.Clan = Clan.PlayerClan;
                h.SetNewOccupation(Occupation.Lord);
            }
            catch (Exception ex) { Log.Error("Soldier wedding", ex); }
        }
    }
}
