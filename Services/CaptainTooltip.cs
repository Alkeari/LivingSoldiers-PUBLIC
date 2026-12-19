using System;
using System.Collections.Generic;
using HarmonyLib;
using LivingSoldiers.Logic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.OrderOfBattle;

namespace LivingSoldiers.Services
{
    /// <summary>The order of battle's hero tooltip names what the hero fights as, from what he carries into this battle.</summary>
    internal static class CaptainTooltip
    {
        public static void Patch(Harmony harmony) =>
            harmony.Patch(AccessTools.Method(typeof(OrderOfBattleVM), "GetAgentTooltip"),
                postfix: new HarmonyMethod(typeof(CaptainTooltip), nameof(Postfix)));

        public static void Postfix(Agent agent, List<TooltipProperty> __result)
        {
            try
            {
                if (!Settings.ModSettings.HeroRoleTooltip || agent == null || __result == null || __result.Count == 0) return;
                bool mounted = agent.HasMount, ranged = agent.IsRangedCached;
                var name = mounted
                    ? (ranged ? new TextObject("{=LS_Type_HorseArcher}Horse Archer") : new TextObject("{=LS_Type_Cavalry}Cavalry"))
                    : (ranged ? new TextObject("{=LS_Type_Ranged}Ranged") : new TextObject("{=LS_Type_Infantry}Infantry"));
                __result.Insert(1, new TooltipProperty(UnitIcon.Markup(mounted, ranged) + " " + name, string.Empty, 0));
            }
            catch (Exception ex) { Log.Error("Captain tooltip", ex); }
        }
    }
}
