using System;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace LivingSoldiers.Logic
{
    public static class UpdateCheck
    {
        // The site names the file with its slug of the project name; tests/UpdateCheckTests.cs ties the two.
        public const string Url = "https://alkeari.com/updates/living-soldiers.json";

        // The newest version any line of the project's update file names, when it is newer than the running one.
        public static Version? NewerVersion(Version current, string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            JToken root;
            try
            {
                root = JToken.Parse(json);
            }
            catch (Exception)
            {
                return null;
            }

            var newest = (root["lines"] as JArray ?? new JArray())
                .Select(line => Parse(line?["version"]?.ToString()))
                .Where(version => version != null)
                .OrderByDescending(version => version)
                .FirstOrDefault();

            return newest != null && Normalize(newest) > Normalize(current) ? Normalize(newest) : null;
        }

        private static Version? Parse(string? text) =>
            Version.TryParse((text ?? "").TrimStart('v', 'V'), out var version) ? version : null;

        public static Version Normalize(Version version) =>
            new Version(version.Major, version.Minor, Math.Max(0, version.Build));
    }
}
