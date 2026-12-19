using System;
using LivingSoldiers.Logic;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace LivingSoldiers.Services
{
    /// <summary>Names a veteran who dies, so a man who served long is not lost without a word.</summary>
    internal static class Fallen
    {
        public static void Tell(SoldierRecord r)
        {
            try
            {
                if (!Settings.ModSettings.Names || !Settings.ModSettings.FallenMessages || r.Battles < Settings.ModSettings.VeteranBattles) return;
                var t = new TextObject("{=LS_Fallen}{NAME} has fallen, after {BATTLES} battles and {KILLS} kills under your banner.");
                t.SetTextVariable("NAME", r.Name);
                t.SetTextVariable("BATTLES", r.Battles);
                t.SetTextVariable("KILLS", r.Kills);
                InformationManager.DisplayMessage(new InformationMessage(t.ToString(), new Color(0.85f, 0.75f, 0.55f)));
            }
            catch (Exception ex) { Log.Error("Fallen message", ex); }
        }
    }
}
