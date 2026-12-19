using System.Collections.Generic;

namespace LivingSoldiers.Logic
{
    /// <summary>
    /// More ways to say each line of <see cref="Talk"/>, so two soldiers in the same circumstance rarely speak alike.
    /// The key is topic and circumstance; variation n is localized as LS_Talk_&lt;Topic&gt;_&lt;index&gt;_&lt;n&gt;, counted from 1.
    /// </summary>
    public static class TalkVariations
    {
        public static readonly Dictionary<string, string[]> More = new Dictionary<string, string[]>
        {
            ["Shared_0"] = new[]
            {
                "No battle with you yet, {?PLAYER.GENDER}my lady{?}my lord{\\?}. Ask me again when we have bled together.",
                "We have shared the road, not a battle. That will change soon enough.",
            },
            ["Shared_1"] = new[]
            {
                "We have fought together once. Once is enough to know a commander.",
                "Just the one battle with you so far, and I have not forgotten it.",
            },
            ["Shared_2"] = new[]
            {
                "I count {BATTLES} battles with you. Not a bad tally for the time we have had.",
                "{BATTLES} battles fought beside you, and I am still standing to tell it.",
            },
            ["Shared_3"] = new[]
            {
                "{BATTLES} battles with you. Few could say as much.",
                "I have stood with you through {BATTLES} battles. I would not trade one of them.",
            },
            ["SharedKills_0"] = new[]
            {
                "None have fallen to me yet beside you, I'll admit.",
                "I have yet to take a life beside you.",
            },
            ["SharedKills_1"] = new[]
            {
                "I took one life beside you. I remember the face.",
                "One enemy went down to me beside you.",
            },
            ["SharedKills_2"] = new[]
            {
                "I brought down {KILLS} of the enemy beside you.",
                "{KILLS} of the enemy did not get up after meeting me.",
            },
            ["SharedKills_3"] = new[]
            {
                "I brought down {KILLS} of the enemy beside you. More than I like to think about.",
                "{KILLS} of the enemy fell to me beside you. The number weighs on me some nights.",
            },
            ["SharedSince_0"] = new[]
            {
                "I only started counting a while back, so take this as part of the tale:",
            },
            ["Greeting_0"] = new[]
            {
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. No battles to my name yet. Is something wrong, or are you only looking us over?",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. I'm {NAME}. I've checked my kit three times today and not used any of it.",
                "You know my name, {?PLAYER.GENDER}madam{?}sir{\\?}? Well. It's {NAME}, if you didn't. Still waiting on my first battle.",
                "{NAME}, reporting. The old hands keep telling me what it's like. I'd sooner find out.",
            },
            ["Greeting_1"] = new[]
            {
                "Yes, {?PLAYER.GENDER}madam{?}sir{\\?}? {NAME}, at your word.",
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. Nothing to report, which suits me fine.",
                "Morning, {?PLAYER.GENDER}madam{?}sir{\\?}, or whatever hour it is. {NAME}. Did you want me?",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. {NAME}. I was only seeing to my kit. Go on.",
            },
            ["Greeting_2"] = new[]
            {
                "{NAME}. If it's more marching, I'd rather not hear it.",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. I'm {NAME}, and I'm too tired to salute properly.",
                "What now? Sorry, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}. It's been a hard stretch.",
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. I'm still here. Not everyone thinks that's wise.",
            },
            ["Greeting_3"] = new[]
            {
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}! {NAME}. Sit a while, if you like. There's a good mood round the fires.",
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}! Someone was singing about you last night. Most of it was kind.",
                "A fine day to be in your company, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}, if you were wondering.",
                "There you are, {?PLAYER.GENDER}madam{?}sir{\\?}! {NAME}. We were just saying we'd take on anyone this week.",
            },
            ["Greeting_4"] = new[]
            {
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. Forgive me if I don't stand up quickly.",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. {NAME}. The scar looks worse than it is.",
                "It's {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. A little slower than I was, but on my feet.",
                "{NAME}. I healed well enough, {?PLAYER.GENDER}madam{?}sir{\\?}, if that's what you came to ask.",
            },
            ["Greeting_5"] = new[]
            {
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. Ask quickly, before something else starts to hurt.",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. {NAME}. The surgeon greets me by name these days.",
                "Still {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}, though there's a bit less of me each season.",
                "{NAME}. They keep cutting me and I keep turning up. What do you need?",
            },
            ["Home_0"] = new[]
            {
                "We grew barley outside {PLACE}. One bad summer and you eat the seed. I don't miss that arithmetic.",
                "Fields, by {PLACE}. My father's, and his father's. I still look at good soil and think what I'd put in it.",
            },
            ["Home_1"] = new[]
            {
                "Sheep, up above {PLACE}. I knew every one by its face. People laugh, but you would too.",
                "I had a flock near {PLACE} and a dog worth two men. The dog I miss.",
            },
            ["Home_2"] = new[]
            {
                "I worked the bellows at a forge in {PLACE}. I never felt cold until I joined the army.",
                "A smithy in {PLACE}. I was good at nails. Nobody sings about nails, but try building a gate without them.",
            },
            ["Home_3"] = new[]
            {
                "I had a share in a boat at {PLACE}. The water gives and the water takes. They tell me war does too.",
                "Nets and salt, that was {PLACE}. I can mend a net in the dark. No one has asked me to yet.",
            },
            ["Home_4"] = new[]
            {
                "I grew up under a millstone in {PLACE}. I can still sleep through any noise. Useful, in a camp.",
                "We had the mill at {PLACE}. People swore my father put a thumb on the scale. He did, a little.",
            },
            ["Home_5"] = new[]
            {
                "I hauled goods for the market at {PLACE}. The ox did the work. I did the swearing.",
                "Carting, from {PLACE} to anywhere that paid. I've slept under a wagon more than under a roof.",
            },
            ["Home_6"] = new[]
            {
                "I set snares round {PLACE}. You learn to sit still for hours. It's the best training I ever had for sentry duty.",
                "I lived off the woods by {PLACE}. Some of it was even mine to hunt.",
            },
            ["Home_7"] = new[]
            {
                "I had a wheel and a kiln in {PLACE}. There's a jug of mine on half the tables there, I'd wager.",
                "Clay up to the elbows, in {PLACE}. My hands were softer then, if you'll believe it.",
            },
            ["Home_8"] = new[]
            {
                "I slept above the horses in {PLACE}. Warm, at least. I could tell who was riding in by the hoofbeats.",
                "I was the one with the bucket and the shovel at the stables in {PLACE}. Nobody looks down on a soldier the way they did on that shovel.",
            },
            ["Home_9"] = new[]
            {
                "I felled timber near {PLACE}. You learn to hear which way a tree means to go, and to be standing somewhere else.",
                "Wood, out by {PLACE}. Cold mornings, hard work, nobody talking. I liked it more than I knew.",
            },
            ["Home_10"] = new[]
            {
                "I scraped hides in {PLACE}. At least I know whether a boot will last.",
                "The tannery at {PLACE}. We lived downwind of everyone, and everyone made sure of it.",
            },
            ["Home_11"] = new[]
            {
                "I was a mason in {PLACE}. There's a bit of wall there that will outlast both of us, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "I cut and set stone in {PLACE}. Show me a castle wall and I'll show you where they ran short of money.",
            },
            ["Home_12"] = new[]
            {
                "I had the vats at an alehouse in {PLACE}. I was everyone's friend until the barrel ran dry.",
                "Brewing, in {PLACE}. My hands know hops better than steel. Give them time.",
            },
            ["Home_13"] = new[]
            {
                "I walked beside other people's goods from {PLACE}. They grew rich. I grew calluses.",
                "Caravans, out of {PLACE}. You learn to sleep with one eye open and one hand on your purse.",
            },
            ["Home_14"] = new[]
            {
                "I sat by the gate in {PLACE} with a bowl. You see what people are, from down there.",
                "In {PLACE} I slept where they let me, {?PLAYER.GENDER}madam{?}sir{\\?}. The first night I had a tent, I couldn't get used to it.",
            },
            ["Home_15"] = new[]
            {
                "I built doors and tables in {PLACE}. A door that hangs true is a fine thing, and rarer than you'd think.",
                "I had a bench and a good set of tools in {PLACE}. I sold the tools to get here. I still reach for them.",
            },
            ["Why_0"] = new[]
            {
                "Coin, {?PLAYER.GENDER}madam{?}sir{\\?}. I won't dress it up. I like being paid, and you pay.",
                "I counted what I'd earn at home in a year, then what I'd earn here. It wasn't a long sum.",
            },
            ["Why_1"] = new[]
            {
                "There's a man with my name in his ledger. I don't think he reads muster rolls.",
                "Debts, {?PLAYER.GENDER}madam{?}sir{\\?}. An army moves around a lot. That has its uses.",
            },
            ["Why_2"] = new[]
            {
                "I promised our mother I'd watch my brother. She never asked how far I'd have to walk.",
                "My brother came home in a soldier's cloak and I thought, not without me.",
            },
            ["Why_3"] = new[]
            {
                "They came at harvest, with torches. I was away at market. I have thought about that every day.",
                "Someone burned my home and rode off laughing. I joined the first company that rides after such men.",
            },
            ["Why_4"] = new[]
            {
                "I'd never been further than the next village. One morning I kept walking.",
                "I used to watch the travelers go by and wonder where the road went. So I went to find out.",
            },
            ["Why_5"] = new[]
            {
                "There was a bad winter, and then there was a recruiter with a pot of stew. I'm not complicated.",
                "I signed for the bread, {?PLAYER.GENDER}madam{?}sir{\\?}. There are worse reasons.",
            },
            ["Why_6"] = new[]
            {
                "The lord's man came with a list, and our house had to send one. I said I'd go.",
                "A debt of service, {?PLAYER.GENDER}madam{?}sir{\\?}. My family's, not mine. It was paid with me all the same.",
            },
            ["Why_7"] = new[]
            {
                "I said something to my father I shouldn't have. He said something back. I was packed by nightfall.",
                "Family trouble. You can outmarch most things, I've found. Not that one, yet.",
            },
            ["Why_8"] = new[]
            {
                "There's a piece of land I've had my eye on. It costs about four years of this.",
                "I want to own the ground I stand on. Soldiering is the shortest road there that I could find.",
            },
            ["Why_9"] = new[]
            {
                "Nobody was waiting on me anywhere. Here, if I'm late to the fire, someone asks where I was.",
                "I'd lost everyone there was to lose. Then I met this lot.",
            },
            ["Future_0"] = new[]
            {
                "Sleep until noon, with a full purse under the pillow. After that I have no plan at all.",
                "Buy a round for everyone who said I'd come to nothing. Then buy one for me.",
            },
            ["Future_1"] = new[]
            {
                "Keep moving, I expect. He has a long memory and longer arms.",
                "Perhaps I'll pay him back, with something on top. Imagine his face.",
            },
            ["Future_2"] = new[]
            {
                "Deliver my brother to our mother's door, and never let either of them talk me into anything again.",
                "Whatever my brother does, I suppose. I've followed that fool this far.",
            },
            ["Future_3"] = new[]
            {
                "Rebuild. Stone this time, not thatch.",
                "Find the ones who did it, if they still live. Then maybe I can think about planting.",
            },
            ["Future_4"] = new[]
            {
                "See the sea from the other side. There must be another side.",
                "Go home for a week, tell them all of it, and leave again before they stop believing me.",
            },
            ["Future_5"] = new[]
            {
                "Keep a larder. A big one, with a lock, and go and look at it every night.",
                "Cook, perhaps. I'd like to be the one holding the ladle.",
            },
            ["Future_6"] = new[]
            {
                "Walk in through our own gate and tell them it's done. The debt's paid.",
                "Go home owing nobody anything. There aren't many who can say it.",
            },
            ["Future_7"] = new[]
            {
                "Knock on the door. That's as far as I've got. I haven't worked out what to say.",
                "I might send a letter first, and see what comes back.",
            },
            ["Future_8"] = new[]
            {
                "I've picked the spot. South slope, near water. Don't you go buying it, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "Sit on my own doorstep and watch someone else march past.",
            },
            ["Future_9"] = new[]
            {
                "If it ever is over, I'd ask you to find me something to do, {?PLAYER.GENDER}madam{?}sir{\\?}. I'm no good at being alone.",
                "Follow whoever is left, wherever they go. That's family, isn't it?",
            },
            ["Regret_0"] = new[]
            {
                "I haven't done enough yet to regret any of it, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "Not so far. But then, so far it's been walking and digging.",
                "Give me one battle and I'll give you an honest answer.",
                "Only the boots, {?PLAYER.GENDER}madam{?}sir{\\?}. I should have bought better boots.",
            },
            ["Regret_1"] = new[]
            {
                "Now and then, when it rains. It passes when the sun comes out.",
                "I try not to ask myself that before a fight, {?PLAYER.GENDER}madam{?}sir{\\?}. Or after.",
                "A little. I'd regret staying behind more, I think.",
                "Some days. Then someone needs something done, and I forget about it.",
            },
            ["Regret_2"] = new[]
            {
                "Not once. I was nobody before. Now they make room for me at the fire.",
                "Regret it? I found out what I'm good at. Few people ever do.",
                "No, {?PLAYER.GENDER}madam{?}sir{\\?}. I sleep badly, but I sleep proud.",
                "I regret some of the faces. Never the choice.",
            },
            ["Regret_3"] = new[]
            {
                "My knees do. The rest of me would sign again.",
                "Every time the weather turns and the old cuts wake up. Then it passes.",
                "I've left a fair bit of blood behind me, {?PLAYER.GENDER}madam{?}sir{\\?}. I'd like it to have been for something.",
                "Ask the surgeon. He's seen more of me than I have. No, I don't think I do.",
            },
            ["Holding_0"] = new[]
            {
                "Can't complain, {?PLAYER.GENDER}madam{?}sir{\\?}. I try, but nobody listens.",
                "Fit and rested. If every week went like this, I'd do it for half the pay. Don't hold me to that.",
                "Good, {?PLAYER.GENDER}madam{?}sir{\\?}. I even slept last night.",
                "All in one piece, with dry socks. You'd be surprised how much that counts.",
            },
            ["Holding_1"] = new[]
            {
                "The old wound only hurts when I laugh, and the jokes here are poor.",
                "A little stiff where they stitched me, {?PLAYER.GENDER}madam{?}sir{\\?}, but I do my share.",
                "I've a scar to show now. They tell me it'll look well in a tavern.",
                "I've been hit, and I'm still here. I was lucky, and I know it.",
            },
            ["Holding_2"] = new[]
            {
                "There's more stitching than skin in places, {?PLAYER.GENDER}madam{?}sir{\\?}. I'm still upright.",
                "I know what weather is coming by which wound aches. Rain tomorrow, I'd say.",
                "Slow to get up and slow to lie down. In between I manage.",
                "I've been worse, {?PLAYER.GENDER}madam{?}sir{\\?}. I've been worse several times.",
            },
            ["Holding_3"] = new[]
            {
                "I've tightened this belt twice this week. There are no more holes in it.",
                "Empty, {?PLAYER.GENDER}madam{?}sir{\\?}. I dreamed of bread last night. Only bread. It was a fine dream.",
                "We're boiling things I'd rather not name. Food, soon, if you can manage it.",
                "It's hard to march on water and promises, {?PLAYER.GENDER}madam{?}sir{\\?}.",
            },
            ["Holding_4"] = new[]
            {
                "Low, {?PLAYER.GENDER}madam{?}sir{\\?}. I'd be lying if I said otherwise.",
                "I get up, I march, I lie down. Don't ask me for more than that today.",
                "It's quiet round the fires at night. I don't like it when it's quiet.",
                "I could do with a win, or a rest. Either would help.",
            },
            ["Fighting_0"] = new[]
            {
                "What fighting, {?PLAYER.GENDER}madam{?}sir{\\?}? I've fought lice and a tent pole so far.",
                "None yet. I keep wondering what I'll do when it comes.",
                "I've only fought in the practice yard, if that counts.",
                "I haven't been tried yet. Put me next to someone steady when the day comes.",
            },
            ["Fighting_1"] = new[]
            {
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?} and nobody down by my hand. I held my place, though. That's what they told me to do.",
                "I've been in it, {?PLAYER.GENDER}madam{?}sir{\\?}. {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}. Mostly I listened for orders and kept my head down.",
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?} so far, and nobody on the other side has cause to remember me yet.",
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, and not a man down. I'm not sure if I'm sorry about that.",
            },
            ["Fighting_2"] = new[]
            {
                "{KILLS} {?MANY_KILLS}men{?}man{\\?} down, in {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}. The first one I still see. They say that fades.",
                "I'm getting the feel of it. {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, {KILLS} {?MANY_KILLS}men{?}man{\\?} down. I've stopped closing my eyes.",
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?} now, {?PLAYER.GENDER}madam{?}sir{\\?}, and {KILLS} {?MANY_KILLS}men{?}man{\\?} down. I was sick after the first. I don't mind you knowing.",
                "It's faster than I thought it would be. {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, {KILLS} {?MANY_KILLS}men{?}man{\\?} down, and I couldn't tell you how half of it went.",
            },
            ["Fighting_3"] = new[]
            {
                "{KILLS} {?MANY_KILLS}men{?}man{\\?} down, {?PLAYER.GENDER}madam{?}sir{\\?}, in {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}. The new ones ask me how. I tell them to keep their heads.",
                "I've lost the taste for telling it. {BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}, {KILLS} {?MANY_KILLS}men{?}man{\\?} down. The tally can speak for me.",
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?}. {KILLS} {?MANY_KILLS}men{?}man{\\?} down. I'm good at this, {?PLAYER.GENDER}madam{?}sir{\\?}. I try not to think too hard about that.",
                "The others watch what I do now. {KILLS} {?MANY_KILLS}men{?}man{\\?} down will do that.",
            },
            ["Men_0"] = new[]
            {
                "There's a wager on who buys the first round after the next win, {?PLAYER.GENDER}madam{?}sir{\\?}. I said you would.",
                "All good. They're arguing over who stands nearest you in the next battle.",
                "They're laughing in their sleep, {?PLAYER.GENDER}madam{?}sir{\\?}. I've never heard such a happy camp.",
                "They say you're lucky. Soldiers will forgive anything in a lucky commander.",
            },
            ["Men_1"] = new[]
            {
                "Someone stole someone's spoon. That's the great matter of the day, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "They're steady. They complain, but they complain while working.",
                "Talk of pay, talk of home, talk of whose turn it is to dig. It's a camp, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "Nothing you'd lose sleep over. Dice, mostly, and who cheats at it.",
            },
            ["Men_2"] = new[]
            {
                "They go quiet when an officer walks by. You should know that, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "A few have been asking how far it is to the nearest border. I'd not call that idle curiosity.",
                "They're losing heart. Pay them, feed them or win them something.",
                "They still fight for you, {?PLAYER.GENDER}madam{?}sir{\\?}. They've just stopped singing about it.",
            },
            ["Men_3"] = new[]
            {
                "I heard two of them describe a roast goose for an hour. It was cruel to listen to.",
                "They're eyeing the pack animals, {?PLAYER.GENDER}madam{?}sir{\\?}. The animals have noticed.",
                "Food. It's the only word in camp. Find some and they'll love you again.",
                "They share what there is, which is nearly nothing. It won't hold for long.",
            },
            ["Meet_0"] = new[]
            {
                "I don't think we've met, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}. I haven't been in a fight yet.",
                "You're the commander. I mean, of course you are, {?PLAYER.GENDER}madam{?}sir{\\?}. I'm {NAME}. Still untried.",
                "I hoped you'd stop by, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}'s the name. I haven't fought for you yet.",
                "Forgive me, {?PLAYER.GENDER}madam{?}sir{\\?}, nobody has presented me. {NAME}, not yet tested under your banner.",
            },
            ["Meet_1"] = new[]
            {
                "You've had my service, {?PLAYER.GENDER}madam{?}sir{\\?}, but never my name. It's {NAME}.",
                "I've been in a fight for you, {?PLAYER.GENDER}madam{?}sir{\\?}, and now a talk. I'm {NAME}.",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. I've served your banner without a word between us. {NAME}, at your service.",
                "I wondered when we'd talk, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}. I have fought for you already.",
            },
            ["Meet_2"] = new[]
            {
                "All that fighting under your banner and we've never been introduced. {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "Let me introduce myself properly, {?PLAYER.GENDER}madam{?}sir{\\?}. {NAME}. The others can tell you the rest.",
                "{BATTLES} {?MANY_BATTLES}battles{?}battle{\\?} for you, {?PLAYER.GENDER}madam{?}sir{\\?}, and this is our first talk. I'm {NAME}.",
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. I'm {NAME}. I let my work do the greeting until now.",
            },
            ["MeetHome_0"] = new[]
            {
                "I come from the fields around {PLACE}.",
            },
            ["MeetHome_1"] = new[]
            {
                "I minded a flock by {PLACE} before I took orders.",
            },
            ["MeetHome_2"] = new[]
            {
                "I was a smith's apprentice in {PLACE}, and not the worst he had.",
            },
            ["MeetHome_3"] = new[]
            {
                "Nets and cold water at {PLACE}, that was my life.",
            },
            ["MeetHome_4"] = new[]
            {
                "I grew up to the sound of a millstone in {PLACE}.",
            },
            ["MeetHome_5"] = new[]
            {
                "I was a carter from {PLACE}, always on some road or other.",
            },
            ["MeetHome_6"] = new[]
            {
                "The woods at {PLACE} kept me fed.",
            },
            ["MeetHome_7"] = new[]
            {
                "I worked clay in {PLACE} before I took a soldier's pay.",
            },
            ["MeetHome_8"] = new[]
            {
                "I was a stable hand in {PLACE}. I still sleep best near straw.",
            },
            ["MeetHome_9"] = new[]
            {
                "I was a woodcutter from {PLACE}, hence the shoulders.",
            },
            ["MeetHome_10"] = new[]
            {
                "I scraped hides in {PLACE} for a living.",
            },
            ["MeetHome_11"] = new[]
            {
                "I built walls in {PLACE}, and some still stand.",
            },
            ["MeetHome_12"] = new[]
            {
                "I made the ale they drink in {PLACE}.",
            },
            ["MeetHome_13"] = new[]
            {
                "I was a caravan guard from {PLACE}, so I'm no stranger to trouble.",
            },
            ["MeetHome_14"] = new[]
            {
                "I came up from the gutters of {PLACE}.",
            },
            ["MeetHome_15"] = new[]
            {
                "I worked wood in {PLACE}. Doors, beams, a cradle or two.",
            },
            ["MeetWhy_0"] = new[]
            {
                "I heard you paid on time, so I signed on.",
            },
            ["MeetWhy_1"] = new[]
            {
                "A debt chased me out, and I ran in your direction.",
            },
            ["MeetWhy_2"] = new[]
            {
                "I followed my brother into this life.",
            },
            ["MeetWhy_3"] = new[]
            {
                "After the raiders came, my family had nothing left.",
            },
            ["MeetWhy_4"] = new[]
            {
                "I'd seen one place all my life and wanted to see the rest.",
            },
            ["MeetWhy_5"] = new[]
            {
                "An empty belly makes a quick recruit.",
            },
            ["MeetWhy_6"] = new[]
            {
                "I was given to service to settle what my family owed.",
            },
            ["MeetWhy_7"] = new[]
            {
                "There were hard words at home, and I didn't stay for the end of them.",
            },
            ["MeetWhy_8"] = new[]
            {
                "There's a piece of land I want, and this is how I'll buy it.",
            },
            ["MeetWhy_9"] = new[]
            {
                "I left nothing behind, so I travel light.",
            },
            ["MeetThanks_0"] = new[]
            {
                "That means more than you'd think, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "Kind of you, {?PLAYER.GENDER}madam{?}sir{\\?}. Was there something else?",
                "I'll tell the others you said so. They won't believe me.",
                "Then I'm glad we talked, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "I'd heard you were fair, {?PLAYER.GENDER}madam{?}sir{\\?}. Now I can say so myself.",
                "Good. I'd hate to have said all that to the wrong person.",
            },
            ["Greeting_6"] = new[]
            {
                "{?PLAYER.GENDER}Madam{?}Sir{\\?}. {NAME}. Forgive the noise. That's my stomach.",
                "{NAME}. If this is about supper, {?PLAYER.GENDER}madam{?}sir{\\?}, I'm listening.",
                "It's {NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. I'd stand up straighter if I'd eaten.",
                "{NAME}, {?PLAYER.GENDER}madam{?}sir{\\?}. We're all a bit short today. Short of food, short of temper.",
            },
            ["Arm_0"] = new[]
            {
                "They've put me on foot in the middle, where the old hands can grab my collar.",
                "I'm told the trick on foot is not to be the first to step back.",
                "I'll be walking into it, {?PLAYER.GENDER}madam{?}sir{\\?}. That gives you time to think. Too much time.",
                "We drill closing the gap until my legs shake.",
            },
            ["Arm_1"] = new[]
            {
                "I push, they push back. That's most of it, on foot.",
                "Somebody to my left always gets there first.",
                "I strike, they move. I'll learn.",
                "On foot you see the back of one helmet and the whites of one man's eyes.",
            },
            ["Arm_2"] = new[]
            {
                "Keep close to the one beside you and he keeps close to you. That's all I know.",
                "On foot, the one who still has his breath wins.",
                "The riders get the songs. We get the ground.",
                "When they charge, you plant your feet and lean. Everything after that is luck and noise.",
            },
            ["Arm_3"] = new[]
            {
                "They say to breathe out, then shoot. I mostly forget the breathing.",
                "I'm to stand behind the line and shoot over it. I only hope I don't hit the line.",
                "I've been working on my aim. The sergeant has stopped ducking.",
                "I count paces to everything now. That tree is eighty, I'd say.",
            },
            ["Arm_4"] = new[]
            {
                "I've put plenty of shots near people, {?PLAYER.GENDER}madam{?}sir{\\?}. Near.",
                "With everyone shooting at once, who's to say which shot was mine? Not me, sadly.",
                "I shoot too early. Everyone does, they tell me, when the ground starts to shake.",
                "The wind took most of mine. I'm blaming the wind.",
            },
            ["Arm_5"] = new[]
            {
                "From back there you see the whole field. Some days I'd rather not.",
                "Aim where he's going, never where he is. It took me a while.",
                "It's quiet work until they reach us. Then it's anything but.",
                "Give me a bit of high ground and a clear view, {?PLAYER.GENDER}madam{?}sir{\\?}, and I'll earn my pay.",
            },
            ["Arm_6"] = new[]
            {
                "I can ride all day. Riding at someone is a different matter, they say.",
                "We practice the charge every chance we get. Stopping is the hard part.",
                "I worry more about the horse than about me, if I'm honest.",
                "They tell me to keep my heels down and not to look at the ground.",
            },
            ["Arm_7"] = new[]
            {
                "I've ridden through them and touched nobody. My horse has knocked down more than I have.",
                "By the time I've turned the horse, the others have done the work.",
                "I come in too fast, {?PLAYER.GENDER}madam{?}sir{\\?}. The horse likes it. My aim doesn't.",
                "I stayed in the saddle. That counts for something.",
            },
            ["Arm_8"] = new[]
            {
                "The ground shakes and they know we're coming. Half the fight is won right there.",
                "My horse does half the work. I only point him.",
                "Give me flat, dry ground, {?PLAYER.GENDER}madam{?}sir{\\?}. Mud has killed more riders than any man has.",
                "You don't hear much at a gallop. Only hooves and your own breath.",
            },
            ["Arm_9"] = new[]
            {
                "I can ride and I can shoot. I've a little way to go on both together.",
                "My horse hates the practice butts. I think I grazed his ear once.",
                "They say we ride close, shoot and run. The running I have down.",
                "You shoot when all four hooves are off the ground. I'm still counting hooves.",
            },
            ["Arm_10"] = new[]
            {
                "I've chased men all over the field and only ever frightened them.",
                "I shoot well standing still. The horse has never once stood still.",
                "We kept them turning in circles. It was someone else who brought them down.",
                "I spend half the fight looking for room to turn.",
            },
            ["Arm_11"] = new[]
            {
                "Stay just out of reach and make them angry. Angry men open gaps.",
                "It all comes down to the horse. Mine keeps level, and I do the rest.",
                "The worst thing is trees, {?PLAYER.GENDER}madam{?}sir{\\?}. Give me open ground and nobody will touch us.",
                "I let the foot soldiers hold them still. Then I ride round the back.",
            },
            ["Camp_0"] = new[]
            {
                "The ones on foot feel it first, in the legs.",
                "I'd trade half my kit for a loaf, and I'd be lighter for it.",
                "You can't hold your ground when your knees are shaking from hunger.",
            },
            ["Camp_1"] = new[]
            {
                "We drag our feet, the ones who walk. You'll have seen it.",
                "My feet have had enough, and my heart's not far behind.",
                "When the foot soldiers stop complaining, {?PLAYER.GENDER}madam{?}sir{\\?}, that's when to worry.",
            },
            ["Camp_2"] = new[]
            {
                "The sergeant has us in step and half of us even like it.",
                "I've good men on both sides of me. That's all a foot soldier needs.",
                "I've found boots that fit. I'd fight the whole world for these boots.",
            },
            ["Camp_3"] = new[]
            {
                "I tried for a hare this morning. I missed, and I've thought of nothing else since.",
                "Hunger gets in your eyes. I squint at everything now.",
                "The archers were sent out to find game. We found a crow.",
            },
            ["Camp_4"] = new[]
            {
                "I can't keep my mind on a target these days.",
                "We archers keep to ourselves lately. Nobody has much to say.",
                "My aim goes when my heart isn't in it, and it isn't.",
            },
            ["Camp_5"] = new[]
            {
                "The archers have a contest going, mornings. I'm not last.",
                "My gear is clean and ready. You'd be surprised what a comfort that is.",
                "I'm sleeping well and my eye is sharp. That's all a shot needs.",
            },
            ["Camp_6"] = new[]
            {
                "The horses find grass, at least. I've started to envy them.",
                "Some of the others look at my horse in a way I don't like, {?PLAYER.GENDER}madam{?}sir{\\?}.",
                "A hungry rider sits badly, and the horse knows it.",
            },
            ["Camp_7"] = new[]
            {
                "I talk to the horse more than to the men, these days.",
                "I brush him down twice a day, just to have something that goes right.",
                "I've caught myself looking down the road, and I've a fast horse. I'm only being honest.",
            },
            ["Camp_8"] = new[]
            {
                "New shoes on the horse, dry straw, a bit of sun. It's a good life.",
                "He's eating well and kicking at the others. That's a happy horse.",
                "I had him out at a gallop this morning, for no reason at all.",
            },
            ["Camp_9"] = new[]
            {
                "We rode out to hunt and came back with a tired horse and nothing else.",
                "The horse gets grass. I get to watch him eat it.",
                "I shot at a bird from the saddle. The bird is well. I am not.",
            },
            ["Camp_10"] = new[]
            {
                "The horse feels it through my knees when I'm low, and then he won't run straight.",
                "We used to race each other, the riders. Nobody has asked in a while.",
                "I look after the horse and my gear, and I keep my mouth shut.",
            },
            ["Camp_11"] = new[]
            {
                "We raced this morning, and I hit the mark at a gallop. Ask anyone.",
                "A sound horse and a steady hand, {?PLAYER.GENDER}madam{?}sir{\\?}. I've both today.",
                "I could ride from here to the sea and shoot at gulls when I got there.",
            },
            ["Food_0"] = new[]
            {
                "They're counting sacks, too. It doesn't take long now.",
                "The cook is counting portions now. Nobody has said it out loud yet.",
                "We'll want to buy food soon, {?PLAYER.GENDER}madam{?}sir{\\?}. The cook told me so himself.",
            },
            ["Food_1"] = new[]
            {
                "The food fills you. Nobody asks it to do more than that.",
                "The cook says variety is for lords. The men say things about the cook.",
                "They'd like something new in the pot, {?PLAYER.GENDER}madam{?}sir{\\?}. Anything at all.",
            },
            ["Food_2"] = new[]
            {
                "They've even started praising the cook. He doesn't know where to look.",
                "I've heard no one complain about supper, and I've been listening.",
                "We eat better than some towns do, {?PLAYER.GENDER}madam{?}sir{\\?}. The men know who to thank.",
            },
            ["Food_3"] = new[]
            {
                "The food's decent, so they've had to find other things to complain about.",
                "They eat and they don't grumble about it. That's as good as praise.",
                "Nobody goes to bed hungry, {?PLAYER.GENDER}madam{?}sir{\\?}. It keeps tempers down.",
            },
            ["Mood_0"] = new[]
            {
                "There's been talk of slipping away at night.",
                "Nobody's joking about it. That's how I know it's bad.",
                "They've no patience left to be hungry with.",
            },
            ["Mood_1"] = new[]
            {
                "They grumble, but they're still at their posts.",
                "It's not turned ugly. I'd see to it before it does.",
                "Most of them think you have a plan. I said you did.",
            },
            ["Mood_2"] = new[]
            {
                "Still, they make jokes about it. Good men.",
                "Anyone else would have lost half of them by now. They're staying.",
                "They say they'd sooner go hungry with you than eat with another.",
            },
            ["World_0"] = new[]
            {
                "I thought there'd be more of it by now, if I'm honest.",
                "So far the world looks a lot like home with more mud.",
                "Not much of it so far. I can wait.",
            },
            ["World_1"] = new[]
            {
                "And I'm getting what I came for, a road at a time.",
                "Every road is new to me, and I'm glad of it.",
                "It's bigger than I thought, and we've only seen a corner.",
            },
            ["World_2"] = new[]
            {
                "You've kept your end of that, {?PLAYER.GENDER}madam{?}sir{\\?}. I've seen more than I can tell.",
                "We've covered a lot of ground, and I'd not give back a step.",
                "Nobody back home will believe the half of it.",
            },
            ["Travel_0"] = new[]
            {
                "Very little. We've hardly gone anywhere since I joined.",
                "A short stretch of road, and little else.",
                "Ask me again later. There's not much to tell yet.",
                "Next to nothing so far. I don't mind.",
            },
            ["Travel_1"] = new[]
            {
                "Enough to wear down a pair of boots.",
                "More than I expected to. I try to remember the names.",
                "Some good roads and some bad ones. Mostly bad ones.",
                "Some of the road I'd walk again, and some I wouldn't.",
            },
            ["Travel_2"] = new[]
            {
                "I've lost count of the roads. My feet haven't.",
                "I could draw you a map from memory, if I could draw.",
                "Half of Calradia, it feels like, and most of it in the rain.",
                "We never stay anywhere long, do we? I've come to like it.",
            },
            ["Travel_3"] = new[]
            {
                "I don't keep a tally. One day's road, then the next.",
                "I couldn't say. I've never had a head for maps.",
                "I look at the road in front of me, mostly.",
                "You'd know better than I would. You choose the road.",
            },
            ["Been_0"] = new[]
            {
                "{WHERE} is the one place I can name.",
                "I did see {WHERE}. That was something.",
                "There was {WHERE}. I remember that well enough.",
            },
            ["Been_1"] = new[]
            {
                "I remember {WHERE} best, but then they were the latest.",
                "The last few were {WHERE}.",
                "{WHERE}, to name the latest.",
            },
            ["HomeSeen_0"] = new[]
            {
                "I was back there with the company, you know. I kept my hood up.",
                "When we stopped there, an old neighbor asked if I was eating properly.",
                "It felt odd to see the old place with the company around me.",
                "It was strange to walk in there as a soldier, when we came by.",
            },
        };

        /// <summary>The localization id and English of the line this speaker uses; <paramref name="seed"/> is the same for a whole talk.</summary>
        public static (string Id, string English) Pick(string topic, int index, string first, int seed)
        {
            var key = topic + "_" + index;
            var more = More.TryGetValue(key, out var m) ? m : System.Array.Empty<string>();
            int n = Lines.Pick(more.Length + 1, seed, key);
            return n == 0 ? ("LS_Talk_" + key, first) : ("LS_Talk_" + key + "_" + n, more[n - 1]);
        }
    }
}
