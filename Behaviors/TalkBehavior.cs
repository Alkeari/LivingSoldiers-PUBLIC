using System;
using System.Linq;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// The conversation with a named soldier, used in every scene: party screen talk and battle interaction both land here.
    /// The player picks topics from a hub; his backstory, record, wounds and the party's state choose what he answers, and
    /// the backstory itself is never read out.
    /// </summary>
    internal sealed class TalkBehavior : CampaignBehaviorBase
    {
        /// <summary>The soldier being spoken to, set just before the conversation opens.</summary>
        public static SoldierRecord? Current;

        private const string Hub = "LS_talk_hub";

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, AddDialogs);
            // Left set, a later talk with any man of the same troop (a bandit leader of a troop we also field) would open this conversation.
            CampaignEvents.ConversationEnded.AddNonSerializedListener(this, _ => Current = null);
            // A talk picked on the party screen but never opened (vanilla's "Apply Changes?" answered no) is dropped once time runs.
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, () => Current = null);
        }

        public override void SyncData(IDataStore dataStore) { }

        private static void AddDialogs(CampaignGameStarter s)
        {
            s.AddDialogLine("LS_talk_start", "start", Hub, "{LS_GREETING}", Greeting, null, 200);

            // As a companion does: he introduces himself once, and the player may hear him out or skip it.
            s.AddDialogLine("LS_meet_start", "start", "LS_meet_reply", "{LS_GREETING}", Meeting, () => { if (Current != null) Current.Met = true; }, 201);
            s.AddPlayerLine("LS_meet_ask", "LS_meet_reply", "LS_meet_story", "{=LS_Talk_Ask_Meet}Tell me about yourself.", null, null);
            s.AddPlayerLine("LS_meet_skip", "LS_meet_reply", "LS_talk_more", "{=LS_Talk_Ask_Skip}Let's skip the pleasantries.", null, null);
            s.AddDialogLine("LS_meet_story", "LS_meet_story", "LS_meet_after", "{LS_REPLY}",
                () => Say(_ => Line("MeetHome", Home(), Talk.MeetHome) + " " + Line("MeetWhy", Reason(), Talk.MeetWhy)), null);
            s.AddPlayerLine("LS_meet_welcome", "LS_meet_after", "LS_meet_thanks", "{=LS_Talk_Welcome}I'm glad to have you with us.", null, null);
            s.AddPlayerLine("LS_meet_remember", "LS_meet_after", "LS_meet_thanks", "{=LS_Talk_Remember}I'll remember your name.", null, null);
            s.AddDialogLine("LS_meet_thanks", "LS_meet_thanks", Hub, "{LS_REPLY}", () => Say(_ => Line("MeetThanks", 0, Talk.MeetThanks)), null);

            Topic(s, "home", "{=LS_Talk_Ask_Home}Where are you from?", () => Line("Home", Home(), Talk.Home) + HomeSeen());
            Topic(s, "why", "{=LS_Talk_Ask_Why}Why did you take up arms?", () => Line("Why", Reason(), Talk.Why) + World(), "LS_talk_why_after");
            s.AddPlayerLine("LS_talk_regret", "LS_talk_why_after", "LS_talk_regret_reply", "{=LS_Talk_Ask_Regret}Do you regret it?", null, null);
            s.AddPlayerLine("LS_talk_why_back", "LS_talk_why_after", "LS_talk_more", "{=LS_Talk_Ask_Other}Let's talk about something else.", null, null);
            s.AddDialogLine("LS_talk_regret_reply", "LS_talk_regret_reply", Hub, "{LS_REPLY}",
                () => Say(r => Line("Regret", Talk.RegretIndex(r.Battles, r.Kills, r.Wounds), Talk.Regret)), null);
            Topic(s, "future", "{=LS_Talk_Ask_Future}What will you do when this is all over?", () => Line("Future", Reason(), Talk.Future));
            Topic(s, "holding", "{=LS_Talk_Ask_Holding}How are you holding up?",
                () => Line("Holding", Talk.HoldingIndex(Cur.Wounds, Morale(), FoodDays()), Talk.Holding)
                    + Camp());
            Topic(s, "fighting", "{=LS_Talk_Ask_Fighting}How has the fighting been for you?",
                () => Line("Fighting", Talk.FightingIndex(Cur.Battles, Cur.Kills), Talk.Fighting)
                    + " " + Line("Arm", Talk.ArmIndex(Unit(), Cur.Battles, Cur.Kills), Talk.Arm));
            Topic(s, "road", "{=LS_Talk_Ask_Road}How much of the country have you seen with us?", Road);
            Topic(s, "men", "{=LS_Talk_Ask_Men}What are the men saying?", () => Line("Men", Talk.MenIndex(Morale(), FoodDays()), Talk.Men) + " "
                + (FoodDays() < Talk.Hungry ? Line("Mood", Talk.MoodIndex(Morale()), Talk.Mood) : Line("Food", Talk.FoodIndex(FoodDays(), FoodKinds()), Talk.Food)));

            s.AddDialogLine("LS_talk_more", "LS_talk_more", Hub, "{=LS_Talk_More}{?PLAYER.GENDER}Madam{?}Sir{\\?}?", null, null);
            s.AddPlayerLine("LS_talk_bye", Hub, "close_window", "{=LS_Talk_Bye}Carry on, soldier.", null, () => Current = null);
        }

        /// <summary>A hub topic: the player's question, then his reply, then back to the hub (or to <paramref name="after"/>).</summary>
        private static void Topic(CampaignGameStarter s, string id, string ask, Func<string> reply, string after = Hub)
        {
            s.AddPlayerLine("LS_talk_" + id, Hub, "LS_talk_" + id + "_reply", ask, null, null);
            s.AddDialogLine("LS_talk_" + id + "_reply", "LS_talk_" + id + "_reply", after, "{LS_REPLY}", () => Say(_ => reply()), null);
        }

        private static SoldierRecord Cur => Current!;

        /// <summary>The soldier standing here, or the one picked on the party screen when nobody here carries a record. A pick whose talk never opened must not answer for another man.</summary>
        private static SoldierRecord? Speaker(CharacterObject? ch)
        {
            var here = NamingLogic.RecordOf(Campaign.Current.ConversationManager.OneToOneConversationAgent as TaleWorlds.MountAndBlade.Agent);
            // A town guard may carry the record of a garrison man of another troop, so only a pick is held to its troop.
            if (here != null) return Current = Settings.ModSettings.SoldierTalk ? here : null;
            return Current != null && ch != null && Current.TroopId == ch.StringId ? Current : null;
        }

        private static bool Meeting()
        {
            try
            {
                var ch = CharacterObject.OneToOneConversationCharacter;
                var r = Speaker(ch);
                if (!Settings.ModSettings.Introductions || ch == null || ch.IsHero || r == null || r.Met) return false;
                MBTextManager.SetTextVariable("LS_GREETING", Line("Meet", Talk.MeetIndex(r.Battles, r.Kills), Talk.Meet));
                return true;
            }
            catch (Exception ex) { Log.Error("Soldier introduction", ex); return false; }
        }

        private static bool Greeting()
        {
            try
            {
                var ch = CharacterObject.OneToOneConversationCharacter;
                var r = Speaker(ch);
                if (ch == null || ch.IsHero || r == null) return false;
                var greeting = Line("Greeting", Talk.GreetingIndex(r.Battles, r.Kills, r.Wounds, Morale(), FoodDays()), Talk.Greetings);
                // A man who was there may speak of the company's latest deed, unless he is hungry or low.
                if (r.SawDeed && FoodDays() >= Talk.Hungry && Morale() >= 40 && Lines.SoldierDeedId(r.Id + (int)CampaignTime.Now.ToDays, DeedBehavior.Latest) is { } deed)
                    greeting += " " + DeedBehavior.Render(deed, r.Female);
                MBTextManager.SetTextVariable("LS_GREETING", greeting);
                return true;
            }
            catch (Exception ex) { Log.Error("Talk greeting", ex); return false; }
        }

        private static bool Say(Func<SoldierRecord, string> text)
        {
            try
            {
                if (Current == null) return false;
                MBTextManager.SetTextVariable("LS_REPLY", text(Current));
                return true;
            }
            catch (Exception ex) { Log.Error("Talk reply", ex); return false; }
        }

        private static string Line(string topic, int index, string[] english)
        {
            var r = Cur;
            // His own story stays told one way; what depends on the day may be put another way tomorrow.
            int seed = topic == "Home" || topic == "Why" || topic == "Future" ? r.Id : r.Id + (int)CampaignTime.Now.ToDays * 7919;
            var (id, text) = TalkVariations.Pick(topic, index, english[index], seed);
            var t = new TextObject("{=" + id + "}" + text);
            // He calls the player sir or madam by the player's own gender.
            if (Hero.MainHero?.CharacterObject is { } me) Helpers.StringHelpers.SetCharacterProperties("PLAYER", me, t);
            t.SetTextVariable("NAME", r.Name);
            // English never needs it; Polish and Russian verbs change with the speaker.
            t.SetTextVariable("FEMALE", r.Female ? 1 : 0);
            t.SetTextVariable("KILLS", r.Kills);
            t.SetTextVariable("BATTLES", r.Battles);
            t.SetTextVariable("MANY_KILLS", r.Kills == 1 ? 0 : 1);
            t.SetTextVariable("MANY_BATTLES", r.Battles == 1 ? 0 : 1);
            Backstory.TryParse(r.Backstory, out _, out _, out var place);
            t.SetTextVariable("PLACE", place.Length > 0 ? StoryText.PlaceName(place) : new TextObject("{=LS_Talk_BackHome}my village"));
            t.SetTextVariable("WHERE", Where(r));
            return t.ToString();
        }

        private static int Home() => Backstory.TryParse(Cur.Backstory, out var trade, out _, out _) ? trade : 0;

        private static int Reason() => Backstory.TryParse(Cur.Backstory, out _, out var reason, out _) ? reason : 0;

        /// <summary>One who joined to see the world says how that is going, by how far he has come.</summary>
        private static string World()
        {
            int far = Far();
            return Reason() == SeeTheWorld && far < Talk.World.Length ? " " + Line("World", far, Talk.World) : "";
        }

        private const int SeeTheWorld = 4;

        private static string HomeSeen() =>
            Backstory.TryParse(Cur.Backstory, out _, out _, out var home) && Cur.Places.Contains(home) ? " " + Line("HomeSeen", 0, Talk.HomeSeen) : "";

        private static string Road()
        {
            var said = Line("Travel", Far(), Talk.Travel);
            if (Cur.Places.Count == 0) return said;
            // A man of an older save has been to more than the one place recorded since.
            if (Cur.Places.Count == 1 && !Cur.TravelKnown) return said;
            return said + " " + Line("Been", Cur.Places.Count == 1 ? 0 : 1, Talk.Been);
        }

        private static int Far() => Talk.TravelIndex(Cur.Distance, Cur.Places.Count, Cur.TravelKnown);

        /// <summary>The latest places he has been to, three at most, as a list in the player's language.</summary>
        private static string Where(SoldierRecord r)
        {
            var names = r.Places.Skip(Math.Max(0, r.Places.Count - 3)).Select(p => StoryText.PlaceName(p).ToString()).ToList();
            if (names.Count == 0) return "";
            var list = names[0];
            for (int i = 1; i < names.Count; i++)
            {
                var t = new TextObject(i == names.Count - 1 ? "{=LS_Talk_And}{FIRST} and {LAST}" : "{=LS_Talk_Comma}{FIRST}, {LAST}");
                t.SetTextVariable("FIRST", list);
                t.SetTextVariable("LAST", names[i]);
                list = t.ToString();
            }
            return list;
        }

        /// <summary>His unit's view of things. Not from a man of many wounds who is otherwise content: these lines say he is fit.</summary>
        private static string Camp() =>
            Cur.Wounds >= 3 && Morale() >= 40 && FoodDays() >= Talk.Hungry ? "" : " " + Line("Camp", Talk.CampIndex(Unit(), Morale(), FoodDays()), Talk.Camp);

        private static int Unit()
        {
            var troop = CharacterObject.Find(Cur.TroopId);
            if (troop == null) return 0;
            // The game counts javelin throwers as ranged too; only a man with something to shoot speaks as an archer.
            return Talk.Unit(troop.IsMounted, troop.IsRanged && Enumerable.Range(0, 4).Any(i => troop.Equipment[i].Item?.ItemType
                is ItemObject.ItemTypeEnum.Bow or ItemObject.ItemTypeEnum.Crossbow or ItemObject.ItemTypeEnum.Sling));
        }

        /// <summary>The party he serves in, which for a guard in a town is its garrison.</summary>
        private static MobileParty? Party() =>
            Current == null || Current.PartyId == MobileParty.MainParty?.StringId ? MobileParty.MainParty
                : SoldierBehavior.ClanParties().FirstOrDefault(p => p.StringId == Current.PartyId) ?? MobileParty.MainParty;

        private static float Morale() => Party()?.Morale ?? 50f;

        // A garrison carries no food of its own, so nothing is said of its variety.
        private static int FoodKinds() => Party() is { IsGarrison: false } p ? p.ItemRoster.FoodVariety : 3;

        private static float FoodDays()
        {
            var p = Party();
            if (p == null) return 99f;
            // A garrison eats from its town's stores.
            if (p.IsGarrison)
            {
                var town = p.CurrentSettlement?.Town;
                return town == null || town.FoodChange >= 0 ? 99f : town.FoodStocks / -town.FoodChange;
            }
            var change = p.FoodChange;
            return change >= 0 ? 99f : p.Food / -change;
        }
    }
}
