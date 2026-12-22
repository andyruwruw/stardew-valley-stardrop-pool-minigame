using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI.Generators
{
    /// <summary>
    /// Soft legal hits whose worth is decided later by simulating what they leave.
    /// </summary>
    class SafetyShotGenerator : ShotCandidateGenerator
    {
        /// <summary>
        /// Powers tried for each safety line.
        /// </summary>
        private static readonly float[] Powers = { 0.18f, 0.3f };

        /// <summary>
        /// Contact offsets tried, in ball radii: full ball and half ball either side.
        /// </summary>
        private static readonly float[] Offsets = { 0f, -1f, 1f };

        /// <inheritdoc cref="ShotCandidateGenerator.Generate"/>
        public override void Generate(
            PlanningContext context,
            List<ShotCandidate> candidates
        )
        {
            TableState table = context.Table;
            Vector2 cue = table.GetCueBall();

            foreach (int ball in context.Shot.Remaining)
            {
                if (!context.IsLegalFirstContact(ball))
                {
                    continue;
                }

                Vector2 target = table.Balls[ball].Position;
                Vector2 line = target - cue;

                if (line == Vector2.Zero)
                {
                    continue;
                }

                line.Normalize();

                Vector2 side = new Vector2(-line.Y, line.X);

                foreach (float offset in Offsets)
                {
                    Vector2 aimPoint = target + side * offset * table.BallRadius;
                    Vector2 direction = aimPoint - cue;

                    if (direction.Length() <= table.BallRadius * 2f)
                    {
                        continue;
                    }

                    Vector2 approach = aimPoint - Vector2.Normalize(direction) * table.BallRadius * 2f;

                    if (!ShotGeometry.IsPathClear(table, cue, approach, BallNumbers.Cue, ball))
                    {
                        continue;
                    }

                    foreach (float power in Powers)
                    {
                        candidates.Add(new ShotCandidate
                        {
                            Kind = ShotKind.Safety,
                            Target = ball,
                            Pocketing = ball,
                            Direction = Vector2.Normalize(direction),
                            Power = power,
                            CueTravel = Vector2.Distance(cue, target),
                        });
                    }
                }
            }
        }
    }
}
