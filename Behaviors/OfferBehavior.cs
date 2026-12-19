using System;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.BarterSystem;
using TaleWorlds.CampaignSystem.Party;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// The vanilla barter, where denars given beyond the deal's value raise relation, offered to companions and wanderers too.
    /// Lords and ladies at peace already have it; this adds it only where the vanilla line is missing.
    /// </summary>
    internal sealed class OfferBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents() => CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, AddDialogs);

        public override void SyncData(IDataStore dataStore) { }

        private static void AddDialogs(CampaignGameStarter s)
        {
            s.AddPlayerLine("LS_offer", "hero_main_options", "LS_offer_listen", "{=CuFvVPNt}I have a proposal that may benefit us both.", Condition, null);
            s.AddDialogLine("LS_offer_listen", "LS_offer_listen", "LS_offer_post", "{=anrenBiB}I am listening.",
                () => BarterManager.Instance.CanPlayerBarterWithHero(Hero.OneToOneConversationHero), Start);
            s.AddDialogLine("LS_offer_busy", "LS_offer_listen", "hero_main_options", "{=LS_Offer_Busy}We have only just bargained. Another time.", null, null);
            s.AddDialogLine("LS_offer_post", "LS_offer_post", "hero_main_options", "{=!}{BARTER_CONCLUSION_LINE}", null, null);
        }

        private static bool Condition()
        {
            var h = Hero.OneToOneConversationHero;
            if (!Settings.ModSettings.Offers || h == null || !h.IsAlive || h.IsPrisoner || h == Hero.MainHero) return false;
            // Vanilla values the offer through a party; with neither his own nor his town's there is nothing to barter through.
            if (h.PartyBelongedTo == null && h.CurrentSettlement?.Party == null) return false;
            // Lords and ladies vanilla already offers this to (same rule as its conversation_lord_barter_on_condition) are left to vanilla, so the line never shows twice.
            if (h.IsLord) return h.MapFaction == null || h.MapFaction.IsMinorFaction || FactionManager.IsAtWarAgainstFaction(Hero.MainHero.MapFaction, h.MapFaction);
            return h.IsWanderer || h.CompanionOf != null;
        }

        private static void Start()
        {
            try
            {
                var h = Hero.OneToOneConversationHero;
                // A wanderer has no clan and no party; vanilla values the offer through his party's faction, so his town's party stands in.
                var other = h.PartyBelongedTo?.Party ?? h.CurrentSettlement?.Party;
                if (other == null) return;
                BarterManager.Instance.StartBarterOffer(Hero.MainHero, h, PartyBase.MainParty, other);
            }
            catch (Exception ex) { Log.Error("Gold offer", ex); }
        }
    }
}
