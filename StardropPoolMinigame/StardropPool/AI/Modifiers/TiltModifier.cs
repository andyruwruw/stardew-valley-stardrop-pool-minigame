namespace StardropPool.AI.Modifiers
{
    /// <summary>
    /// A rattled opponent's skill drops, more so for those prone to tilt.
    /// </summary>
    class TiltModifier : ITraitModifier
    {
        /// <summary>
        /// Share of skill lost at full tilt and full susceptibility.
        /// </summary>
        public const float MaximumLoss = 0.4f;

        /// <summary>
        /// How rattled the opponent is, 0 to 1.
        /// </summary>
        private readonly float _tilt;

        /// <summary>
        /// Instantiates a <see cref="TiltModifier"/>.
        /// </summary>
        /// <param name="tilt">How rattled the opponent is, 0 to 1.</param>
        public TiltModifier(float tilt)
        {
            _tilt = tilt;
        }

        /// <inheritdoc cref="ITraitModifier.Apply"/>
        public SkillTraits Apply(SkillTraits traits)
        {
            float loss = _tilt * traits.TiltSusceptibility * MaximumLoss;

            return loss <= 0f ? traits : traits.ShiftSkill(-loss);
        }
    }
}
