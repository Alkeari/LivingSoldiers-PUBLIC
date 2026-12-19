using System;
using System.Linq;
using System.Runtime.CompilerServices;
using LivingSoldiers.Services;

namespace LivingSoldiers.Settings
{
    /// <summary>Reads a setting from MCM when it is loaded; otherwise, or if reading fails, the default answers.</summary>
    internal static class ModSettings
    {
        public const int DefaultKillsToPromote = 10;
        public const int DefaultBattlesToPromote = 5;
        public const int DefaultPromotionsPerBattle = 1;
        public const int DefaultExtraSlotsPerTier = 0;
        public const int DefaultFamilyRelation = -100;
        public const int DefaultAdoptAgeGap = 16;
        public const int DefaultClanRelatives = 6;
        public const int DefaultJoinBaseChance = 10;
        public const int DefaultJoinMaxChance = 60;
        public const int DefaultSkilledShare = 30;
        public const int DefaultSeekRenown = 300;
        public const int DefaultTownCenterChance = 50;
        public const int DefaultXpPerBattle = 600;
        public const int DefaultMenShown = 10;
        public const int DefaultWanderersMin = 1;
        public const int DefaultWanderersMax = 3;
        public const int DefaultVeteranBattles = 5;
        public const int DefaultRelationPerBattle = 1;
        public const int DefaultFemaleShare = 33;

        // Feature switches: each defaults on.
        public static bool Names => On(nameof(Names));
        public static bool TroopTooltip => On(nameof(TroopTooltip));
        public static bool HeroRoleTooltip => On(nameof(HeroRoleTooltip));
        public static bool SoldierTalk => On(nameof(SoldierTalk));
        public static bool Promotion => On(nameof(Promotion));
        public static bool Family => On(nameof(Family));
        public static bool ClanFamily => On(nameof(ClanFamily));
        public static bool JoinRequests => On(nameof(JoinRequests));
        public static bool SeekOut => On(nameof(SeekOut));
        public static bool Offers => On(nameof(Offers));
        public static bool Growth => On(nameof(Growth));
        public static bool MoreWanderers => On(nameof(MoreWanderers));
        public static bool FallenMessages => On(nameof(FallenMessages));
        public static bool SharedBattleRelation => On(nameof(SharedBattleRelation));
        public static bool KeepCaptured => On(nameof(KeepCaptured));
        public static bool GarrisonTalk => On(nameof(GarrisonTalk));
        public static bool Introductions => On(nameof(Introductions));
        public static bool ChooseSoldier => On(nameof(ChooseSoldier));
        public static bool UpdateNotice => On(nameof(UpdateNotice));
        public static bool SharedService => On(nameof(SharedService));
        public static bool MarrySoldiers => On(nameof(MarrySoldiers));

        public static int KillsToPromote => Read(nameof(KillsToPromote), DefaultKillsToPromote);
        public static int BattlesToPromote => Read(nameof(BattlesToPromote), DefaultBattlesToPromote);
        public static int PromotionsPerBattle => Read(nameof(PromotionsPerBattle), DefaultPromotionsPerBattle);
        public static int ExtraSlotsPerTier => Read(nameof(ExtraSlotsPerTier), DefaultExtraSlotsPerTier);
        public static int FamilyRelation => Read(nameof(FamilyRelation), DefaultFamilyRelation);
        public static int AdoptAgeGap => Read(nameof(AdoptAgeGap), DefaultAdoptAgeGap);
        public static int ClanRelatives => Read(nameof(ClanRelatives), DefaultClanRelatives);
        public static int JoinBaseChance => Read(nameof(JoinBaseChance), DefaultJoinBaseChance);
        public static int JoinMaxChance => Read(nameof(JoinMaxChance), DefaultJoinMaxChance);
        public static int SkilledShare => Read(nameof(SkilledShare), DefaultSkilledShare);
        public static int SeekRenown => Read(nameof(SeekRenown), DefaultSeekRenown);
        public static int TownCenterChance => Read(nameof(TownCenterChance), DefaultTownCenterChance);
        public static int XpPerBattle => Read(nameof(XpPerBattle), DefaultXpPerBattle);
        public static int MenShown => Read(nameof(MenShown), DefaultMenShown);
        public static int WanderersMin => Read(nameof(WanderersMin), DefaultWanderersMin);
        /// <summary>Never below the minimum, so a maximum set lower than it does not empty towns.</summary>
        public static int WanderersMax => Math.Max(WanderersMin, Read(nameof(WanderersMax), DefaultWanderersMax));
        public static int VeteranBattles => Read(nameof(VeteranBattles), DefaultVeteranBattles);
        public static int RelationPerBattle => Read(nameof(RelationPerBattle), DefaultRelationPerBattle);
        public static int FemaleShare => Read(nameof(FemaleShare), DefaultFemaleShare);
        /// <summary>The culture's own share, or the global one when the culture is not a main one or its setting is "Use global".</summary>
        public static int FemaleShareFor(string? cultureId) => Logic.FemaleShare.For(cultureId, n => Read(n, Logic.FemaleShare.UseGlobal), FemaleShare);

        private static bool? _mcm;

        private static bool McmLoaded => _mcm ??= AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name?.StartsWith("MCMv5", StringComparison.Ordinal) == true);

        private static bool On(string name) => Read(name, 1) != 0;

        private static int Read(string name, int fallback)
        {
            if (!McmLoaded) return Remembered(name, fallback);
            try
            {
                var v = ReadMcm(name, int.MinValue);
                if (v != int.MinValue) { lock (Last) Last[name] = v; return v; }
            }
            catch (TypeLoadException ex) { _mcm = false; Log.Error("Reading MCM settings", ex); }
            catch (System.IO.FileNotFoundException ex) { _mcm = false; Log.Error("Reading MCM settings", ex); }
            // A passing failure (MCM busy, another mod's error) keeps the player's last choice instead of turning a switched-off feature back on.
            catch (Exception ex) { Log.Error("Reading MCM setting " + name, ex); }
            return Remembered(name, fallback);
        }

        // MCM switched off mid-session by a load error still keeps every value the player had chosen.
        private static int Remembered(string name, int fallback)
        {
            lock (Last) return Last.TryGetValue(name, out var last) ? last : fallback;
        }

        private static readonly System.Collections.Generic.Dictionary<string, int> Last = new System.Collections.Generic.Dictionary<string, int>();

        // Its own method, and the only one naming an MCM type, so none is resolved unless MCM is present.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int ReadMcm(string name, int fallback)
        {
            var s = McmSettings.Instance;
            var value = s == null ? null : typeof(McmSettings).GetProperty(name)?.GetValue(s);
            return value switch
            {
                int i => i,
                bool b => b ? 1 : 0,
                _ => fallback,
            };
        }
    }
}
