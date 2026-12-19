using System.Collections.Generic;
using System;
using System.Collections;
using System.Linq;
using HarmonyLib;
using LivingSoldiers.Behaviors;
using LivingSoldiers.Logic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;

namespace LivingSoldiers.Services
{
    /// <summary>Adds the named men of a troop to the party screen's own troop tooltip: no new menu, nothing covered.</summary>
    internal static class PartyTooltip
    {
        public static void Patch(Harmony harmony)
        {
            var type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.ViewModelCollection.CampaignUIHelper");
            var method = type == null ? null : AccessTools.Method(type, "GetTroopXPTooltip", new[] { typeof(TroopRosterElement) });
            if (method != null && typeof(IList).IsAssignableFrom(method.ReturnType))
                harmony.Patch(method, postfix: new HarmonyMethod(typeof(PartyTooltip), nameof(Postfix)));
        }

        private static string Record(SoldierRecord r)
        {
            var t = new TaleWorlds.Localization.TextObject("{=LS_Record}Kills {KILLS}, battles {BATTLES}, wounds {WOUNDS}.");
            t.SetTextVariable("KILLS", r.Kills);
            t.SetTextVariable("BATTLES", r.Battles);
            t.SetTextVariable("WOUNDS", r.Wounds);
            return t.ToString();
        }

        public static void Postfix(TroopRosterElement troop, object __result)
        {
            try
            {
                if (!Settings.ModSettings.Names || !Settings.ModSettings.TroopTooltip) return;
                var owner = SoldierBehavior.Current;
                var ch = troop.Character;
                if (!(__result is IList list) || owner == null || ch == null || ch.IsHero || MobileParty.MainParty == null) return;
                owner.Reconcile();
                string icon = UnitIcon.Markup(ch.IsMounted, ch.IsRanged);
                // The row does not say which side it is on, so both parties on the screen are read; only player clan parties have records.
                var ids = new List<string> { MobileParty.MainParty.StringId };
                var left = (TaleWorlds.Core.Game.Current?.GameStateManager?.ActiveState as TaleWorlds.CampaignSystem.GameState.PartyState)?.PartyScreenLogic?.LeftOwnerParty?.MobileParty;
                if (left != null && left != MobileParty.MainParty) ids.Add(left.StringId);
                // A large troop would draw a tooltip taller than the screen, so only the most seasoned men are listed.
                var men = ids.SelectMany(id => owner.Book.For(id, ch.StringId)).OrderByDescending(RecordBook.Seasoning).ToList();
                int maxShown = Settings.ModSettings.MenShown;
                foreach (var r in men.Take(maxShown))
                    Tooltip.Add(list, icon + " " + r.Name, StoryText.Render(r.Backstory) + " " + Record(r));
                if (men.Count > maxShown)
                {
                    var more = new TaleWorlds.Localization.TextObject("{=LS_Record_More}And {COUNT} more.");
                    more.SetTextVariable("COUNT", men.Count - maxShown);
                    Tooltip.Add(list, more.ToString(), "");
                }
            }
            catch (Exception ex) { Log.Error("Party tooltip", ex); }
        }
    }

    /// <summary>TooltipProperty's namespace moved between versions, so it is found by name and built through its (string, string, int) constructor.</summary>
    internal static class Tooltip
    {
        private static Type? _type;
        private static bool _searched;

        public static void Add(IList list, string name, string value)
        {
            if (!_searched)
            {
                _searched = true;
                _type = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => { try { return a.GetType("TaleWorlds.Core.ViewModelCollection.Information.TooltipProperty", false); } catch (Exception) { return null; } })
                    .FirstOrDefault(t => t != null);
            }
            var ctor = _type?.GetConstructors().Where(c =>
            {
                var ps = c.GetParameters();
                return ps.Length >= 3 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(string) && ps[2].ParameterType == typeof(int)
                    && ps.Skip(3).All(p => p.IsOptional);
            }).OrderBy(c => c.GetParameters().Length).FirstOrDefault();
            if (ctor == null) return;
            var args = new object[ctor.GetParameters().Length];
            args[0] = name; args[1] = value; args[2] = 0;
            for (int i = 3; i < args.Length; i++) args[i] = Type.Missing;
            list.Add(ctor.Invoke(System.Reflection.BindingFlags.OptionalParamBinding, null, args, null));
        }
    }
}
