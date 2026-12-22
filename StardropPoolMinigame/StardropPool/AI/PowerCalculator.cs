using StardropPool.Constants;
using StardropPool.Simulation;

namespace StardropPool.AI
{
    /// <summary>
    /// Inverts the friction model in <see cref="BallSimulator"/> to find how hard to hit.
    /// </summary>
    static class PowerCalculator
    {
        /// <summary>
        /// Weakest shot that still moves the cue ball.
        /// </summary>
        public const float MinimumPower = 0.05f;

        /// <summary>
        /// Extra distance an object ball is sent past the pocket so it arrives with pace.
        /// </summary>
        public const float PocketMargin = 24f;

        /// <summary>
        /// Bisection steps, enough for about a thousandth of the top speed.
        /// </summary>
        private const int SearchSteps = 24;

        /// <summary>
        /// Fastest a ball can leave the cue.
        /// </summary>
        public static float MaximumSpeed => GameConstants.Cue.StrikingSpeed;

        /// <summary>
        /// How far a ball rolls before stopping.
        /// </summary>
        /// <param name="speed">Starting speed per tick.</param>
        public static float GetRollDistance(float speed)
        {
            float distance = 0f;

            while (speed > 0f)
            {
                distance += speed;
                speed = BallSimulator.ApplyFriction(speed);
            }

            return distance;
        }

        /// <summary>
        /// Speed left after rolling a distance, 0 if the ball stops short.
        /// </summary>
        /// <param name="speed">Starting speed per tick.</param>
        /// <param name="distance">Distance to roll.</param>
        public static float GetSpeedAfter(
            float speed,
            float distance
        )
        {
            while (speed > 0f && distance > speed)
            {
                distance -= speed;
                speed = BallSimulator.ApplyFriction(speed);
            }

            return speed;
        }

        /// <summary>
        /// Slowest starting speed that rolls at least a distance.
        /// </summary>
        /// <param name="distance">Distance to roll.</param>
        public static float GetSpeedToRoll(float distance)
        {
            return Search(speed => GetRollDistance(speed) >= distance);
        }

        /// <summary>
        /// Slowest starting speed that still has a given speed after rolling a distance.
        /// </summary>
        /// <param name="distance">Distance to roll.</param>
        /// <param name="arrival">Speed needed at the end.</param>
        public static float GetSpeedToArriveWith(
            float distance,
            float arrival
        )
        {
            return Search(speed => GetSpeedAfter(speed, distance) >= arrival);
        }

        /// <summary>
        /// Cue power that sends the cue ball to the ghost ball, then the object ball to its destination.
        /// </summary>
        /// <param name="cueTravel">Distance the cue ball rolls to contact.</param>
        /// <param name="objectTravel">Distance the object ball rolls to its destination, rails included.</param>
        /// <param name="cutCosine">Cosine of the cut angle; a thinner cut passes less speed on.</param>
        /// <returns>Power from <see cref="MinimumPower"/> to 1.</returns>
        public static float GetPotPower(
            float cueTravel,
            float objectTravel,
            float cutCosine
        )
        {
            float objectSpeed = GetSpeedToRoll(objectTravel + PocketMargin);
            float contactSpeed = objectSpeed / Math.Max(cutCosine, ShotGeometry.MinimumCutCosine);

            return ToPower(GetSpeedToArriveWith(cueTravel, contactSpeed));
        }

        /// <summary>
        /// Converts a starting speed to cue power.
        /// </summary>
        /// <param name="speed">Speed per tick.</param>
        public static float ToPower(float speed)
        {
            return Math.Max(MinimumPower, Math.Min(1f, speed / MaximumSpeed));
        }

        /// <summary>
        /// Smallest speed up to the maximum that satisfies a monotonic test, or the maximum if none does.
        /// </summary>
        private static float Search(Func<float, bool> isEnough)
        {
            float low = 0f;
            float high = MaximumSpeed;

            if (!isEnough(high))
            {
                return high;
            }

            for (int step = 0; step < SearchSteps; step++)
            {
                float middle = (low + high) / 2f;

                if (isEnough(middle))
                {
                    high = middle;
                }
                else
                {
                    low = middle;
                }
            }

            return high;
        }
    }
}
