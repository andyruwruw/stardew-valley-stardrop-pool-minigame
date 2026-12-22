using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI.Generators
{
    /// <summary>
    /// Proposes one kind of shot for a table, scored by geometry alone.
    /// </summary>
    abstract class ShotCandidateGenerator
    {
        /// <summary>
        /// Share of the pocket radius an object ball's center may miss the pocket center by.
        /// </summary>
        public const float PocketToleranceShare = 0.9f;

        /// <summary>
        /// Smallest cosine between an object ball's path into a side pocket and the side pocket's opening.
        /// </summary>
        public const float SidePocketMinimumCosine = 0.45f;

        /// <summary>
        /// Adds this generator's candidates.
        /// </summary>
        /// <param name="context">What the planner knows.</param>
        /// <param name="candidates">List to add to.</param>
        public abstract void Generate(
            PlanningContext context,
            List<ShotCandidate> candidates
        );

        /// <summary>
        /// Angular tolerance in radians for an object ball rolling a distance into a pocket.
        /// </summary>
        protected static float GetPocketTolerance(
            TableState table,
            float travel
        )
        {
            return (float)Math.Atan2(table.PocketRadius * PocketToleranceShare, Math.Max(travel, 1f));
        }

        /// <summary>
        /// Cue ball aim tolerance that keeps an object ball within a tolerance, given the cut.
        /// </summary>
        /// <param name="table">Table, for the ball radius.</param>
        /// <param name="objectTolerance">Tolerance on the object ball's direction.</param>
        /// <param name="travel">Distance the striking ball rolls to contact.</param>
        /// <param name="cutCosine">Cosine of the cut angle.</param>
        protected static float GetStrikeTolerance(
            TableState table,
            float objectTolerance,
            float travel,
            float cutCosine
        )
        {
            float diameter = table.BallRadius * 2f;

            return objectTolerance * diameter * cutCosine / Math.Max(travel, diameter);
        }

        /// <summary>
        /// Whether a ball can drop into a pocket coming from a point; side pockets refuse shallow angles.
        /// </summary>
        protected static bool CanEnterPocket(
            TableState table,
            Vector2 from,
            int pocket
        )
        {
            Vector2 center = table.Pockets[pocket];
            Vector2 topLeft = table.Playfield.GetAnchor();
            bool isCorner = Math.Abs(center.X - topLeft.X) < 1f || Math.Abs(center.X - (topLeft.X + table.Playfield.GetWidth())) < 1f;

            if (isCorner)
            {
                return true;
            }

            Vector2 path = center - from;

            if (path == Vector2.Zero)
            {
                return false;
            }

            float opening = center.Y <= table.Playfield.GetCenterY() ? -1f : 1f;

            return Vector2.Dot(Vector2.Normalize(path), new Vector2(0f, opening)) >= SidePocketMinimumCosine;
        }

        /// <summary>
        /// Builds a candidate that strikes the cue ball toward a ghost ball.
        /// </summary>
        /// <returns>The candidate, or null when the cut is too thin or the cue ball's path is blocked.</returns>
        protected static ShotCandidate? CreateStrike(
            PlanningContext context,
            ShotKind kind,
            int target,
            Vector2 ghost,
            Vector2 sentToward,
            float objectTolerance,
            float objectTravel,
            int pocketing,
            int pocket
        )
        {
            TableState table = context.Table;
            Vector2 cue = table.GetCueBall();
            Vector2 targetCenter = table.Balls[target].Position;
            Vector2 toGhost = ghost - cue;
            float cueTravel = toGhost.Length();

            if (cueTravel < 0.001f)
            {
                return null;
            }

            float cutCosine = ShotGeometry.GetCutCosine(cue, ghost, targetCenter, sentToward);

            if (cutCosine < ShotGeometry.MinimumCutCosine)
            {
                return null;
            }

            if (!ShotGeometry.IsPathClear(table, cue, ghost, BallNumbers.Cue, target))
            {
                return null;
            }

            float tolerance = GetStrikeTolerance(table, objectTolerance, cueTravel, cutCosine);
            float chance = ShotError.GetChanceWithin(tolerance, ShotError.GetAimDeviation(context.Traits, cueTravel));
            float power = PowerCalculator.GetPotPower(cueTravel, objectTravel, cutCosine);

            if (power >= 1f)
            {
                chance *= 0.5f;
            }

            return new ShotCandidate
            {
                Kind = kind,
                Target = target,
                Pocketing = pocketing,
                Pocket = pocket,
                Direction = toGhost / cueTravel,
                Power = power,
                CueTravel = cueTravel,
                Chance = chance,
                Value = chance,
            };
        }

        /// <summary>
        /// Object balls a computer may try to drop, with the pockets they may drop in.
        /// </summary>
        protected static IEnumerable<(int Ball, int Pocket)> GetPotTargets(PlanningContext context)
        {
            bool onEight = context.IsOnEightBall();

            foreach (int number in context.Shot.Remaining)
            {
                if (!context.IsLegalToPocket(number))
                {
                    continue;
                }

                for (int pocket = 0; pocket < context.Table.Pockets.Count; pocket++)
                {
                    if (onEight && context.Shot.CalledPocket.HasValue && context.Shot.CalledPocket.Value != pocket)
                    {
                        continue;
                    }

                    yield return (number, pocket);
                }
            }
        }
    }
}
