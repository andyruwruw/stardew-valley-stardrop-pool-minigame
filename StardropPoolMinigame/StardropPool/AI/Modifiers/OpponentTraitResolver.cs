using StardropPool.Data;
using StardropPool.Enums;

namespace StardropPool.AI.Modifiers
{
    /// <summary>
    /// Works out how an opponent plays this game, from their profile, the difficulty and the farmer's record.
    /// </summary>
    static class OpponentTraitResolver
    {
        /// <summary>
        /// Traits for a game. Rubber-banding stops halfway to each neighbouring opponent, so the roster order always holds.
        /// </summary>
        /// <param name="opponent">Who is playing.</param>
        /// <param name="tier">Chosen difficulty.</param>
        /// <param name="record">The farmer's record against them.</param>
        public static SkillTraits Resolve(
            OpponentProfile opponent,
            DifficultyTier tier,
            OpponentRecord record
        )
        {
            DifficultyTierModifier difficulty = new DifficultyTierModifier(tier);
            SkillTraits baseline = difficulty.Apply(opponent.Traits);
            SkillTraits traits = new RecordModifier(record).Apply(baseline);
            int index = opponent.GetIndex();
            SkillTraits? floor = index > 0
                ? SkillTraits.Midpoint(difficulty.Apply(OpponentProfile.All[index - 1].Traits), baseline)
                : null;
            SkillTraits? ceiling = index >= 0 && index < OpponentProfile.All.Count - 1
                ? SkillTraits.Midpoint(baseline, difficulty.Apply(OpponentProfile.All[index + 1].Traits))
                : null;

            return traits.ClampSkill(floor, ceiling);
        }

        /// <summary>
        /// Checks that every tier and streak keeps the roster in order, weakest first.
        /// </summary>
        /// <returns>Each pairing that breaks the order; empty when the order holds.</returns>
        public static List<string> FindOrderViolations()
        {
            List<string> violations = new List<string>();

            foreach (DifficultyTier tier in Enum.GetValues<DifficultyTier>())
            {
                for (int index = 0; index < OpponentProfile.All.Count - 1; index++)
                {
                    for (int lowerStreak = -5; lowerStreak <= 5; lowerStreak++)
                    {
                        for (int upperStreak = -5; upperStreak <= 5; upperStreak++)
                        {
                            OpponentProfile lower = OpponentProfile.All[index];
                            OpponentProfile upper = OpponentProfile.All[index + 1];
                            SkillTraits lowerTraits = Resolve(lower, tier, new OpponentRecord { Streak = lowerStreak });
                            SkillTraits upperTraits = Resolve(upper, tier, new OpponentRecord { Streak = upperStreak });

                            if (!lowerTraits.IsAtMost(upperTraits))
                            {
                                violations.Add($"{tier}: {lower.Name} ({lowerStreak}) above {upper.Name} ({upperStreak})");
                            }
                        }
                    }
                }
            }

            return violations;
        }
    }
}
