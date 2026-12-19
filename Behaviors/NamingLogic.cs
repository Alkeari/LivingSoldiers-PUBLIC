using System;
using System.Collections.Generic;
using System.Linq;
using LivingSoldiers.Logic;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using SandBox.Conversation.MissionLogics;
using TaleWorlds.MountAndBlade;

namespace LivingSoldiers.Behaviors
{
    /// <summary>Gives each of the player's clan soldiers his record's name as he spawns, in every mission he spawns in.</summary>
    internal sealed class NamingLogic : MissionLogic
    {
        private readonly HashSet<int> _used = new HashSet<int>();
        public readonly Dictionary<Agent, SoldierRecord> Records = new Dictionary<Agent, SoldierRecord>();

        public static SoldierRecord? RecordOf(Agent? agent) =>
            agent != null && Mission.Current?.GetMissionBehavior<NamingLogic>() is { } l && l.Records.TryGetValue(agent, out var r) ? r : null;

        private bool _reconciled;

        public override void OnBehaviorInitialize()
        {
            // The map event fought here in person: its kills, deaths and wounds are counted by this logic, not again on the map.
            SoldierBehavior.FoughtInPerson = TaleWorlds.CampaignSystem.MapEvents.MapEvent.PlayerMapEvent;
        }

        // A soldier is spoken to where a companion is, so never in a fight: battle, deployment or any mission with a battle logic, land or sea.
        private bool Peaceful => Mission.Mode != MissionMode.Battle && Mission.Mode != MissionMode.Deployment && !Mission.IsFieldBattle
            && !Mission.MissionBehaviors.Any(b => b is IBattleEndLogic);

        public override bool IsThereAgentAction(Agent userAgent, Agent otherAgent) =>
            Settings.ModSettings.SoldierTalk && userAgent == Mission.MainAgent && Peaceful && Records.ContainsKey(otherAgent) && otherAgent.IsActive();

        public override void OnAgentInteraction(Agent userAgent, Agent agent, sbyte agentBoneIndex)
        {
            try
            {
                if (userAgent != Mission.MainAgent || !Peaceful || !Records.TryGetValue(agent, out var r)) return;
                var logic = Mission.GetMissionBehavior<MissionConversationLogic>();
                // The game's own handler may have opened this talk already. A second start makes the game save "conversation" as the mode to return to, and the player never leaves the camera.
                if (logic == null || Mission.Mode == MissionMode.Conversation || Campaign.Current.ConversationManager.IsConversationInProgress) return;
                TalkBehavior.Current = r;
                logic.StartConversation(agent, false);
            }
            catch (Exception ex) { Log.Error("Soldier talk", ex); }
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            try
            {
                if (agentState != AgentState.Killed && agentState != AgentState.Unconscious) return;
                // The map event may not exist yet when this logic initializes; a kill or wound counted here marks it fought in person.
                SoldierBehavior.FoughtInPerson ??= TaleWorlds.CampaignSystem.MapEvents.MapEvent.PlayerMapEvent;
                if (affectorAgent != null && affectorAgent != affectedAgent && Records.TryGetValue(affectorAgent, out var killer)
                    && affectedAgent.IsHuman && affectedAgent.Team != null && affectorAgent.Team != null && affectedAgent.Team.IsEnemyOf(affectorAgent.Team))
                    killer.Kills++;
                // A hero beside the player in the player's own battle counts toward the travels he tells of.
                if (affectorAgent != null && affectorAgent != affectedAgent && affectorAgent.Character is CharacterObject { HeroObject: { } hero }
                    && TaleWorlds.CampaignSystem.MapEvents.MapEvent.PlayerMapEvent != null && !Peaceful
                    && affectedAgent.IsHuman && affectedAgent.Team != null && affectorAgent.Team != null && affectedAgent.Team.IsEnemyOf(affectorAgent.Team))
                    ServiceBehavior.Kill(hero);
                if (!Records.TryGetValue(affectedAgent, out var r)) return;
                if (agentState == AgentState.Unconscious) r.Wounds++;
                else
                {
                    // The dead man's record goes, so the roster check later never drops a living one in his place.
                    SoldierBehavior.Current?.Book.Soldiers.Remove(r);
                    Fallen.Tell(r);
                    Records.Remove(affectedAgent);
                }
            }
            catch (Exception ex) { Log.Error("Counting a soldier's record", ex); }
        }

        private readonly Dictionary<IAgentOriginBase, SoldierRecord> _reserved = new Dictionary<IAgentOriginBase, SoldierRecord>();

        /// <summary>Picks the record an agent about to spawn will carry, so his body can follow it (a woman's record spawns a woman).</summary>
        public SoldierRecord? Reserve(BasicCharacterObject? character, IAgentOriginBase? origin)
        {
            var owner = SoldierBehavior.Current;
            if (!Settings.ModSettings.Names || owner == null || origin == null || !(character is CharacterObject ch) || ch.IsHero) return null;
            if (_reserved.TryGetValue(origin, out var had)) return had;
            var party = (origin.BattleCombatant as PartyBase)?.MobileParty;
            // Guards in a clan town or castle scene spawn with no party; they stand for its garrison.
            bool guard = false;
            // Only guards: townsfolk, traders and tavern people spawn with no party too, and a prison guard keeps his own name and talk.
            if (party == null && Settings.ModSettings.GarrisonTalk && Peaceful
                && (ch.Occupation is Occupation.Soldier or Occupation.Guard)
                && TaleWorlds.CampaignSystem.Settlements.Settlement.CurrentSettlement is { } here && here.OwnerClan == Clan.PlayerClan)
            {
                party = here.Town?.GarrisonParty;
                guard = true;
            }
            // A garrison party has no ActualClan; its town's owner decides whose men they are.
            if (party == null || (party.IsGarrison ? party.CurrentSettlement?.OwnerClan : party.ActualClan) != Clan.PlayerClan) return null;
            // Once per mission: casualties reach the roster during the fight, so a later check would rename the dead's replacements.
            if (!_reconciled) { owner.Reconcile(); _reconciled = true; }
            // In a talk opened from the party screen, the man standing there is the one the player picked.
            var men = owner.Book.For(party.StringId, ch.StringId).Where(x => !_used.Contains(x.Id)).ToList();
            var r = men.FirstOrDefault(x => x == TalkBehavior.Current) ?? men.FirstOrDefault();
            // A guard's troop may not be in the garrison roster; he then takes the record of any garrison man not yet standing, a foot soldier first, since guards carry spears.
            if (r == null && guard) r = owner.Book.Soldiers.Where(x => x.PartyId == party.StringId && !_used.Contains(x.Id))
                .OrderBy(x => CharacterObject.Find(x.TroopId) is { } t && (t.IsRanged || t.IsMounted)).FirstOrDefault();
            if (r == null) return null;
            _used.Add(r.Id);
            _reserved[origin] = r;
            return r;
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            try
            {
                if (!agent.IsHuman) return;
                if (!Peaceful && agent.Character is CharacterObject { HeroObject: { } hero }) BattleHeroes.Spawned(hero);
                var r = Reserve(agent.Character, agent.Origin);
                if (r == null) return;
                _reserved.Remove(agent.Origin);
                Records[agent] = r;
                AgentName.Set(agent, r.Name);
            }
            catch (Exception ex) { Log.Error("Naming a soldier", ex); }
        }
    }
}
