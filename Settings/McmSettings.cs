using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace LivingSoldiers.Settings
{
    /// <summary>The MCM screen. Only read through ModSettings, and only when MCM is loaded.</summary>
    internal sealed class McmSettings : AttributeGlobalSettings<McmSettings>
    {
        public override string Id => "LivingSoldiers";
        public override string DisplayName => "Living Soldiers";
        /// <summary>MCM joins this onto Configs\ModSettings\Global\, so stepping up one folder keeps the file in Configs\ModSettings\Living Soldiers\.</summary>
        public override string FolderName => @"..\Living Soldiers";
        public override string FormatType => "json2";

        [SettingPropertyBool("{=LS_S_Names}Soldier Names", Order = 1, RequireRestart = false,
            HintText = "{=LS_S_Names_H}Every soldier in your clan gets a name, a backstory and a record, shown in battle and the kill feed. Off: soldiers are nameless. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers")]
        public bool Names { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Female}Share of Female Soldiers", 0, 100, "0", Order = 2, RequireRestart = false,
            HintText = "{=LS_S_Female_H}Percent of newly named soldiers who are women, with women's names, bodies and voices. At 0 all are men. Default: 33.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers")]
        public int FemaleShare { get; set; } = ModSettings.DefaultFemaleShare;

        [SettingPropertyInteger("{=LS_S_FemEmpire}Female Share: Empire", -1, 100, "0", Order = 1, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareEmpire { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemSturgia}Female Share: Sturgia", -1, 100, "0", Order = 2, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareSturgia { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemAserai}Female Share: Aserai", -1, 100, "0", Order = 3, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareAserai { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemVlandia}Female Share: Vlandia", -1, 100, "0", Order = 4, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareVlandia { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemBattania}Female Share: Battania", -1, 100, "0", Order = 5, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareBattania { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemKhuzait}Female Share: Khuzait", -1, 100, "0", Order = 6, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareKhuzait { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyInteger("{=LS_S_FemNord}Female Share: Nord", -1, 100, "0", Order = 7, RequireRestart = false,
            HintText = "{=LS_S_FemCult_H}Percent of newly named soldiers of this culture who are women. At -1 the culture uses Share of Female Soldiers. Default: -1.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers/{=LS_G_FemCult}Female Share by Culture")]
        public int FemaleShareNord { get; set; } = LivingSoldiers.Logic.FemaleShare.UseGlobal;

        [SettingPropertyBool("{=LS_S_Fallen}Name Fallen Veterans", Order = 3, RequireRestart = false,
            HintText = "{=LS_S_Fallen_H}A message names a veteran who dies, with his battles and kills. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers")]
        public bool FallenMessages { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Veteran}Battles to Be a Veteran", 1, 50, "0", Order = 4, RequireRestart = false,
            HintText = "{=LS_S_Veteran_H}Battles a soldier needs before his death is named in a message. Default: 5.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers")]
        public int VeteranBattles { get; set; } = ModSettings.DefaultVeteranBattles;

        [SettingPropertyBool("{=LS_S_Captured}Captured Soldiers Keep Their Records", Order = 5, RequireRestart = false,
            HintText = "{=LS_S_Captured_H}A soldier taken prisoner gets his name and record back when he returns to your clan. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Soldiers}Soldiers")]
        public bool KeepCaptured { get; set; } = true;

        [SettingPropertyBool("{=LS_S_TroopTip}Troop Tooltip", Order = 6, RequireRestart = false,
            HintText = "{=LS_S_TroopTip_H}Hovering a troop on the party screen lists its named men. Default: on.")]
        [SettingPropertyGroup("{=LS_G_PartyScreen}Party Screen")]
        public bool TroopTooltip { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Shown}Men Shown per Troop", 1, 50, "0", Order = 7, RequireRestart = false,
            HintText = "{=LS_S_Shown_H}How many named men a troop tooltip lists, most seasoned first. Default: 10.")]
        [SettingPropertyGroup("{=LS_G_PartyScreen}Party Screen")]
        public int MenShown { get; set; } = ModSettings.DefaultMenShown;

        [SettingPropertyBool("{=LS_S_RoleTip}Hero Role Tooltip", Order = 8, RequireRestart = false,
            HintText = "{=LS_S_RoleTip_H}Hovering a hero in the order of battle shows whether he fights as infantry, ranged, cavalry or horse archer. Default: on.")]
        [SettingPropertyGroup("{=LS_G_PartyScreen}Party Screen")]
        public bool HeroRoleTooltip { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Talk}Talk to Soldiers", Order = 9, RequireRestart = false,
            HintText = "{=LS_S_Talk_H}Talk to your soldiers from the party screen and in peaceful scenes. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Talk}Talk")]
        public bool SoldierTalk { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Garrison}Talk to Garrison Soldiers", Order = 10, RequireRestart = false,
            HintText = "{=LS_S_Garrison_H}Talk to the garrison soldiers you meet in your clan's towns and castles. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Talk}Talk")]
        public bool GarrisonTalk { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Meet}Soldiers Introduce Themselves", Order = 34, RequireRestart = false,
            HintText = "{=LS_S_Meet_H}A soldier introduces himself the first time you talk to him. Off: he greets you as if you had met. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Talk}Talk")]
        public bool Introductions { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Pick}Choose Which Soldier to Talk To", Order = 35, RequireRestart = false,
            HintText = "{=LS_S_Pick_H}The Talk button on the party screen asks which soldier of the troop you want. Off: each press talks to the next one. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Talk}Talk")]
        public bool ChooseSoldier { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Travels}Ask About Travels Together", Order = 37, RequireRestart = false,
            HintText = "{=LS_S_Travels_H}You can ask a companion, or a lord or lady who fought beside you, about your travels together. They tell how many battles they fought with you and how many foes they brought down. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Talk}Talk")]
        public bool SharedService { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Promote}Promotion to Companion", Order = 11, RequireRestart = false,
            HintText = "{=LS_S_Promote_H}After a battle you are asked whether a soldier who earned it becomes a companion. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Promotion}Promotion")]
        public bool Promotion { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Marry}Marry Promoted Soldiers", Order = 38, RequireRestart = false,
            HintText = "{=LS_S_Marry_H}A soldier you made a companion can be courted and married through the game's own courtship talk, as a lord or lady can. Same-sex or multiple marriage needs a mod that allows it. Off: they cannot marry. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Promotion}Promotion")]
        public bool MarrySoldiers { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Kills}Kills to Become a Companion", 1, 100, "0", Order = 12, RequireRestart = false,
            HintText = "{=LS_S_Kills_H}Kills a soldier needs before you are asked to make him a companion. Default: 10.")]
        [SettingPropertyGroup("{=LS_G_Promotion}Promotion")]
        public int KillsToPromote { get; set; } = ModSettings.DefaultKillsToPromote;

        [SettingPropertyInteger("{=LS_S_Battles}Battles to Become a Companion", 1, 50, "0", Order = 13, RequireRestart = false,
            HintText = "{=LS_S_Battles_H}Battles a soldier needs before you are asked to make him a companion. Default: 5.")]
        [SettingPropertyGroup("{=LS_G_Promotion}Promotion")]
        public int BattlesToPromote { get; set; } = ModSettings.DefaultBattlesToPromote;

        [SettingPropertyInteger("{=LS_S_PerBattle}Soldiers Asked About per Battle", 0, 5, "0", Order = 14, RequireRestart = false,
            HintText = "{=LS_S_PerBattle_H}Most soldiers you are asked about after one battle. At 0 none are asked. Default: 1.")]
        [SettingPropertyGroup("{=LS_G_Promotion}Promotion")]
        public int PromotionsPerBattle { get; set; } = ModSettings.DefaultPromotionsPerBattle;

        [SettingPropertyInteger("{=LS_S_Slots}Extra Companion Slots Per Clan Tier", 0, 5, "0", Order = 15, RequireRestart = false,
            HintText = "{=LS_S_Slots_H}Adds this many companion slots for each clan tier. At 0 the limit is the game's own. Default: 0.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int ExtraSlotsPerTier { get; set; } = ModSettings.DefaultExtraSlotsPerTier;

        [SettingPropertyBool("{=LS_S_Shared}Relation From Shared Battles", Order = 16, RequireRestart = false,
            HintText = "{=LS_S_Shared_H}Companions who fight a battle beside you gain relation with you. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public bool SharedBattleRelation { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_RelBattle}Relation per Shared Battle", 1, 10, "0", Order = 17, RequireRestart = false,
            HintText = "{=LS_S_RelBattle_H}Relation a companion gains for each battle fought beside you. Default: 1.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int RelationPerBattle { get; set; } = ModSettings.DefaultRelationPerBattle;

        [SettingPropertyBool("{=LS_S_Family}Family and Clans", Order = 18, RequireRestart = false,
            HintText = "{=LS_S_Family_H}Adopt a companion, take one as a sibling or have one found a clan in your kingdom. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public bool Family { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Relation}Relation to Adopt or Found a Clan", -100, 100, "0", Order = 19, RequireRestart = false,
            HintText = "{=LS_S_Relation_H}Relation with you a companion needs before you can adopt them, take them as a sibling or have them found a clan. At -100 there is no need. Default: -100.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int FamilyRelation { get; set; } = ModSettings.DefaultFamilyRelation;

        [SettingPropertyInteger("{=LS_S_AgeGap}Age Gap to Adopt", 0, 40, "0", Order = 20, RequireRestart = false,
            HintText = "{=LS_S_AgeGap_H}How many years older than a companion you must be to adopt them. Default: 16.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int AdoptAgeGap { get; set; } = ModSettings.DefaultAdoptAgeGap;

        [SettingPropertyBool("{=LS_S_ClanFam}Relatives Join a New Clan", Order = 21, RequireRestart = false,
            HintText = "{=LS_S_ClanFam_H}A companion who founds a clan brings family into it: parents, brothers, sisters, uncles, aunts and cousins. A spouse and children in your clan go too. A clan founded earlier whose leader is alone gets them within a day. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public bool ClanFamily { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_ClanRel}Relatives in a New Clan", 1, 10, "0", Order = 22, RequireRestart = false,
            HintText = "{=LS_S_ClanRel_H}How many relatives a companion brings into the clan they found. Parents come first. Default: 6.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int ClanRelatives { get; set; } = ModSettings.DefaultClanRelatives;

        [SettingPropertyBool("{=LS_S_Offers}Gold Offers", Order = 23, RequireRestart = false,
            HintText = "{=LS_S_Offers_H}Offer gold to companions and wanderers as with lords. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public bool Offers { get; set; } = true;

        [SettingPropertyBool("{=LS_S_Growth}Skill Growth From Battles", Order = 24, RequireRestart = false,
            HintText = "{=LS_S_Growth_H}Every hero who fights a battle gains skill from it. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public bool Growth { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_Xp}Skill Experience per Battle", 0, 3000, "0", Order = 25, RequireRestart = false,
            HintText = "{=LS_S_Xp_H}Experience a hero gains after a battle, shared over their three best combat skills. Default: 600.")]
        [SettingPropertyGroup("{=LS_G_Companions}Companions")]
        public int XpPerBattle { get; set; } = ModSettings.DefaultXpPerBattle;

        [SettingPropertyBool("{=LS_S_More}More Wanderers", Order = 26, RequireRestart = false,
            HintText = "{=LS_S_More_H}Keeps towns between the fewest and most wanderers below. Off: the game's own number. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public bool MoreWanderers { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_WMin}Fewest Wanderers per Town", 0, 5, "0", Order = 27, RequireRestart = false,
            HintText = "{=LS_S_WMin_H}Unhired wanderers a town holds at least when you arrive. Default: 1.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int WanderersMin { get; set; } = ModSettings.DefaultWanderersMin;

        [SettingPropertyInteger("{=LS_S_WMax}Most Wanderers per Town", 0, 5, "0", Order = 28, RequireRestart = false,
            HintText = "{=LS_S_WMax_H}This mod adds wanderers to a town only while it holds fewer than this. Never below the fewest. Default: 3.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int WanderersMax { get; set; } = ModSettings.DefaultWanderersMax;

        [SettingPropertyInteger("{=LS_S_Center}Chance a Wanderer Waits in the Town Center", 0, 100, "0", Order = 29, RequireRestart = false,
            HintText = "{=LS_S_Center_H}Daily chance in percent that an unhired wanderer waits in the town center, not the tavern. At 0 all stay in the tavern. Default: 50.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int TownCenterChance { get; set; } = ModSettings.DefaultTownCenterChance;

        [SettingPropertyBool("{=LS_S_Join}Wanderers Ask to Join", Order = 30, RequireRestart = false,
            HintText = "{=LS_S_Join_H}Wanderers ask to join you for free while you have a companion slot and room in your party. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public bool JoinRequests { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_JoinBase}Chance a Wanderer Asks to Join", 0, 100, "0", Order = 31, RequireRestart = false,
            HintText = "{=LS_S_JoinBase_H}Daily chance in percent that a wanderer asks to join, before renown. One you have not met asks after his story. Default: 10.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int JoinBaseChance { get; set; } = ModSettings.DefaultJoinBaseChance;

        [SettingPropertyInteger("{=LS_S_JoinMax}Highest Chance a Wanderer Asks to Join", 0, 100, "0", Order = 32, RequireRestart = false,
            HintText = "{=LS_S_JoinMax_H}The chance never goes above this, however much renown you have. Each 100 renown adds 1. Default: 60.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int JoinMaxChance { get; set; } = ModSettings.DefaultJoinMaxChance;

        [SettingPropertyInteger("{=LS_S_Skilled}Share of Wanderers Who Never Join Free", 0, 100, "0", Order = 33, RequireRestart = false,
            HintText = "{=LS_S_Skilled_H}The most skilled wanderers, this percent of them, always cost their price. The rest can ask to join for free. Default: 30.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int SkilledShare { get; set; } = ModSettings.DefaultSkilledShare;

        [SettingPropertyBool("{=LS_S_Seek}Wanderers Seek You Out", Order = 34, RequireRestart = false,
            HintText = "{=LS_S_Seek_H}At high renown, a wanderer in a town you enter asks to speak with you. Default: on.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public bool SeekOut { get; set; } = true;

        [SettingPropertyInteger("{=LS_S_SeekRenown}Renown for Wanderers to Seek You Out", 0, 5000, "0", Order = 35, RequireRestart = false,
            HintText = "{=LS_S_SeekRenown_H}Clan renown you need before wanderers seek you out. Default: 300.")]
        [SettingPropertyGroup("{=LS_G_Wanderers}Wanderers")]
        public int SeekRenown { get; set; } = ModSettings.DefaultSeekRenown;

        [SettingPropertyBool("{=LS_S_Update}Update Notice", Order = 36, RequireRestart = false,
            HintText = "{=LS_S_Update_H}Once per game start, asks alkeari.com which version of Living Soldiers is newest and shows a message when a newer one is out. Sends nothing about you or your game. Default: on.")]
        [SettingPropertyGroup("{=LS_S_Update}Update Notice")]
        public bool UpdateNotice { get; set; } = true;
    }
}
