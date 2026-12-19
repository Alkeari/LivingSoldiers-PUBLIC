using System;
using System.Collections.Generic;
using System.Linq;

namespace LivingSoldiers.Logic
{
    /// <summary>
    /// Lines built from parts: each slot holds many variations and the circumstances pick the slot,
    /// so two speakers in the same circumstance nearly never say the same whole line.
    /// Every part is English with a stable localization id: LS_L_&lt;Group&gt;_&lt;index&gt;.
    /// </summary>
    public static class Lines
    {
        /// <summary>What the player last did that people talk about.</summary>
        public enum Deed { None, Victory, Tournament, Conquest }

        /// <summary>How a wanderer sees the player: an equal to ride beside, a lord to serve, or a road to adventure.</summary>
        public enum View { Equal, Superior, Ticket }

        public static readonly string[] Recognize =
        {
            "You're {PLAYER.NAME} of {CLAN}, aren't you?",
            "{PLAYER.NAME}! Of {CLAN}, if I'm not mistaken.",
            "I know that banner. {CLAN}. And you must be {PLAYER.NAME}.",
            "So you're the {?PLAYER.GENDER}woman{?}man{\\?} they call {PLAYER.NAME}. {CLAN}, yes?",
            "Forgive me, but you are {PLAYER.NAME}? Of {CLAN}?",
            "They said {PLAYER.NAME} of {CLAN} had come to town. I hoped it was true.",
            "{CLAN}. I'd know those colors anywhere. {PLAYER.NAME}, is it?",
            "Well met, {PLAYER.NAME} of {CLAN}. Your name travels ahead of you.",
        };

        public static readonly string[] Victory =
        {
            "Word is you broke {ENEMY} not {DAYS} days past.",
            "They're still talking about how you beat {ENEMY}.",
            "I heard what you did to {ENEMY}. The whole tavern did.",
            "A man came through with news of {ENEMY}. Beaten, he said, and by you.",
        };

        public static readonly string[] Tournament =
        {
            "I saw you win the tournament at {PLACE}. Or heard of it, from a dozen mouths.",
            "The champion of {PLACE}'s tournament, standing right here.",
            "They say no one could touch you in the lists at {PLACE}.",
            "Your win at {PLACE}'s tournament is all anyone could talk about.",
        };

        public static readonly string[] Conquest =
        {
            "You took {PLACE}. That's no small thing.",
            "The banner over {PLACE} is yours now, they say.",
            "I heard the walls of {PLACE} didn't hold against you.",
            "{PLACE} fell to you. People notice that kind of thing.",
        };

        public static readonly string[] Renown =
        {
            "I've heard wondrous tales of your clan.",
            "Your name comes up in every tavern from here to the coast.",
            "Songs are being sung about your company. Bad ones, mostly, but songs.",
            "People speak of your clan with respect. Some with fear.",
            "Even the merchants know your name, and they care for nothing but coin.",
        };

        public static readonly string[] Equal =
        {
            "I've fought my own battles. I think we'd do well side by side.",
            "I'm no green recruit. I'd stand beside you, not behind you.",
            "You and I have walked similar roads, I think. Let's walk this one together.",
            "I don't need a master. I'd like a partner worth the name.",
        };

        public static readonly string[] Superior =
        {
            "I'd be honored to serve under you.",
            "I know my place, and I'd like it to be in your company.",
            "Serving someone like you would be the making of me.",
            "Give me a place among your people and I'll prove worth it.",
        };

        public static readonly string[] Ticket =
        {
            "I've been stuck in this town too long. You look like the road out.",
            "Wherever you're going, it's sure to be more interesting than here.",
            "I want to see the world, and you seem to see all of it.",
            "Stories follow you. I'd like to be in a few of them.",
        };

        public static readonly string[] Promise =
        {
            "May I join you? I promise I won't slow you down.",
            "Take me with you. I ask no fee.",
            "Let me ride with you. You won't regret it.",
            "I'd join you, if you'll have me. No pay needed.",
            "Have you room for one more? I'll earn my keep.",
            "Say the word and I'm yours. I ask nothing but a place.",
        };

