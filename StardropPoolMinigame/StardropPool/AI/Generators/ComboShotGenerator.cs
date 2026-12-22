using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI.Generators
{
    /// <summary>
    /// A legal ball driven into a second ball, which drops.
    /// </summary>
    class ComboShotGenerator : ShotCandidateGenerator
    {
        /// <summary>
        /// Farthest apart the two balls of a combo may be.
        /// </summary>
        public const float MaximumSpan = 120f;

        /// <inheritdoc cref="ShotCandidateGenerator.Generate"/>
        public override void Generate(
            PlanningContext context,
            List<ShotCandidate> candidates
        )
        {
            TableState table = context.Table;
            float radius = table.BallRadius;

            foreach (int first in context.Shot.Remaining)
            {
                if (!context.IsLegalFirstContact(first))
                {
                    continue;
                }

                Vector2 firstCenter = table.Balls[first].Position;

                foreach ((int second, int pocket) in GetPotTargets(context))
                {
                    if (second == first)
                    {
                        continue;
                    }

                    Vector2 secondCenter = table.Balls[second].Position;
                    Vector2 pocketCenter = table.Pockets[pocket];

                    if (Vector2.Distance(firstCenter, secondCenter) > MaximumSpan || !CanEnterPocket(table, secondCenter, pocket))
                    {
                        continue;
                    }

                    if (!ShotGeometry.IsPathClear(table, secondCenter, pocketCenter, second))
                    {
                        continue;
                    }

                    Vector2 secondGhost = ShotGeometry.GetGhostBall(secondCenter, pocketCenter, radius);
                    float secondCut = ShotGeometry.GetCutCosine(firstCenter, secondGhost, secondCenter, pocketCenter);

                    if (secondCut < ShotGeometry.MinimumCutCosine || !ShotGeometry.IsPathClear(table, firstCenter, secondGhost, first, second))
                    {
                        continue;
                    }

                    float firstTravel = Vector2.Distance(firstCenter, secondGhost);
                    float secondTravel = Vector2.Distance(secondCenter, pocketCenter);
                    float firstTolerance = GetStrikeTolerance(table, GetPocketTolerance(table, secondTravel), firstTravel, secondCut);
                    ShotCandidate? candidate = CreateStrike(
                        context,
                        ShotKind.Combo,
                        first,
                        ShotGeometry.GetGhostBall(firstCenter, secondGhost, radius),
                        secondGhost,
                        firstTolerance,
                        firstTravel + secondTravel / secondCut,
                        second,
                        pocket
                    );

                    if (candidate != null)
                    {
                        candidates.Add(candidate);
                    }
                }
            }
        }
    }
}
