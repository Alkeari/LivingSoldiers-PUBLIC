using LivingSoldiers.Logic;
using TaleWorlds.Localization;

namespace LivingSoldiers.Services
{
    /// <summary>Renders a saved backstory in the player's language.</summary>
    internal static class StoryText
    {
        /// <summary>The home is saved as the settlement's id so its name follows the player's language; a save holding the name itself shows it as it is. Kept as a TextObject, since Russian and Polish decline the name by tags ToString() drops.</summary>
        public static TextObject PlaceName(string place) =>
            (place.Length == 0 ? null : TaleWorlds.CampaignSystem.Settlements.Settlement.Find(place)?.Name) ?? new TextObject(place);

        public static string Render(string stored)
        {
            if (!Backstory.TryParse(stored, out var trade, out var reason, out var place)) return "";
            var t = new TextObject(place.Length == 0
                ? "{=LS_Story_NoPlace}A former {TRADE} who {REASON}."
                : "{=LS_Story}A former {TRADE} from {PLACE} who {REASON}.");
            t.SetTextVariable("TRADE", new TextObject("{=LS_Trade_" + trade + "}" + Backstory.Trades[trade]));
            t.SetTextVariable("REASON", new TextObject("{=LS_Reason_" + reason + "}" + Backstory.Reasons[reason]));
            t.SetTextVariable("PLACE", PlaceName(place));
            return t.ToString();
        }
    }
}
