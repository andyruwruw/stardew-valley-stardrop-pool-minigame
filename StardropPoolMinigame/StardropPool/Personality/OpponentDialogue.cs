using MinigameFramework.Utilities;
using StardewValley;
using StardropPool.Data;

namespace StardropPool.Personality
{
    /// <summary>
    /// Finds what an opponent says, from i18n keys shaped <c>{npc}-{context}.{mood}.variation-N.line-M</c>.
    /// </summary>
    static class OpponentDialogue
    {
        /// <summary>
        /// Most lines in one piece of dialogue.
        /// </summary>
        public const int MaximumLines = 8;

        /// <summary>
        /// Most variations looked for per mood.
        /// </summary>
        public const int MaximumVariations = 12;

        /// <summary>
        /// Hearts at which an opponent uses their friendlier lines.
        /// </summary>
        public const int CloseFriendHearts = 6;

        /// <summary>
        /// Streak length that settles a mood regardless of the overall record.
        /// </summary>
        public const int DecisiveStreak = 2;

        /// <summary>
        /// Number of variations found per key prefix, so lookups run once.
        /// </summary>
        private static readonly Dictionary<string, int> VariationCounts = new Dictionary<string, int>();

        /// <summary>
        /// Mood order to fall back through when a mood has no lines.
        /// </summary>
        private static readonly OpponentMood[] FallbackMoods = { OpponentMood.Confident, OpponentMood.Unsure, OpponentMood.Hopeless };

        /// <summary>
        /// How an opponent feels from the farmer's record against them.
        /// </summary>
        /// <param name="record">The farmer's record.</param>
        public static OpponentMood ResolveMood(OpponentRecord record)
        {
            if (record.GetGames() == 0)
            {
                return OpponentMood.Unsure;
            }

            if (record.Streak >= DecisiveStreak)
            {
                return OpponentMood.Hopeless;
            }

            if (record.Streak <= -DecisiveStreak)
            {
                return OpponentMood.Confident;
            }

            if (record.Wins == record.Losses)
            {
                return OpponentMood.Unsure;
            }

            return record.Wins > record.Losses ? OpponentMood.Hopeless : OpponentMood.Confident;
        }

        /// <summary>
        /// Whether the farmer is close enough friends with an opponent for their friendlier lines.
        /// </summary>
        /// <param name="opponent">Opponent to check.</param>
        public static bool IsCloseFriend(OpponentProfile opponent)
        {
            return Game1.player != null && Game1.player.getFriendshipHeartLevelForNPC(opponent.Name) >= CloseFriendHearts;
        }

        /// <summary>
        /// Lines for a context such as <c>intro</c>, <c>victory</c> or <c>defeat</c>, in the given mood if it has any.
        /// Close friends get a <c>{context}-friend</c> variation when one exists.
        /// </summary>
        /// <param name="opponent">Who is speaking.</param>
        /// <param name="context">What the lines are for.</param>
        /// <param name="mood">How they feel.</param>
        /// <param name="random">Source of randomness for the variation.</param>
        /// <returns>The lines, empty if the opponent has nothing for this context.</returns>
        public static List<string> GetLines(
            OpponentProfile opponent,
            string context,
            OpponentMood mood,
            Random random
        )
        {
            List<string> contexts = new List<string>();

            if (IsCloseFriend(opponent))
            {
                contexts.Add($"{context}-friend");
            }

            contexts.Add(context);

            foreach (string candidate in contexts)
            {
                foreach (OpponentMood tried in FallbackMoods.Prepend(mood).Distinct())
                {
                    string prefix = $"{opponent.TranslationPrefix}-{candidate}.{tried.ToString().ToLowerInvariant()}.variation-";
                    int count = CountVariations(prefix, ".line-1");

                    if (count == 0)
                    {
                        continue;
                    }

                    return ReadLines($"{prefix}{random.Next(count) + 1}.line-");
                }
            }

            return new List<string>();
        }

        /// <summary>
        /// First meeting lines, shown once.
        /// </summary>
        /// <param name="opponent">Who is speaking.</param>
        public static List<string> GetReveal(OpponentProfile opponent)
        {
            return ReadLines($"{opponent.TranslationPrefix}-reveal.line-");
        }

        /// <summary>
        /// A one line reaction during play, or null if the opponent has none for it.
        /// </summary>
        /// <param name="opponent">Who is reacting.</param>
        /// <param name="trigger">What happened.</param>
        /// <param name="random">Source of randomness for the variation.</param>
        public static string? GetReaction(
            OpponentProfile opponent,
            ReactionTrigger trigger,
            Random random
        )
        {
            string prefix = $"{opponent.TranslationPrefix}-{OpponentReactions.GetKey(trigger)}.variation-";
            int count = CountVariations(prefix, "");

            return count == 0 ? null : Translate($"{prefix}{random.Next(count) + 1}");
        }

        /// <summary>
        /// Counts consecutive variations of a key, caching the answer.
        /// </summary>
        private static int CountVariations(
            string prefix,
            string suffix
        )
        {
            string cacheKey = prefix + suffix;

            if (VariationCounts.TryGetValue(cacheKey, out int cached))
            {
                return cached;
            }

            int count = 0;

            while (count < MaximumVariations && Translations.HasTranslation($"{prefix}{count + 1}{suffix}"))
            {
                count += 1;
            }

            VariationCounts[cacheKey] = count;

            return count;
        }

        /// <summary>
        /// Reads consecutive numbered lines until one is missing.
        /// </summary>
        private static List<string> ReadLines(string keyPrefix)
        {
            List<string> lines = new List<string>();

            for (int number = 1; number <= MaximumLines; number++)
            {
                string key = keyPrefix + number;

                if (!Translations.HasTranslation(key))
                {
                    break;
                }

                lines.Add(Translate(key));
            }

            return lines;
        }

        /// <summary>
        /// Translates a key with the farmer's name filled in.
        /// </summary>
        private static string Translate(string key)
        {
            return Translations.GetTranslation(key, new { name = Game1.player?.Name ?? "" });
        }
    }
}
