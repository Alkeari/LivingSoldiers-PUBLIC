using System;
using System.Collections.Generic;

namespace LivingSoldiers.Logic
{
    public enum KinRole { Father, Mother, Sibling, Uncle, Cousin }

    /// <summary>Who comes along when a companion founds a clan, with ages that fit the founder's.</summary>
    public static class Kin
    {
        // Parents and one of each other kind come first, so a small family still has the closest relatives.
        private static readonly KinRole[] Order =
        {
            KinRole.Father, KinRole.Mother, KinRole.Sibling, KinRole.Sibling, KinRole.Uncle, KinRole.Cousin,
            KinRole.Sibling, KinRole.Cousin, KinRole.Uncle, KinRole.Cousin,
        };

        public const int Max = 10;

        /// <summary>
        /// The first <paramref name="count"/> relatives. A parent or uncle is 22 to 30 years older than the founder; a sibling or cousin is
        /// of age and at most 4 years older, so every parent is at least 18 years older than any child.
        /// </summary>
        public static List<(KinRole Role, bool Female, int Age)> Plan(int founderAge, int count, int adult, Random rng)
        {
            var list = new List<(KinRole, bool, int)>();
            for (int i = 0; i < Math.Min(count, Max); i++)
            {
                var role = Order[i];
                bool elder = role is KinRole.Father or KinRole.Mother or KinRole.Uncle;
                int age = elder ? founderAge + rng.Next(22, 31) : Math.Max(adult, founderAge + rng.Next(-8, 5));
                list.Add((role, role == KinRole.Mother || (role != KinRole.Father && rng.Next(2) == 0), age));
            }
            return list;
        }
    }
}
