using System.Reflection;
using HarmonyLib;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace LivingSoldiers.Services
{
    /// <summary>Writes a name into the agent's own name field, which the kill feed and the nameplate both read.</summary>
    internal static class AgentName
    {
        private static readonly FieldInfo? Field = AccessTools.Field(typeof(Agent), "_name");

        public static void Set(Agent agent, string name)
        {
            if (Field != null && Field.FieldType == typeof(TextObject)) Field.SetValue(agent, new TextObject("{=!}" + name));
        }
    }
}
