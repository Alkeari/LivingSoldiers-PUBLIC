using System;
using System.Linq;
using LivingSoldiers.Services;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;

namespace LivingSoldiers.Behaviors
{
    /// <summary>
    /// After every field battle, each hero who fought in it (companions, lords, ladies, wanderers) gains skill xp in the skills he already uses most.
    /// The amount is below what the player earns fighting in person, so the player still grows faster.
    /// </summary>
    internal sealed class GrowthBehavior : CampaignBehaviorBase
    {
        /// <summary>Xp per battle, split across the hero's three highest combat skills.</summary>
        private const float MinLearningRate = 0.25f;

        public override void RegisterEvents() => CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);

        public override void SyncData(IDataStore dataStore) { }

        // Read when used, never in a static initializer: Mono runs those as the behavior is made, before the campaign creates its skills.
        private static SkillObject[] Combat => new[]
        {
            DefaultSkills.OneHanded, DefaultSkills.TwoHanded, DefaultSkills.Polearm, DefaultSkills.Bow, DefaultSkills.Crossbow,
            DefaultSkills.Throwing, DefaultSkills.Riding, DefaultSkills.Athletics, DefaultSkills.Tactics, DefaultSkills.Leadership
        };

        private static void OnMapEventEnded(MapEvent mapEvent)
        {
            try
            {
                if (!Settings.ModSettings.Growth || mapEvent == null || !mapEvent.IsFieldBattle && !mapEvent.IsSiegeAssault && !mapEvent.IsSallyOut) return;
                // The battle's own rosters, not the parties': a defeated lord is already a prisoner, out of his party, when the event ends.
                foreach (var party in mapEvent.AttackerSide.Parties.Concat(mapEvent.DefenderSide.Parties).ToList())
                    foreach (var h in BattleHeroes.Of(party, mapEvent))
                    {
                        if (h == Hero.MainHero || !h.IsAlive || h.HeroDeveloper == null) continue;
                        foreach (var skill in Combat.OrderByDescending(h.GetSkillValue).Take(3))
                            // The learning rate falls to near 0 at a hero's learning limit, where a lord's best skills sit; a floor keeps him growing, slower than the player.
                            h.HeroDeveloper.AddSkillXp(skill, Settings.ModSettings.XpPerBattle / 3f * Math.Max(h.HeroDeveloper.GetFocusFactor(skill), MinLearningRate), false, false);
                    }
            }
            catch (Exception ex) { Log.Error("Hero growth", ex); }
        }
    }
}
