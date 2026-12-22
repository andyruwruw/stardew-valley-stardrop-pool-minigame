using StardropPool.Data;

namespace StardropPool.AI.Modifiers
{
    /// <summary>
    /// Rubber-banding: an opponent who keeps losing to the farmer tightens up, one who keeps winning eases off.
    /// </summary>
    class RecordModifier : ITraitModifier
    {
        /// <summary>
        /// Skill shift per game of streak.
        /// </summary>
        public const float ShiftPerGame = 0.04f;

        /// <summary>
        /// Largest shift either way.
        /// </summary>
        public const float MaximumShift = 0.12f;

        /// <summary>
        /// The farmer's record against this opponent.
        /// </summary>
        private readonly OpponentRecord _record;

        /// <summary>
        /// Instantiates a <see cref="RecordModifier"/>.
        /// </summary>
        /// <param name="record">The farmer's record against this opponent.</param>
        public RecordModifier(OpponentRecord record)
        {
            _record = record;
        }

        /// <inheritdoc cref="ITraitModifier.Apply"/>
        public SkillTraits Apply(SkillTraits traits)
        {
            float shift = Math.Max(-MaximumShift, Math.Min(MaximumShift, _record.Streak * ShiftPerGame));

            return shift == 0f ? traits : traits.ShiftSkill(shift);
        }
    }
}
