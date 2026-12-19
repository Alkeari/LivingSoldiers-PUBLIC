using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LivingSoldiers.Behaviors;
using LivingSoldiers.Logic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;

namespace LivingSoldiers.Services
{
    /// <summary>
    /// Turns on the party screen's own Talk button for a troop of named men; vanilla then opens the conversation wherever the player is
    /// (camp, map, town, village, castle). A troop of several first asks which man; with that off, each press talks to the next.
    /// </summary>
    internal static class PartyTalk
    {
        private static int _turn;
        private static SoldierRecord? _picked;

        public static void Patch(Harmony harmony)
        {
            harmony.Patch(AccessTools.Method(typeof(PartyCharacterVM), nameof(PartyCharacterVM.UpdateTalkable)),
                postfix: new HarmonyMethod(typeof(PartyTalk), nameof(TalkablePostfix)));
            harmony.Patch(AccessTools.Method(typeof(PartyCharacterVM), nameof(PartyCharacterVM.ExecuteTalk)),
                prefix: new HarmonyMethod(typeof(PartyTalk), nameof(TalkPrefix)));
            var open = AccessTools.Method(typeof(PartyVM), "ExecuteOpenConversation");
            if (open != null) harmony.Patch(open, prefix: new HarmonyMethod(typeof(PartyTalk), nameof(OpenPrefix)));
        }

        public static void TalkablePostfix(PartyCharacterVM __instance)
        {
            try
            {
                if (!Settings.ModSettings.Names || !Settings.ModSettings.SoldierTalk) return;
                if (__instance.Character == null || __instance.Character.IsHero || __instance.IsPrisoner
                    || __instance.Side != TaleWorlds.CampaignSystem.Party.PartyScreenLogic.PartyRosterSide.Right) return;
                var owner = SoldierBehavior.Current;
                if (owner == null || MobileParty.MainParty == null) return;
                if (!owner.Book.For(MobileParty.MainParty.StringId, __instance.Character.StringId).Any()) return;
                __instance.IsTalkableCharacter = true;
                __instance.CanTalk = true;
                __instance.TalkHint ??= new HintViewModel();
                __instance.TalkHint.HintText = GameTexts.FindText("str_talk_button");
            }
            catch (Exception ex) { Log.Error("Party talk button", ex); }
        }

        /// <summary>In a town whose guards are of his troop, vanilla would walk the player to a guard; a named man is talked to himself.</summary>
        public static bool OpenPrefix(PartyVM __instance)
        {
            try
            {
                var row = __instance.CurrentCharacter;
                var owner = SoldierBehavior.Current;
                if (TalkBehavior.Current == null || owner == null || row?.Character == null || row.IsPrisoner || row.Side != PartyScreenLogic.PartyRosterSide.Right) return true;
                // Applying the party screen's changes may have sent him away or raised his rank; a man still in the troop then answers.
                owner.Reconcile();
                var men = owner.Book.For(MobileParty.MainParty.StringId, row.Character.StringId).ToList();
                if (!men.Contains(TalkBehavior.Current)) TalkBehavior.Current = men.FirstOrDefault();
                if (TalkBehavior.Current == null) return true;
                CampaignMission.OpenConversationMission(new ConversationCharacterData(CharacterObject.PlayerCharacter, PartyBase.MainParty),
                    new ConversationCharacterData(row.Character, PartyBase.MainParty));
                __instance.IsInConversation = true;
                return false;
            }
            catch (Exception ex) { Log.Error("Opening a soldier talk", ex); return true; }
        }

        /// <summary>False while the player is asked which man; the answer presses Talk again.</summary>
        public static bool TalkPrefix(PartyCharacterVM __instance)
        {
            try
            {
                // A talk asked for earlier but never opened must not answer this press.
                TalkBehavior.Current = null;
                if (_picked != null) { TalkBehavior.Current = _picked; _picked = null; return true; }
                if (!Settings.ModSettings.Names || !Settings.ModSettings.SoldierTalk || __instance.Character == null || __instance.Character.IsHero || __instance.IsPrisoner
                    || __instance.Side != PartyScreenLogic.PartyRosterSide.Right || MobileParty.MainParty == null) return true;
                var men = SoldierBehavior.Current?.Book.For(MobileParty.MainParty.StringId, __instance.Character.StringId).ToList();
                if (men == null || men.Count == 0) return true;
                if (men.Count > 1 && Settings.ModSettings.ChooseSoldier) { Ask(__instance, men); return false; }
                TalkBehavior.Current = men[_turn++ % men.Count];
            }
            catch (Exception ex) { Log.Error("Party talk", ex); }
            return true;
        }

        private static void Ask(PartyCharacterVM row, List<SoldierRecord> men)
        {
            var entries = men.OrderByDescending(RecordBook.Seasoning).ThenBy(r => r.Name).Select(r =>
            {
                var t = new TextObject("{=LS_Pick_Man}{NAME}: kills {KILLS}, battles {BATTLES}");
                t.SetTextVariable("NAME", r.Name);
                t.SetTextVariable("KILLS", r.Kills);
                t.SetTextVariable("BATTLES", r.Battles);
                return new InquiryElement(r, t.ToString(), null, true, StoryText.Render(r.Backstory));
            }).ToList();
            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(
                new TextObject("{=LS_Pick_Title}Who do you want to talk to?").ToString(), row.Character.Name.ToString(), entries, true, 1, 1,
                new TextObject("{=LS_Pick_Talk}Talk").ToString(), GameTexts.FindText("str_cancel").ToString(),
                chosen =>
                {
                    _picked = chosen?.FirstOrDefault()?.Identifier as SoldierRecord;
                    if (_picked == null) return;
                    try { row.ExecuteTalk(); }
                    finally { _picked = null; }
                }, null, "", true));
        }
    }
}
