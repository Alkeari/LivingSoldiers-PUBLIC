using System;
using HarmonyLib;
using LivingSoldiers.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace LivingSoldiers.Services
{
    /// <summary>Spawns a soldier whose record is a woman's as a woman, body and voice, though vanilla troops are men.</summary>
    internal static class GenderPatch
    {
        public static void Patch(Harmony harmony) =>
            harmony.Patch(AccessTools.Method(typeof(Mission), nameof(Mission.SpawnAgent)), prefix: new HarmonyMethod(typeof(GenderPatch), nameof(Prefix)));

        public static void Prefix(AgentBuildData agentBuildData)
        {
            try
            {
                if (agentBuildData == null || !(agentBuildData.AgentCharacter is CharacterObject ch) || ch.IsHero || ch.IsFemale) return;
                var logic = Mission.Current?.GetMissionBehavior<NamingLogic>();
                var r = logic?.Reserve(ch, agentBuildData.AgentOrigin);
                if (r == null || !r.Female) return;
                agentBuildData.IsFemale(true).BodyProperties(Body(ch, agentBuildData.AgentOverridenSpawnEquipment ?? ch.Equipment, r.Id));
            }
            catch (Exception ex) { Log.Error("Spawning a woman soldier", ex); }
        }

        /// <summary>A woman's body for a troop, always the same one for the same record.</summary>
        public static BodyProperties Body(CharacterObject troop, Equipment? equipment, int recordId)
        {
            int seed = recordId * 7919;
            // A woman of the same culture gives the face and hair range; the troop's own range is a man's.
            var woman = troop.Culture?.Townswoman;
            // Asked of her and not of the face generator: mods that add body sliders (Character Reload) fill theirs in
            // GetBodyProperties, and an unfilled head slider is its smallest size.
            if (woman != null && woman.IsFemale && woman.Race == troop.Race) return woman.GetBodyProperties(equipment, seed);
            var range = woman?.BodyPropertyRange ?? troop.BodyPropertyRange;
            return BodyProperties.GetRandomBodyProperties(troop.Race, true, range.BodyPropertyMin, range.BodyPropertyMax,
                (int)(equipment?.HairCoverType ?? ArmorComponent.HairCoverTypes.None), seed, range.HairTags, "", range.TattooTags);
        }
    }
}
