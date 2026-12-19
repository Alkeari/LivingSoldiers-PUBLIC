using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace LivingSoldiers.Services
{
    /// <summary>On a given day about half of a town's unhired wanderers stand in the town center instead of the tavern.</summary>
    internal static class WandererPatches
    {
        public static void Patch(Harmony harmony)
        {
            foreach (var type in new[] { typeof(DefaultHeroAgentLocationModel), AccessTools.TypeByName("NavalDLC.GameComponents.NavalDLCHeroAgentLocationModel") })
            {
                var m = type == null ? null : AccessTools.DeclaredMethod(type, "GetLocationForHero");
                if (m != null) harmony.Patch(m, postfix: new HarmonyMethod(typeof(WandererPatches), nameof(LocationPostfix)));
            }
        }

        public static void LocationPostfix(Hero hero, Settlement settlement, ref Location __result)
        {
            try
            {
                if (hero == null || settlement == null || !settlement.IsTown || !hero.IsWanderer || hero.CompanionOf != null || hero.PartyBelongedTo != null) return;
                if (Roll.Percent("center" + hero.StringId, (int)CampaignTime.Now.ToDays) >= Settings.ModSettings.TownCenterChance) return;
                var center = settlement.LocationComplex?.GetLocationWithId("center");
                if (center != null) __result = center;
            }
            catch (Exception ex) { Log.Error("Wanderer location", ex); }
        }
    }

    /// <summary>A roll that stays the same for one key on one day, so a wanderer does not move each time the scene loads.</summary>
    internal static class Roll
    {
        public static int Percent(string key, int day)
        {
            unchecked
            {
                int h = day * 31 + 17;
                foreach (char c in key) h = h * 31 + c;
                return (h & 0x7fffffff) % 100;
            }
        }
    }
}
