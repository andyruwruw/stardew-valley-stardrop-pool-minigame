using Microsoft.Xna.Framework;
using StardropPool.Constants;
using StardropPool.Rules;

namespace StardropPool.Simulation
{
    /// <summary>
    /// Moves balls across a table: rolling friction, rail bounces, ball collisions and pockets.
    /// </summary>
    /// <remarks>
    /// Pure over <see cref="TableState"/>, so the same physics drives the live table and computer lookahead.
    /// </remarks>
    class BallSimulator
    {
        /// <summary>
        /// Physics steps per tick, enough that a full power shot cannot pass through a ball.
        /// </summary>
        public const int Substeps = 4;

        /// <summary>
        /// Fraction of speed kept each tick before constant friction.
        /// </summary>
        public const float Drag = 0.985f;

        /// <summary>
        /// Ticks a lookahead run may take before it is cut off.
        /// </summary>
        public const int MaximumRunTicks = 600;

        /// <summary>
        /// Slows a speed by one tick of friction.
        /// </summary>
        /// <param name="speed">Speed before the tick.</param>
        /// <returns>Speed after the tick, 0 once the ball stops.</returns>
        public static float ApplyFriction(float speed)
        {
            if (speed <= 0f)
            {
                return 0f;
            }

            float slowed = speed * Drag + GameConstants.Ball.FrictionAcceleration;

            if (slowed < GameConstants.Ball.HaltBeginVelocity)
            {
                slowed += GameConstants.Ball.HaltAcceleration;
            }

            return slowed < GameConstants.Ball.MinimumVelocity ? 0f : slowed;
        }

        /// <summary>
        /// Advances every ball by one tick, recording events into the shot summary.
        /// </summary>
        /// <param name="table">Balls to move.</param>
        /// <param name="shot">Summary of the shot in progress.</param>
        /// <param name="listener">Hears collisions, bounces and drops, if anything is listening.</param>
        public void Step(
            TableState table,
            ShotSummary shot,
            ISimulationListener? listener = null
        )
        {
            BallState[] balls = table.Balls;

            for (int step = 0; step < Substeps; step++)
            {
                for (int index = 0; index < balls.Length; index++)
                {
                    if (!balls[index].IsMoving())
                    {
                        continue;
                    }

                    balls[index].Position += balls[index].Velocity / Substeps;

                    if (TryPocket(table, index, shot, listener))
                    {
                        continue;
                    }

                    BounceOffRails(table, index, shot, listener);
                }

                CollideBalls(balls, shot, listener);
            }

            for (int index = 0; index < balls.Length; index++)
            {
                Vector2 velocity = balls[index].Velocity;
                float speed = velocity.Length();

                if (speed > 0f)
                {
                    float slowed = ApplyFriction(speed);

                    balls[index].Velocity = slowed == 0f ? Vector2.Zero : velocity / speed * slowed;
                }
            }
        }

        /// <summary>
        /// Plays a shot out until every ball stops or the tick cap is hit.
        /// </summary>
        /// <param name="table">Balls to move, changed in place.</param>
        /// <returns>What happened.</returns>
        public ShotSummary Run(TableState table)
        {
            ShotSummary shot = new ShotSummary();

            for (int tick = 0; tick < MaximumRunTicks && table.IsMoving(); tick++)
            {
                Step(table, shot);
            }

            return shot;
        }

        /// <summary>
        /// Resolves overlapping pairs with an equal mass elastic collision.
        /// </summary>
        private static void CollideBalls(
            BallState[] balls,
            ShotSummary shot,
            ISimulationListener? listener
        )
        {
            float radius = GameConstants.Ball.Radius;
            float minimum = radius * 2f;

            for (int i = 0; i < balls.Length; i++)
            {
                if (balls[i].IsPocketed)
                {
                    continue;
                }

                for (int j = i + 1; j < balls.Length; j++)
                {
                    if (balls[j].IsPocketed || (!balls[i].IsMoving() && !balls[j].IsMoving()))
                    {
                        continue;
                    }

                    Vector2 delta = balls[j].Position - balls[i].Position;
                    float distanceSquared = delta.LengthSquared();

                    if (distanceSquared >= minimum * minimum || distanceSquared == 0f)
                    {
                        continue;
                    }

                    float distance = (float)Math.Sqrt(distanceSquared);
                    Vector2 normal = delta / distance;
                    float overlap = (minimum - distance) / 2f;

                    balls[i].Position -= normal * overlap;
                    balls[j].Position += normal * overlap;

                    float approach = Vector2.Dot(balls[i].Velocity - balls[j].Velocity, normal);

                    if (approach <= 0f)
                    {
                        continue;
                    }

                    balls[i].Velocity -= normal * approach;
                    balls[j].Velocity += normal * approach;

                    if (shot.FirstContact == null && (i == BallNumbers.Cue || j == BallNumbers.Cue))
                    {
                        int other = i == BallNumbers.Cue ? j : i;

                        shot.FirstContact = balls[other].Number;
                        shot.FirstContactPosition = balls[other].Position;
                    }

                    listener?.OnCollision();
                }
            }
        }

