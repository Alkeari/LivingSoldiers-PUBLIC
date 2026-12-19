using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Roster;

namespace LivingSoldiers.Services
{
    internal static class BattleHeroes
    {
        private static MapEvent? _event;
        private static readonly HashSet<Hero> Fought = new HashSet<Hero>();

        /// <summary>Remembers a hero who spawned in the player's battle.</summary>
        public static void Spawned(Hero hero)
        {
            var now = MapEvent.PlayerMapEvent;
            if (now == null) return;
            if (now != _event) { _event = now; Fought.Clear(); }
            Fought.Add(hero);
        }

        /// <summary>
        /// Every hero of a party who fought in a battle. The stored state tells one wounded before it; IsWounded reads a hero's health now,
        /// which is as low for one who won on his feet. Entering the battle again rebuilds Troops: the heroes it already wounded are left out,
        /// so they are added back, and one who left it badly hurt is stored as wounded, so having spawned in it counts too.
        /// </summary>
        public static List<Hero> Of(MapEventParty party, MapEvent battle) =>
            party.Troops.Where(t => t.State != RosterTroopState.Wounded || battle == _event && t.Troop?.HeroObject is { } h && Fought.Contains(h))
                .Select(t => t.Troop?.HeroObject)
                .Concat(party.WoundedInBattle.GetTroopRoster().Select(t => t.Character?.HeroObject))
                .OfType<Hero>().Distinct().ToList();
    }
}
