using Microsoft.Xna.Framework;
using StardropPool.Constants;

namespace StardropPool.Simulation
{
    /// <summary>
    /// Every ball and the table geometry, cheap to copy for lookahead.
    /// </summary>
    class TableState
    {
        /// <summary>
        /// Balls indexed by number, the cue ball first.
        /// </summary>
        public readonly BallState[] Balls;

        /// <summary>
        /// Area balls roll within.
        /// </summary>
        public readonly MinigameFramework.Structures.Primitives.Rectangle Playfield;

        /// <summary>
        /// Pocket centers.
        /// </summary>
        public readonly IReadOnlyList<Vector2> Pockets;

        /// <summary>
        /// X of the head string. The kitchen is everything left of it.
        /// </summary>
        public readonly float HeadStringX;

        /// <summary>
        /// Radius of every ball.
        /// </summary>
        public readonly float BallRadius = GameConstants.Ball.Radius;

        /// <summary>
        /// How close a ball center must come to a pocket center to drop.
        /// </summary>
        public readonly float PocketRadius = RenderConstants.Entities.TableSegment.PocketRadius;

        /// <summary>
        /// Instantiates a <see cref="TableState"/>.
        /// </summary>
        /// <param name="balls">Balls indexed by number.</param>
        /// <param name="playfield">Area balls roll within.</param>
        /// <param name="pockets">Pocket centers.</param>
        /// <param name="headStringX">X of the head string.</param>
        public TableState(
            BallState[] balls,
            MinigameFramework.Structures.Primitives.Rectangle playfield,
            IReadOnlyList<Vector2> pockets,
            float headStringX
        )
        {
            Balls = balls;
            Playfield = playfield;
            Pockets = pockets;
            HeadStringX = headStringX;
        }

        /// <summary>
        /// Independent copy of the balls sharing the same geometry.
        /// </summary>
        public TableState Clone()
        {
            return new TableState(
                (BallState[])Balls.Clone(),
                Playfield,
                Pockets,
                HeadStringX
            );
        }

        /// <summary>
        /// Center of the cue ball.
        /// </summary>
        public Vector2 GetCueBall()
        {
            return Balls[BallNumbers.Cue].Position;
        }

        /// <summary>
        /// Numbers of object balls still on the table.
        /// </summary>
        public List<int> GetRemaining()
        {
            List<int> remaining = new List<int>();

            for (int number = 1; number < Balls.Length; number++)
            {
                if (!Balls[number].IsPocketed)
                {
                    remaining.Add(number);
                }
            }

            return remaining;
        }

        /// <summary>
        /// Whether any ball is still rolling.
        /// </summary>
        public bool IsMoving()
        {
            foreach (BallState ball in Balls)
            {
                if (ball.IsMoving())
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Whether the cue ball may be placed at a point.
        /// </summary>
        /// <param name="point">Proposed cue ball center.</param>
        /// <param name="kitchenOnly">Whether the cue ball must stay behind the head string.</param>
        public bool IsPlacementLegal(
            Vector2 point,
            bool kitchenOnly
        )
        {
            if (point != ClampToPlacementArea(point, kitchenOnly))
            {
                return false;
            }

            float diameter = BallRadius * 2f;

            for (int number = 1; number < Balls.Length; number++)
            {
                if (!Balls[number].IsPocketed && Vector2.DistanceSquared(Balls[number].Position, point) < diameter * diameter)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Nearest point inside the area the cue ball may be placed in.
        /// </summary>
        /// <param name="point">Proposed cue ball center.</param>
        /// <param name="kitchenOnly">Whether the cue ball must stay behind the head string.</param>
        public Vector2 ClampToPlacementArea(
            Vector2 point,
            bool kitchenOnly
        )
        {
            Vector2 topLeft = Playfield.GetAnchor();
            float right = kitchenOnly ? HeadStringX : topLeft.X + Playfield.GetWidth() - BallRadius;

            return new Vector2(
                MathHelper.Clamp(point.X, topLeft.X + BallRadius, right),
                MathHelper.Clamp(point.Y, topLeft.Y + BallRadius, topLeft.Y + Playfield.GetHeight() - BallRadius)
            );
        }

        /// <summary>
        /// Closest legal placement to a point, searching outward in rings.
        /// </summary>
        /// <param name="point">Preferred cue ball center.</param>
        /// <param name="kitchenOnly">Whether the cue ball must stay behind the head string.</param>
        public Vector2 FindNearestLegalPlacement(
            Vector2 point,
            bool kitchenOnly
        )
        {
            Vector2 start = ClampToPlacementArea(point, kitchenOnly);

            if (IsPlacementLegal(start, kitchenOnly))
            {
                return start;
            }

            float step = BallRadius;

            for (int ring = 1; ring < 40; ring++)
            {
                for (int spoke = 0; spoke < 12; spoke++)
                {
                    float angle = spoke * MathHelper.TwoPi / 12f;
                    Vector2 candidate = ClampToPlacementArea(
                        start + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * step * ring,
                        kitchenOnly
                    );

                    if (IsPlacementLegal(candidate, kitchenOnly))
                    {
                        return candidate;
                    }
                }
            }

            return start;
        }
    }
}