        /// <summary>
        /// Whether a point is close enough to a pocket that the rails open up for it.
        /// </summary>
        private static bool IsInPocketMouth(
            TableState table,
            Vector2 center
        )
        {
            float reach = table.PocketRadius + table.BallRadius;

            foreach (Vector2 pocket in table.Pockets)
            {
                if (Vector2.DistanceSquared(center, pocket) < reach * reach)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Reflects a ball off the rails unless it is heading into a pocket.
        /// </summary>
        private static void BounceOffRails(
            TableState table,
            int index,
            ShotSummary shot,
            ISimulationListener? listener
        )
        {
            ref BallState ball = ref table.Balls[index];
            Vector2 center = ball.Position;
            float radius = table.BallRadius;
            Vector2 topLeft = table.Playfield.GetAnchor();

            if (IsInPocketMouth(table, center))
            {
                if (!IsInsidePlayfield(table, center))
                {
                    Drop(table, index, NearestPocket(table, center), shot, listener);
                }

                return;
            }

            Vector2 velocity = ball.Velocity;
            float keep = 1f - GameConstants.Ball.WallBounceMomentumLoss;
            float left = topLeft.X + radius;
            float top = topLeft.Y + radius;
            float right = topLeft.X + table.Playfield.GetWidth() - radius;
            float bottom = topLeft.Y + table.Playfield.GetHeight() - radius;
            bool bounced = false;

            if (center.X < left || center.X > right)
            {
                center.X = MathHelper.Clamp(center.X, left, right);
                velocity.X = -velocity.X * keep;
                bounced = true;
            }

            if (center.Y < top || center.Y > bottom)
            {
                center.Y = MathHelper.Clamp(center.Y, top, bottom);
                velocity.Y = -velocity.Y * keep;
                bounced = true;
            }

            if (!bounced)
            {
                return;
            }

            ball.Position = center;
            ball.Velocity = velocity;

            float speed = velocity.Length();

            if (speed > GameConstants.Ball.MinimumBounceVelocity)
            {
                listener?.OnBounce(speed);
            }
        }

        /// <summary>
        /// Drops a ball that reached a pocket, and notes balls that came close.
        /// </summary>
        /// <returns>Whether the ball dropped.</returns>
        private static bool TryPocket(
            TableState table,
            int index,
            ShotSummary shot,
            ISimulationListener? listener
        )
        {
            Vector2 center = table.Balls[index].Position;
            float nearMiss = table.PocketRadius + ShotSummary.NearMissDistance;

            for (int pocket = 0; pocket < table.Pockets.Count; pocket++)
            {
                float distanceSquared = Vector2.DistanceSquared(center, table.Pockets[pocket]);

                if (distanceSquared < table.PocketRadius * table.PocketRadius)
                {
                    Drop(table, index, pocket, shot, listener);
                    return true;
                }

                if (index != BallNumbers.Cue && distanceSquared < nearMiss * nearMiss)
                {
                    shot.NearMisses.Add(table.Balls[index].Number);
                }
            }

            return false;
        }

        /// <summary>
        /// Index of the pocket closest to a point.
        /// </summary>
        private static int NearestPocket(
            TableState table,
            Vector2 center
        )
        {
            int nearest = 0;

            for (int pocket = 1; pocket < table.Pockets.Count; pocket++)
            {
                if (Vector2.DistanceSquared(center, table.Pockets[pocket]) < Vector2.DistanceSquared(center, table.Pockets[nearest]))
                {
                    nearest = pocket;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Whether a point is within the playfield, rails excluded.
        /// </summary>
        private static bool IsInsidePlayfield(
            TableState table,
            Vector2 center
        )
        {
            Vector2 topLeft = table.Playfield.GetAnchor();

            return center.X >= topLeft.X
                && center.Y >= topLeft.Y
                && center.X <= topLeft.X + table.Playfield.GetWidth()
                && center.Y <= topLeft.Y + table.Playfield.GetHeight();
        }

        /// <summary>
        /// Removes a ball from play and records it on the shot.
        /// </summary>
        private static void Drop(
            TableState table,
            int index,
            int pocket,
            ShotSummary shot,
            ISimulationListener? listener
        )
        {
            ref BallState ball = ref table.Balls[index];

            ball.IsPocketed = true;
            ball.Velocity = Vector2.Zero;

            if (ball.Number == BallNumbers.Cue)
            {
                shot.CueBallPocketed = true;
            }
            else
            {
                shot.Pocketed.Add(ball.Number);
                shot.PocketedIn[ball.Number] = pocket;
                shot.NearMisses.Remove(ball.Number);
            }

            listener?.OnPocketed(ball.Number);
        }
    }
}
