using HarmonyLib;
using LivingSoldiers.Settings;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace LivingSoldiers.Services
{
    /// <summary>Raises the clan companion limit by the set number of slots per clan tier; 0 leaves it untouched.</summary>
    internal static class SlotPatch
    {
        public static void Patch(Harmony harmony) =>
            harmony.Patch(AccessTools.Method(typeof(DefaultClanTierModel), nameof(DefaultClanTierModel.GetCompanionLimit)),
                postfix: new HarmonyMethod(typeof(SlotPatch), nameof(Postfix)));

        public static void Postfix(Clan clan, ref int __result)
        {
            try
            {
                int extra = ModSettings.ExtraSlotsPerTier;
                if (extra > 0 && clan != null) __result += extra * clan.Tier;
            }
            catch (System.Exception ex) { Log.Error("Companion limit", ex); }
        }
    }
}
