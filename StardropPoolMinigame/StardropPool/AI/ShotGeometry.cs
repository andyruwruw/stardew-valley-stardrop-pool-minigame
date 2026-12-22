using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI
{
    /// <summary>
    /// Straight line pool geometry for planning shots.
    /// </summary>
    static class ShotGeometry
    {
        /// <summary>
        /// Smallest cosine between the cue ball's path and the object ball's path that is still makeable, about 78 degrees.
        /// </summary>
        public const float MinimumCutCosine = 0.2f;

        /// <summary>
        /// Where the cue ball's center must be at contact to send a ball toward a point.
        /// </summary>
        /// <param name="target">Object ball center.</param>
        /// <param name="destination">Where the object ball should go.</param>
        /// <param name="radius">Ball radius.</param>
        public static Vector2 GetGhostBall(
            Vector2 target,
            Vector2 destination,
            float radius
        )
        {
            Vector2 toDestination = destination - target;

            if (toDestination == Vector2.Zero)
            {
                return target;
            }

            return target - Vector2.Normalize(toDestination) * radius * 2f;
        }

        /// <summary>
        /// Cosine of the cut angle: 1 for a straight in shot, 0 for a ninety degree cut.
        /// </summary>
        /// <param name="from">Where the striking ball starts.</param>
        /// <param name="ghost">Ghost ball position.</param>
        /// <param name="target">Object ball center.</param>
        /// <param name="destination">Where the object ball should go.</param>
        public static float GetCutCosine(
            Vector2 from,
            Vector2 ghost,
            Vector2 target,
            Vector2 destination
        )
        {
            Vector2 travel = ghost - from;
            Vector2 sent = destination - target;

            if (travel == Vector2.Zero || sent == Vector2.Zero)
            {
                return 0f;
            }

            return Vector2.Dot(Vector2.Normalize(travel), Vector2.Normalize(sent));
        }

        /// <summary>
        /// Whether a ball can roll from one point to another without touching any other ball.
        /// </summary>
        /// <param name="table">Balls that may block.</param>
        /// <param name="from">Start of the moving ball's center.</param>
        /// <param name="to">End of the moving ball's center.</param>
        /// <param name="ignoreA">Ball number to ignore, such as the moving ball.</param>
        /// <param name="ignoreB">Second ball number to ignore, such as the target.</param>
        public static bool IsPathClear(
            TableState table,
            Vector2 from,
            Vector2 to,
            int ignoreA,
            int ignoreB = -1
        )
        {
            float clearance = table.BallRadius * 2f;

            foreach (BallState ball in table.Balls)
            {
                if (ball.IsPocketed || ball.Number == ignoreA || ball.Number == ignoreB)
                {
                    continue;
                }

                if (DistanceToSegmentSquared(ball.Position, from, to) < clearance * clearance)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Squared distance from a point to a line segment.
        /// </summary>
        public static float DistanceToSegmentSquared(
            Vector2 point,
            Vector2 start,
            Vector2 end
        )
        {
            Vector2 segment = end - start;
            float lengthSquared = segment.LengthSquared();

            if (lengthSquared == 0f)
            {
                return Vector2.DistanceSquared(point, start);
            }

            float along = MathHelper.Clamp(Vector2.Dot(point - start, segment) / lengthSquared, 0f, 1f);

            return Vector2.DistanceSquared(point, start + segment * along);
        }

        /// <summary>
        /// Rotates a vector by an angle in radians.
        /// </summary>
        public static Vector2 Rotate(
            Vector2 vector,
            float radians
        )
        {
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);

            return new Vector2(
                vector.X * cos - vector.Y * sin,
                vector.X * sin + vector.Y * cos
            );
        }

        /// <summary>
        /// Signed angle in radians from one direction to another.
        /// </summary>
        public static float AngleBetween(
            Vector2 from,
            Vector2 to
        )
        {
            float difference = (float)(Math.Atan2(to.Y, to.X) - Math.Atan2(from.Y, from.X));

            return MathHelper.WrapAngle(difference);
        }

        /// <summary>
        /// Point a ball should aim at on a rail to bank into a destination, by mirroring the destination across the rail.
        /// </summary>
        /// <param name="target">Object ball center.</param>
        /// <param name="destination">Pocket center.</param>
        /// <param name="railLine">X or Y of the line the ball center touches on the rail.</param>
        /// <param name="vertical">Whether the rail runs vertically (a left or right rail).</param>
        /// <returns>The mirrored destination, or null when the bank is impossible.</returns>
        public static Vector2? GetBankPoint(
            Vector2 target,
            Vector2 destination,
            float railLine,
            bool vertical
        )
        {
            Vector2 mirrored = vertical
                ? new Vector2(2f * railLine - destination.X, destination.Y)
                : new Vector2(destination.X, 2f * railLine - destination.Y);
            Vector2 path = mirrored - target;
            float span = vertical ? path.X : path.Y;

            if (Math.Abs(span) < 0.001f)
            {
                return null;
            }

            float along = ((vertical ? railLine - target.X : railLine - target.Y)) / span;

            if (along <= 0f || along >= 1f)
            {
                return null;
            }

            return target + path * along;
        }
    }
}
