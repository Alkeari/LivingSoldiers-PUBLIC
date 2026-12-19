using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;

namespace LivingSoldiers.Services
{
    /// <summary>
    /// Vanilla values gold the player gives a hero of his own clan as a loss to that clan, so a companion refuses the gift and gains no relation.
    /// Valued as the receiver's gain instead, the gift is accepted and the overpay raises relation as with any other hero.
    /// A wanderer has no clan, so vanilla values the gift for the faction of the settlement he stands in; in a town the player owns or of his kingdom
    /// that is the player's faction, and the gift again counts as a loss. It is valued as his gain there too.
    /// </summary>
    internal static class GiftPatch
    {
        private static readonly AccessTools.FieldRef<GoldBarterable, Hero> Other = AccessTools.FieldRefAccess<GoldBarterable, Hero>("_otherHero");
        private static readonly AccessTools.FieldRef<GoldBarterable, TaleWorlds.CampaignSystem.Party.PartyBase> OtherParty = AccessTools.FieldRefAccess<GoldBarterable, TaleWorlds.CampaignSystem.Party.PartyBase>("_otherParty");

        public static void Patch(Harmony harmony) =>
            harmony.Patch(AccessTools.Method(typeof(GoldBarterable), nameof(GoldBarterable.GetUnitValueForFaction)),
                postfix: new HarmonyMethod(typeof(GiftPatch), nameof(Postfix)));

        public static void Postfix(GoldBarterable __instance, IFaction faction, ref int __result)
        {
            try
            {
                if (!Settings.ModSettings.Offers || __result != -1 || __instance.OriginalOwner != Hero.MainHero) return;
                var other = Other(__instance);
                if (other == null || other == Hero.MainHero) return;
                if (faction == Clan.PlayerClan && other.Clan == Clan.PlayerClan || other.Clan == null && faction == OtherParty(__instance)?.MapFaction) __result = 1;
            }
            catch (Exception ex) { Log.Error("Gold gift value", ex); }
        }
    }
}
