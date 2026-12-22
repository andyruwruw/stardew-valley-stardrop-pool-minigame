using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI.Generators
{
    /// <summary>
    /// Cue ball into an object ball, straight into a pocket.
    /// </summary>
    class DirectShotGenerator : ShotCandidateGenerator
    {
        /// <inheritdoc cref="ShotCandidateGenerator.Generate"/>
        public override void Generate(
            PlanningContext context,
            List<ShotCandidate> candidates
        )
        {
            TableState table = context.Table;

            foreach ((int ball, int pocket) in GetPotTargets(context))
            {
                if (!context.IsLegalFirstContact(ball))
                {
                    continue;
                }

                Vector2 target = table.Balls[ball].Position;
                Vector2 pocketCenter = table.Pockets[pocket];

                if (!CanEnterPocket(table, target, pocket) || !ShotGeometry.IsPathClear(table, target, pocketCenter, ball))
                {
                    continue;
                }

                float travel = Vector2.Distance(target, pocketCenter);
                ShotCandidate? candidate = CreateStrike(
                    context,
                    ShotKind.Direct,
                    ball,
                    ShotGeometry.GetGhostBall(target, pocketCenter, table.BallRadius),
                    pocketCenter,
                    GetPocketTolerance(table, travel),
                    travel,
                    ball,
                    pocket
                );

                if (candidate != null)
                {
                    candidates.Add(candidate);
                }
            }
        }

        /// <summary>
        /// Best chance of any direct pot on a table, used to judge how good a leave is.
        /// </summary>
        /// <param name="context">What the planner knows.</param>
        public float GetBestChance(PlanningContext context)
        {
            List<ShotCandidate> candidates = new List<ShotCandidate>();

            Generate(context, candidates);

            return candidates.Count == 0 ? 0f : candidates.Max(candidate => candidate.Chance);
        }
    }
}
