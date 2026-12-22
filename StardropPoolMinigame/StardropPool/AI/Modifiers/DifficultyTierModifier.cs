using StardropPool.Enums;

namespace StardropPool.AI.Modifiers
{
    /// <summary>
    /// Moves every opponent's skill by the same share, so the roster keeps its order.
    /// </summary>
    class DifficultyTierModifier : ITraitModifier
    {
        /// <summary>
        /// Share of skill given up on <see cref="DifficultyTier.Relaxed"/>.
        /// </summary>
        public const float RelaxedShift = -0.3f;

        /// <summary>
        /// Share of remaining skill gained on <see cref="DifficultyTier.Hustler"/>.
        /// </summary>
        public const float HustlerShift = 0.35f;

        /// <summary>
        /// Chosen difficulty.
        /// </summary>
        private readonly DifficultyTier _tier;

        /// <summary>
        /// Instantiates a <see cref="DifficultyTierModifier"/>.
        /// </summary>
        /// <param name="tier">Chosen difficulty.</param>
        public DifficultyTierModifier(DifficultyTier tier)
        {
            _tier = tier;
        }

        /// <inheritdoc cref="ITraitModifier.Apply"/>
        public SkillTraits Apply(SkillTraits traits)
        {
            return _tier switch
            {
                DifficultyTier.Relaxed => traits.ShiftSkill(RelaxedShift),
                DifficultyTier.Hustler => traits.ShiftSkill(HustlerShift),
                _ => traits,
            };
        }
    }
}
