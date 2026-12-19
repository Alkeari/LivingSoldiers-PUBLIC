namespace LivingSoldiers.Logic
{
    /// <summary>The game's own troop type icon as rich text. Never a text tag.</summary>
    public static class UnitIcon
    {
        public static string Markup(bool mounted, bool ranged)
        {
            string name = mounted ? (ranged ? "horse_archer" : "cavalry") : (ranged ? "bow" : "infantry");
            return "<img src=\"General\\TroopTypeIcons\\icon_troop_type_" + name + "\" extend=\"6\"/>";
        }
    }
}
