using Microsoft.Xna.Framework;

namespace StardropPool.AI
{
    /// <summary>
    /// Human-like mistakes applied to a planned shot.
    /// </summary>
    static class ShotError
    {
        /// <summary>
        /// Aim standard deviation in radians at zero accuracy.
        /// </summary>
        public const float WorstAimDeviation = 0.045f;

        /// <summary>
        /// Aim standard deviation in radians at full accuracy.
        /// </summary>
        public const float BestAimDeviation = 0.003f;

        /// <summary>
        /// Relative power standard deviation at zero control.
        /// </summary>
        public const float WorstPowerDeviation = 0.25f;

        /// <summary>
        /// Relative power standard deviation at full control.
        /// </summary>
        public const float BestPowerDeviation = 0.02f;

        /// <summary>
        /// Distance at which aim error reaches its full size; shorter shots are steadier.
        /// </summary>
        public const float FullErrorDistance = 200f;

        /// <summary>
        /// Aim standard deviation in radians for a shot.
        /// </summary>
        /// <param name="traits">Who is shooting.</param>
        /// <param name="travel">Distance from the cue ball to contact.</param>
        public static float GetAimDeviation(
            SkillTraits traits,
            float travel
        )
        {
            float deviation = MathHelper.Lerp(WorstAimDeviation, BestAimDeviation, traits.AimAccuracy);

            return deviation * (0.6f + 0.4f * Math.Min(travel / FullErrorDistance, 1f));
        }

        /// <summary>
        /// Relative power standard deviation.
        /// </summary>
        /// <param name="traits">Who is shooting.</param>
        public static float GetPowerDeviation(SkillTraits traits)
        {
            return MathHelper.Lerp(WorstPowerDeviation, BestPowerDeviation, traits.PowerControl);
        }

        /// <summary>
        /// Applies random aim and power error to a direction and power.
        /// </summary>
        /// <param name="direction">Intended unit direction.</param>
        /// <param name="power">Intended power.</param>
        /// <param name="travel">Distance from the cue ball to contact.</param>
        /// <param name="traits">Who is shooting.</param>
        /// <param name="random">Source of randomness.</param>
        /// <returns>The direction and power actually played.</returns>
        public static (Vector2 Direction, float Power) Apply(
            Vector2 direction,
            float power,
            float travel,
            SkillTraits traits,
            Random random
        )
        {
            float angle = NextGaussian(random) * GetAimDeviation(traits, travel);
            float scale = 1f + NextGaussian(random) * GetPowerDeviation(traits);

            return (
                ShotGeometry.Rotate(direction, angle),
                MathHelper.Clamp(power * scale, PowerCalculator.MinimumPower, 1f)
            );
        }

        /// <summary>
        /// Standard normal sample by the Box-Muller transform.
        /// </summary>
        public static float NextGaussian(Random random)
        {
            double u1 = 1.0 - random.NextDouble();
            double u2 = random.NextDouble();

            return (float)(Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2));
        }

        /// <summary>
        /// Chance a normally distributed error stays within a tolerance, by an approximation of erf.
        /// </summary>
        /// <param name="tolerance">Largest error that still succeeds.</param>
        /// <param name="deviation">Standard deviation of the error.</param>
        public static float GetChanceWithin(
            float tolerance,
            float deviation
        )
        {
            if (deviation <= 0f)
            {
                return 1f;
            }

            double x = tolerance / (deviation * Math.Sqrt(2.0));
            double t = 1.0 / (1.0 + 0.3275911 * x);
            double erf = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * Math.Exp(-x * x);

            return (float)Math.Max(0.0, Math.Min(1.0, erf));
        }
    }
}
