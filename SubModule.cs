using System;
using HarmonyLib;
using LivingSoldiers.Behaviors;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace LivingSoldiers
{
    public class SubModule : MBSubModuleBase
    {
        private readonly Harmony _harmony = new Harmony("LivingSoldiers");
        private readonly UpdateNoticeService _updateNotice = new UpdateNoticeService(typeof(SubModule).Assembly.GetName().Version ?? new Version(1, 0, 0));

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            Log.Info("Living Soldiers " + typeof(SubModule).Assembly.GetName().Version + " loaded");
            MoveOldSettings();
            Logic.SoldierRecord.KillsNeeded = () => Settings.ModSettings.KillsToPromote;
            Logic.SoldierRecord.BattlesNeeded = () => Settings.ModSettings.BattlesToPromote;
        }

        private bool _patched;

        /// <summary>Patches once the first game is set up: patching at module load runs a target's static constructor early under Mono (Proton), before GameTexts exists.</summary>
        public override void OnGameInitializationFinished(Game game)
        {
            base.OnGameInitializationFinished(game);
            if (_patched) return;
            _patched = true;
            Try("Party tooltip", () => PartyTooltip.Patch(_harmony));
            Try("Party talk", () => PartyTalk.Patch(_harmony));
            Try("Wanderer location", () => WandererPatches.Patch(_harmony));
            Try("Companion slots", () => SlotPatch.Patch(_harmony));
            Try("Gift value", () => GiftPatch.Patch(_harmony));
            Try("Captain tooltip", () => CaptainTooltip.Patch(_harmony));
            Try("Women soldiers", () => GenderPatch.Patch(_harmony));
            Try("Marrying soldiers", () => MarriagePatch.Patch(_harmony));
        }

        private static void Try(string what, Action a) { try { a(); } catch (Exception ex) { Log.Error(what, ex); } }

        /// <summary>Settings of earlier versions sat in ModSettings\Global\LivingSoldiers; move them once so none are lost.</summary>
        private static void MoveOldSettings() => Try("Moving old settings", () =>
        {
            var root = System.IO.Path.Combine(Log.ConfigsFolder(), "ModSettings");
            var from = System.IO.Path.Combine(root, "Global", "LivingSoldiers");
            var to = System.IO.Path.Combine(root, "Living Soldiers");
            if (!System.IO.Directory.Exists(from)) return;
            System.IO.Directory.CreateDirectory(to);
            foreach (var f in System.IO.Directory.GetFiles(from))
            {
                var dest = System.IO.Path.Combine(to, System.IO.Path.GetFileName(f));
                if (!System.IO.File.Exists(dest)) System.IO.File.Move(f, dest);
            }
            if (System.IO.Directory.GetFileSystemEntries(from).Length == 0) System.IO.Directory.Delete(from);
        });

        private bool _menuReached;

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            _menuReached = true;
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            if (_menuReached)
            {
                // a tick later than the menu callback, so MCM has loaded the player's choice whatever the load order
                _menuReached = false;
                if (Settings.ModSettings.UpdateNotice) _updateNotice.Start();
            }
            _updateNotice.ShowIfReady();
            JoinBehavior.SeekWhenFree();
        }

        protected override void OnGameStart(Game game, IGameStarter starter)
        {
            base.OnGameStart(game, starter);
            if (game.GameType is Campaign && starter is CampaignGameStarter cs)
                { cs.AddBehavior(new SoldierBehavior()); cs.AddBehavior(new TalkBehavior()); cs.AddBehavior(new PromotionBehavior()); cs.AddBehavior(new FamilyBehavior()); cs.AddBehavior(new JoinBehavior()); cs.AddBehavior(new OfferBehavior()); cs.AddBehavior(new GrowthBehavior()); cs.AddBehavior(new WandererBehavior()); cs.AddBehavior(new DeedBehavior()); cs.AddBehavior(new ServiceBehavior()); }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            Try("Mission behaviors", () => AddMissionBehaviors(mission));
        }

        private static void AddMissionBehaviors(Mission mission)
        {
            if (SoldierBehavior.Current == null || Campaign.Current == null) return;
            mission.AddMissionBehavior(new NamingLogic());
        }
    }
}
