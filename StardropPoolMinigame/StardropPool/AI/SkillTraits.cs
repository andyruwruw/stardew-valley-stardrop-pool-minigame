using Microsoft.Xna.Framework;

namespace StardropPool.AI
{
    /// <summary>
    /// How a computer opponent plays. Every trait runs from 0 to 1.
    /// </summary>
    /// <remarks>
    /// Aim, power, shot depth, position play and break strength are skill and are ordered across the roster.
    /// Confidence, safety play, think time and tilt are personality.
    /// </remarks>
    class SkillTraits
    {
        /// <summary>
        /// Instantiates <see cref="SkillTraits"/>, clamping every trait to 0 to 1.
        /// </summary>
        public SkillTraits(
            float aimAccuracy,
            float powerControl,
            float shotDepth,
            float positionPlay,
            float breakStrength,
            float confidence,
            float safetyPlay,
            float thinkTime,
            float tiltSusceptibility
        )
        {
            AimAccuracy = MathHelper.Clamp(aimAccuracy, 0f, 1f);
            PowerControl = MathHelper.Clamp(powerControl, 0f, 1f);
            ShotDepth = MathHelper.Clamp(shotDepth, 0f, 1f);
            PositionPlay = MathHelper.Clamp(positionPlay, 0f, 1f);
            BreakStrength = MathHelper.Clamp(breakStrength, 0f, 1f);
            Confidence = MathHelper.Clamp(confidence, 0f, 1f);
            SafetyPlay = MathHelper.Clamp(safetyPlay, 0f, 1f);
            ThinkTime = MathHelper.Clamp(thinkTime, 0f, 1f);
            TiltSusceptibility = MathHelper.Clamp(tiltSusceptibility, 0f, 1f);
        }

        /// <summary>
        /// How closely shots follow the intended angle.
        /// </summary>
        public float AimAccuracy { get; }

        /// <summary>
        /// How closely shots follow the intended power.
        /// </summary>
        public float PowerControl { get; }

        /// <summary>
        /// Which shots are considered (banks, combos, safeties) and how much is simulated before choosing.
        /// </summary>
        public float ShotDepth { get; }

        /// <summary>
        /// Weight given to where the cue ball ends up.
        /// </summary>
        public float PositionPlay { get; }

        /// <summary>
        /// Power and accuracy of the break.
        /// </summary>
        public float BreakStrength { get; }

        /// <summary>
        /// Willingness to take difficult shots instead of playing safe.
        /// </summary>
        public float Confidence { get; }

        /// <summary>
        /// Willingness to play a safety when no pot looks good.
        /// </summary>
        public float SafetyPlay { get; }

        /// <summary>
        /// How long they look at the table before shooting.
        /// </summary>
        public float ThinkTime { get; }

        /// <summary>
        /// How much a bad game shakes their aim.
        /// </summary>
        public float TiltSusceptibility { get; }

        /// <summary>
        /// Copy with every skill trait moved toward 1 for a positive amount or toward 0 for a negative one.
        /// Personality traits are kept.
        /// </summary>
        /// <param name="amount">-1 to 1, the fraction of the remaining distance to move.</param>
        public SkillTraits ShiftSkill(float amount)
        {
            return new SkillTraits(
                Shift(AimAccuracy, amount),
                Shift(PowerControl, amount),
                Shift(ShotDepth, amount),
                Shift(PositionPlay, amount),
                Shift(BreakStrength, amount),
                Confidence,
                SafetyPlay,
                ThinkTime,
                TiltSusceptibility
            );
        }

        /// <summary>
        /// Copy with every skill trait clamped between two other trait sets.
        /// </summary>
        /// <param name="floor">Lowest allowed skill, if any.</param>
        /// <param name="ceiling">Highest allowed skill, if any.</param>
        public SkillTraits ClampSkill(
            SkillTraits? floor,
            SkillTraits? ceiling
        )
        {
            return new SkillTraits(
                Clamp(AimAccuracy, floor?.AimAccuracy, ceiling?.AimAccuracy),
                Clamp(PowerControl, floor?.PowerControl, ceiling?.PowerControl),
                Clamp(ShotDepth, floor?.ShotDepth, ceiling?.ShotDepth),
                Clamp(PositionPlay, floor?.PositionPlay, ceiling?.PositionPlay),
                Clamp(BreakStrength, floor?.BreakStrength, ceiling?.BreakStrength),
                Confidence,
                SafetyPlay,
                ThinkTime,
                TiltSusceptibility
            );
        }

        /// <summary>
        /// Skill halfway between two trait sets, with the first set's personality.
        /// </summary>
        public static SkillTraits Midpoint(
            SkillTraits first,
            SkillTraits second
        )
        {
            return new SkillTraits(
                (first.AimAccuracy + second.AimAccuracy) / 2f,
                (first.PowerControl + second.PowerControl) / 2f,
                (first.ShotDepth + second.ShotDepth) / 2f,
                (first.PositionPlay + second.PositionPlay) / 2f,
                (first.BreakStrength + second.BreakStrength) / 2f,
                first.Confidence,
                first.SafetyPlay,
                first.ThinkTime,
                first.TiltSusceptibility
            );
        }

        /// <summary>
        /// Whether every skill trait is at most the other's.
        /// </summary>
        /// <param name="other">Traits to compare against.</param>
        public bool IsAtMost(SkillTraits other)
        {
            return AimAccuracy <= other.AimAccuracy
                && PowerControl <= other.PowerControl
                && ShotDepth <= other.ShotDepth
                && PositionPlay <= other.PositionPlay
                && BreakStrength <= other.BreakStrength;
        }

        /// <summary>
        /// Moves a value toward 1 or 0 by a fraction of the remaining distance.
        /// </summary>
        private static float Shift(
            float value,
            float amount
        )
        {
            return amount >= 0f
                ? value + (1f - value) * amount
                : value + value * amount;
        }

        /// <summary>
        /// Clamps a value between optional bounds.
        /// </summary>
        private static float Clamp(
            float value,
            float? floor,
            float? ceiling
        )
        {
            if (floor.HasValue && value < floor.Value)
            {
                value = floor.Value;
            }

            if (ceiling.HasValue && value > ceiling.Value)
            {
                value = ceiling.Value;
            }

            return value;
        }
    }
}
