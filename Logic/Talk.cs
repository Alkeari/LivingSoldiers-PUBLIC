namespace LivingSoldiers.Logic
{
    /// <summary>
    /// What a soldier says in conversation. His backstory is never read out: it picks how he talks about home, why he
    /// serves and what he hopes for, and his record, wounds and the party's state pick the rest. English defaults here;
    /// TalkBehavior renders each through the game's localization as LS_Talk_&lt;Topic&gt;_&lt;index&gt;.
    /// </summary>
    public static class Talk
    {
        public static readonly string[] Greetings =
        {
            "{?PLAYER.GENDER}Madam{?}Sir{\\?}! {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. I haven't seen a real fight yet, but I'm ready when you need me.",
            "{NAME} here. What can I do for you?",
            "Oh. {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. What is it?",
            "{NAME}! Good to see you, {?PLAYER.GENDER}madam{?}sir{\\?}. The lads are in fine spirits.",
            "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. Still standing, more or less.",
            "{NAME}. You need something? I've a few more scars than when I joined, but I'm here.",
            "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. You haven't any bread on you, I suppose?"
        };

        /// <summary>By trade: how he talks about home. {PLACE} is his home or "my village".</summary>
        public static readonly string[] Home =
        {
            "I worked the fields near {PLACE}. Up before the sun, bent over till dark. Marching's easier on the back, believe it or not.",
            "I kept sheep in the hills by {PLACE}. Quiet work. You learn to watch the tree line for wolves. Now I watch it for men.",
            "I was apprenticed to the smith in {PLACE}. I can tell good steel from bad by the ring of it. Most of what we carry rings bad, {?PLAYER.GENDER}madam{?}sir{\\?}.",
            "I fished out of {PLACE}. My hands still smell of it on wet days, I swear.",
            "My family ran the mill in {PLACE}. Everyone needs flour, so everyone knew us. Out here, nobody knows anybody.",
            "I drove a cart in and out of {PLACE}. I know every rut and every inn on that road. Not much use to me now.",
            "I hunted the woods around {PLACE}. I can track a deer for a day. I'd sooner a deer than a man. A deer never tracks you back.",
            "I made pots in {PLACE}. Bowls, jugs, the lot. Strange thing, going from making things to breaking them.",
            "I mucked out stables in {PLACE}. I know horses better than people. Horses are kinder, mostly.",
            "I cut wood in the forest by {PLACE}. I still look at the trees wherever we camp and think what I'd take first.",
            "I worked the tanning pits in {PLACE}. You don't want to know the smell. This camp is a flower garden beside it.",
            "I laid stone in {PLACE}. Walls, mostly. I can't pass one now without looking for the bad joints.",
            "I brewed ale in {PLACE}. Good ale, too. What they pour in camp would shame my old master.",
            "I guarded caravans out of {PLACE}. Bandits, heat, bad water. This is the same work with better company.",
            "I begged in {PLACE}, {?PLAYER.GENDER}madam{?}sir{\\?}. No shame in saying it. Here I have a place, and nobody spits at me.",
            "I was a carpenter in {PLACE}. I fixed half the roofs in town. I still look at a cart and want to fix the joints."
        };

        /// <summary>By reason: why he took up arms.</summary>
        public static readonly string[] Why =
        {
            "Honest answer? The pay. A farmer sees a handful of coins a season. Here it comes every week, as long as you live to collect it.",
            "I owed money to the wrong man. Joining up was the one place he couldn't follow. Don't tell anyone.",
            "My brother joined first. Someone had to keep him out of trouble. Still trying.",
            "Raiders burned our place. Took the land, the animals, everything. I'd like to meet them again, with a company beside me this time.",
            "I wanted to see the world, {?PLAYER.GENDER}madam{?}sir{\\?}. There's no more to it than that.",
            "I was hungry, {?PLAYER.GENDER}madam{?}sir{\\?}. Simple as that. They said the army would feed me.",
            "My family owed a lord service, and I was the one they could spare. So here I am.",
            "There was a quarrel at home. Words were said that can't be unsaid. Leaving was easier than staying.",
            "I'm saving up. One day I'll buy a bit of land of my own, with a well and a few goats.",
            "I had nothing to go back to. This company is the nearest thing to a home I've got."
        };

        /// <summary>By reason: what he hopes for when the fighting ends.</summary>
        public static readonly string[] Future =
        {
            "Spend it all, I suppose. A warm bed, a fat goose, and no one shouting orders at dawn.",
            "Go somewhere far away, under another name. Somewhere he's never heard of.",
            "Get my brother home in one piece. After that, I'll think about me.",
            "Take back what's ours. Plant it again. Maybe that's foolish, but it's what keeps me going.",
            "Keep going, I think. There's always another road. Maybe I'll write some of it down, if I learn my letters.",
            "Never be hungry again. That's the whole plan, {?PLAYER.GENDER}madam{?}sir{\\?}.",
            "Finish my service and go home with my head high. That's enough for me.",
            "Go home and make it right, if they'll have me. Or find out they won't.",
            "The farm. A well, a few goats, a roof that doesn't leak. I've got it all planned to the last fence post.",
            "Stay, if you'll keep me. I don't know what else I'd do."
        };

        /// <summary>Asked "Do you regret it?": by record.</summary>
        public static readonly string[] Regret =
        {
            "Ask me after my first real fight, {?PLAYER.GENDER}madam{?}sir{\\?}. Right now I just want to know if I'll stand or run.",
            "Some nights. Then morning comes, and there's work to do, and I stop thinking about it.",
            "No. I've earned my place here. Every man in this company knows my name.",
            "I've bled for this more than I thought I would. Regret it? No. But I think about it."
        };

        /// <summary>Asked "How are you holding up?": by wounds, food and morale.</summary>
        public static readonly string[] Holding =
        {
            "Well enough, {?PLAYER.GENDER}madam{?}sir{\\?}. My boots are holding and my back doesn't ache. Can't ask for more.",
            "I've been hit once or twice. The surgeon says I'll keep everything I came with, so that's something.",
            "I've been patched up more times than a peasant's coat. Everything aches. But I can still do my part.",
            "Hungry, {?PLAYER.GENDER}madam{?}sir{\\?}, if I'm honest. We all are. The stores are running thin.",
            "Tired. We all are. Some of the lads are talking about home a lot. That's never a good sign."
        };

        /// <summary>Asked about his fighting: by battles and kills; {KILLS} and {BATTLES} are his record.</summary>
        public static readonly string[] Fighting =
        {
            "I haven't been in a real battle yet. I've drilled, though. I know the signals and where to stand.",
            "I've been in {BATTLES} {?MANY_BATTLES}fights{?}fight{\\?}, but I haven't brought a man down yet. My sergeant says it'll come.",
            "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, {KILLS} {?MANY_KILLS}men{?}man{\\?} down. I'm still learning, but I'm learning fast.",
            "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, {KILLS} {?MANY_KILLS}men{?}man{\\?} down. I don't count them for pride. I count them so I don't forget."
        };

        /// <summary>Asked what the men are saying: by morale and food.</summary>
        public static readonly string[] Men =
        {
            "They're in high spirits, {?PLAYER.GENDER}madam{?}sir{\\?}. Loud at night and quick in the morning. They'd follow you anywhere just now.",
            "The usual grumbling. The boots, the weather, the sergeant. Nothing a good win won't cure.",
            "They're worried, {?PLAYER.GENDER}madam{?}sir{\\?}. Too many hard days, not enough to show for it. A word from you would help.",
            "They're talking about the food. Or the lack of it. Hungry men get ideas."
        };

        /// <summary>Opens his first talk with the player, in place of a greeting: by record.</summary>
        public static readonly string[] Meet =
        {
            "{?PLAYER.GENDER}Madam{?}Sir{\\?}! We haven't spoken before. Let me introduce myself. I'm {NAME}, and I've yet to see a battle.",
            "I've fought under your banner, {?PLAYER.GENDER}madam{?}sir{\\?}, but we've never spoken. Let me introduce myself. {NAME}.",
            "You know my work, {?PLAYER.GENDER}madam{?}sir{\\?}, if not my face. I'm {NAME}. {KILLS} of your enemies met me first."
        };

        /// <summary>By trade: who he was, told when he introduces himself.</summary>
        public static readonly string[] MeetHome =
        {
            "I was a farmhand by {PLACE} before this.",
            "I was a shepherd near {PLACE} once.",
            "I learned the hammer from a smith in {PLACE}.",
            "I was a fisherman's hand at {PLACE}.",
            "I'm a miller's child from {PLACE}.",
            "I drove carts around {PLACE}.",
            "I hunted for my supper near {PLACE}.",
            "I was a potter in {PLACE}, if you can believe it.",
            "I looked after horses in {PLACE}.",
            "I felled trees near {PLACE}.",
            "I was a tanner in {PLACE}. You get used to the smell.",
            "I was a mason in {PLACE}.",
            "I was a brewer in {PLACE}, and I miss it most evenings.",
            "I walked with caravans out of {PLACE}.",
            "I had no trade, {?PLAYER.GENDER}madam{?}sir{\\?}. I begged in the streets of {PLACE}.",
            "I was a carpenter in {PLACE}."
        };

        /// <summary>By reason: why he came, told after <see cref="MeetHome"/>.</summary>
        public static readonly string[] MeetWhy =
        {
            "The pay brought me here. I'll not pretend otherwise.",
            "I left owing money, and I'd sooner not say to whom.",
            "I had a brother gone to war, so I went too.",
            "Raiders took our land, and I took up a weapon.",
            "I wanted to see what lay past the next hill.",
            "I was hungry, and I heard soldiers eat.",
            "My family owed a lord service, and I was sent to pay it.",
            "I quarreled with my kin and walked out the door.",
            "I mean to earn enough for a farm of my own.",
            "There's nobody waiting for me back there."
        };

        /// <summary>His answer to the player's welcome.</summary>
        public static readonly string[] MeetThanks =
        {
            "Thank you, {?PLAYER.GENDER}madam{?}sir{\\?}. I won't let you down."
        };

        /// <summary>By unit type and record (see ArmIndex), after what he says of the fighting. No line names a weapon: a bowman and a crossbowman are both archers.</summary>
        public static readonly string[] Arm =
        {
            "They tell me it's all shoulders and feet once the lines meet.",
            "In the press you can hardly lift your arms, never mind bring a man down.",
            "It's close work, on foot. You smell them before you reach them.",
            "At the practice butts I hit what I aim at. The practice butts don't run at you.",
            "I shoot, they move.",
            "You pick one man out of the crowd, and then he isn't there. It's an odd way to meet people.",
            "My horse has more sense than I do. I'm leaving the first charge to him.",
            "At a gallop you get one chance at a man, and then you're past him.",
            "Hit them, ride through, turn, do it again. Never stop in the middle. That's where riders die.",
            "Ride and shoot at once, they say, as if a man had four hands.",
            "Everything's moving, {?PLAYER.GENDER}madam{?}sir{\\?}. Me, the horse, them. My shots go somewhere in between.",
            "They chase, we run, and we shoot while we run. They never do learn."
        };

        /// <summary>By unit type and the state of things (see CampIndex), after how he is holding up.</summary>
        public static readonly string[] Camp =
        {
            "Full kit weighs double on an empty stomach.",
            "It's a long day on your feet with nobody talking.",
            "My feet have gone hard as hooves, and I'm proud of them.",
            "My hands shake when I haven't eaten, and shaking hands can't aim.",
            "I sit and check my gear, over and over. It's better than thinking.",
            "My hands are steady and my eyes are clear. An archer can't ask for better.",
            "I gave my horse the last of my apple. He still looked at me like I'd robbed him.",
            "My horse hangs his head. They pick it up from us.",
            "My horse is sound and so am I, in that order.",
            "It's hard to sit a horse and aim at anything when your belly's growling.",
            "I ride out on my own in the evenings. It's easier than sitting in camp.",
            "The horse is fresh and my aim's good. Find me someone to annoy."
        };

        /// <summary>By stores that are thin, one kind, varied or ordinary, after what the men are saying.</summary>
        public static readonly string[] Food =
        {
            "They've noticed the stores going down, though. A few more days, I'd guess.",
            "There's enough to eat, though it's the same thing every night.",
            "And the food's good. Something different in the pot most nights.",
            "They're fed, and no one has a word to say against the cook."
        };

        /// <summary>By morale low, middling or high, after the men talk of hunger.</summary>
        public static readonly string[] Mood =
        {
            "And their hearts are as empty as their bellies. Be careful, {?PLAYER.GENDER}madam{?}sir{\\?}.",
            "They'll bear it a while. Not forever.",
            "They're taking it well, I'll say that. They trust you."
        };

        /// <summary>By how far he has traveled with the company: said by one who joined to see the world.</summary>
        public static readonly string[] World =
        {
            "I've seen very little of it yet.",
            "I've seen some of it now. I'd like to see the rest.",
            "And I have. I've stopped counting the roads."
        };

        /// <summary>Asked how much he has seen with the company: by how far he has traveled with it (see TravelIndex); the last is a man of an older save, whose road is not known.</summary>
        public static readonly string[] Travel =
        {
            "Not much yet, {?PLAYER.GENDER}madam{?}sir{\\?}. My boots are still clean.",
            "A fair bit, for someone like me.",
            "More than I can keep straight, {?PLAYER.GENDER}madam{?}sir{\\?}. The towns run together.",
            "I never kept count, {?PLAYER.GENDER}madam{?}sir{\\?}. I go where the company goes."
        };

        /// <summary>The places themselves, after Travel: one place, or the latest few; {WHERE} names them.</summary>
        public static readonly string[] Been =
        {
            "I've been to {WHERE} with the company, and that's the list.",
            "Lately it's been {WHERE}."
        };

        /// <summary>After he speaks of home, when the company has been there with him.</summary>
        public static readonly string[] HomeSeen =
        {
            "We've been there since I joined. It looked smaller."
        };

        public static int MeetIndex(int battles, int kills)
        {
            if (battles == 0) return 0;
            return kills >= Veteran ? 2 : 1;
        }

        public static int GreetingIndex(int battles, int kills, int wounds, float morale, float foodDays)
        {
            if (foodDays < Hungry) return 6;
            if (battles == 0) return 0;
            if (morale < 30) return 2;
            if (wounds >= 3) return 5;
            if (wounds > 0 && morale < 60) return 4;
            if (morale >= 70) return 3;
            return 1;
        }

        public static int RegretIndex(int battles, int kills, int wounds)
        {
            if (battles == 0) return 0;
            if (wounds >= 3) return 3;
            if (kills >= Veteran) return 2;
            return 1;
        }

        public static int HoldingIndex(int wounds, float morale, float foodDays)
        {
            if (foodDays < Hungry) return 3;
            if (wounds >= 3) return 2;
            if (wounds > 0) return 1;
            if (morale < 40) return 4;
            return 0;
        }

        public static int FightingIndex(int battles, int kills)
        {
            if (battles == 0) return 0;
            if (kills == 0) return 1;
            return kills >= Veteran ? 3 : 2;
        }

        public static int MenIndex(float morale, float foodDays)
        {
            if (foodDays < Hungry) return 3;
            if (morale >= 70) return 0;
            if (morale < 40) return 2;
            return 1;
        }

        /// <summary>Days of food left under which men speak of hunger, and under which they see the stores run down.</summary>
        public const float Hungry = 2, Thin = 5;

        /// <summary>Kills that make a man known for it. Not the promotion setting, which a player may put at 1.</summary>
        public const int Veteran = 10;

        /// <summary>0 on foot, 1 archer, 2 horseman, 3 horse archer.</summary>
        public static int Unit(bool mounted, bool ranged) => (mounted ? 2 : 0) + (ranged ? 1 : 0);

        public static int ArmIndex(int unit, int battles, int kills) => unit * 3 + (battles == 0 ? 0 : kills == 0 ? 1 : 2);

        public static int CampIndex(int unit, float morale, float foodDays) => unit * 3 + (foodDays < Hungry ? 0 : morale < 40 ? 1 : 2);

        public static int FoodIndex(float foodDays, int kinds) => foodDays < Thin ? 0 : kinds >= 4 ? 2 : kinds <= 1 ? 1 : 3;

        public static int MoodIndex(float morale) => morale < 40 ? 0 : morale < 70 ? 1 : 2;

        /// <summary>0 little, 1 some, 2 far, 3 not known. A party covers about 120 of the map's units in a day on the road.</summary>
        public static int TravelIndex(float distance, int places, bool known)
        {
            if (distance >= 3000 && places >= 10) return 2;
            if (distance >= 500) return 1;
            return known ? 0 : 3;
        }

        /// <summary>A companion, lord or lady asked about the travels shared with the player: by battles fought together.</summary>
        public static readonly string[] Shared =
        {
            "We have not fought a battle side by side yet, {?PLAYER.GENDER}my lady{?}my lord{\\?}. The road has been quiet with us.",
            "One battle together so far. I remember every moment of it.",
            "{BATTLES} battles at your side now. Each one taught me something about how you fight.",
            "{BATTLES} battles together. I no longer think of them as yours or mine. They are ours."
        };

        /// <summary>What he adds of his own kills in those battles; said only after at least one shared battle.</summary>
        public static readonly string[] SharedKills =
        {
            "I have not brought down a foe beside you yet.",
            "One foe fell to my hand beside you.",
            "{KILLS} foes fell to my hand beside you.",
            "{KILLS} foes fell to my hand beside you. I keep the count so I forget none of them."
        };

        /// <summary>Said first when the count began after he was already with the player, so the numbers claim nothing about before.</summary>
        public static readonly string[] SharedSince =
        {
            "Since I began keeping count:"
        };

        public static int SharedIndex(int battles) => battles <= 0 ? 0 : battles == 1 ? 1 : battles < 10 ? 2 : 3;

        public static int SharedKillsIndex(int kills) => kills <= 0 ? 0 : kills == 1 ? 1 : kills < Veteran ? 2 : 3;
    }
}