        /// <summary>A soldier's word on what the company did; empty for none.</summary>
        public static readonly string[] SoldierDeed =
        {
            "We sent {ENEMY} running, {?PLAYER.GENDER}madam{?}sir{\\?}. The lads haven't stopped talking about it.",
            "After {ENEMY}, I'd follow you through a wall.",
            "Still feel it from the fight with {ENEMY}. Worth it, though.",
            "Saw you in the lists at {PLACE}, {?PLAYER.GENDER}madam{?}sir{\\?}. Half the company bet on you. The smart half.",
            "Champion of {PLACE}! The men are proud to march behind you.",
            "{PLACE} is ours now. Never thought I'd stand on those walls.",
            "Hard to believe we took {PLACE}. I keep looking up at the banner.",
        };

        /// <summary>Whether <paramref name="own"/> is among the top <paramref name="percent"/> of <paramref name="all"/>; equals are never skilled against each other.</summary>
        public static bool Skilled(int own, System.Collections.Generic.IEnumerable<int> all, int percent)
        {
            int total = 0, below = 0;
            foreach (int x in all) { total++; if (x < own) below++; }
            return below * 100 >= (100 - percent) * total;
        }

        /// <summary>Picks one option, the same one for the same speaker and day, so a line does not change mid-talk.</summary>
        public static int Pick(int count, int seed, string slot) =>
            count <= 0 ? -1 : (int)((uint)(seed * 31 + Stable(slot)) * 2654435761u % (uint)count);

        public static int Stable(string s)
        {
            unchecked { int h = 17; foreach (var c in s ?? "") h = h * 31 + c; return h; }
        }

        /// <summary>The ids of the parts a wanderer's join request is built from, in order.</summary>
        public static List<string> JoinParts(int seed, Deed deed, View view)
        {
            var parts = new List<string> { Id("Recognize", Pick(Recognize.Length, seed, "r")) };
            var (group, table) = deed switch
            {
                Deed.Victory => ("Victory", Victory),
                Deed.Tournament => ("Tournament", Tournament),
                Deed.Conquest => ("Conquest", Conquest),
                _ => ("Renown", Renown),
            };
            parts.Add(Id(group, Pick(table.Length, seed, "d")));
            var (vg, vt) = view switch { View.Equal => ("Equal", Equal), View.Superior => ("Superior", Superior), _ => ("Ticket", Ticket) };
            parts.Add(Id(vg, Pick(vt.Length, seed, "v")));
            parts.Add(Id("Promise", Pick(Promise.Length, seed, "p")));
            return parts;
        }

        /// <summary>The soldier's word on a deed, or null when he has none to give or the deed fits no line.</summary>
        public static string? SoldierDeedId(int seed, Deed deed)
        {
            int[] fit = deed switch { Deed.Victory => new[] { 0, 1, 2 }, Deed.Tournament => new[] { 3, 4 }, Deed.Conquest => new[] { 5, 6 }, _ => Array.Empty<int>() };
            if (fit.Length == 0 || Pick(3, seed, "say") == 0) return null;
            return Id("SoldierDeed", fit[Pick(fit.Length, seed, "sd")]);
        }

        public static string Id(string group, int index) => "LS_L_" + group + "_" + index;

        public static string English(string id)
        {
            var p = id.Split('_');
            return Table(p[2])[int.Parse(p[3])];
        }

        public static string[] Table(string group) => group switch
        {
            "Recognize" => Recognize, "Victory" => Victory, "Tournament" => Tournament, "Conquest" => Conquest, "Renown" => Renown,
            "Equal" => Equal, "Superior" => Superior, "Ticket" => Ticket, "Promise" => Promise, "SoldierDeed" => SoldierDeed,
            _ => throw new ArgumentException(group),
        };

        public static readonly string[] Groups = { "Recognize", "Victory", "Tournament", "Conquest", "Renown", "Equal", "Superior", "Ticket", "Promise", "SoldierDeed" };
    }
}
