using Microsoft.Xna.Framework;
using StardropPool.Simulation;

namespace StardropPool.AI.Generators
{
    /// <summary>
    /// Object ball off one rail into a pocket.
    /// </summary>
    class BankShotGenerator : ShotCandidateGenerator
    {
        /// <summary>
        /// Share of the direct tolerance a bank keeps, since rails add error.
        /// </summary>
        public const float ToleranceShare = 0.6f;

        /// <inheritdoc cref="ShotCandidateGenerator.Generate"/>
        public override void Generate(
            PlanningContext context,
            List<ShotCandidate> candidates
        )
        {
            TableState table = context.Table;
            Vector2 topLeft = table.Playfield.GetAnchor();
            float radius = table.BallRadius;
            (float Line, bool Vertical)[] rails =
            {
                (topLeft.X + radius, true),
                (topLeft.X + table.Playfield.GetWidth() - radius, true),
                (topLeft.Y + radius, false),
                (topLeft.Y + table.Playfield.GetHeight() - radius, false),
            };

            foreach ((int ball, int pocket) in GetPotTargets(context))
            {
                if (!context.IsLegalFirstContact(ball))
                {
                    continue;
                }

                Vector2 target = table.Balls[ball].Position;
                Vector2 pocketCenter = table.Pockets[pocket];

                foreach ((float line, bool vertical) in rails)
                {
                    Vector2? bank = ShotGeometry.GetBankPoint(target, pocketCenter, line, vertical);

                    if (bank == null || IsNearPocket(table, bank.Value) || !CanEnterPocket(table, bank.Value, pocket))
                    {
                        continue;
                    }

                    if (!ShotGeometry.IsPathClear(table, target, bank.Value, ball) || !ShotGeometry.IsPathClear(table, bank.Value, pocketCenter, ball))
                    {
                        continue;
                    }

                    float travel = Vector2.Distance(target, bank.Value) + Vector2.Distance(bank.Value, pocketCenter);
                    ShotCandidate? candidate = CreateStrike(
                        context,
                        ShotKind.Bank,
                        ball,
                        ShotGeometry.GetGhostBall(target, bank.Value, radius),
                        bank.Value,
                        GetPocketTolerance(table, travel) * ToleranceShare,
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
        }

        /// <summary>
        /// Whether a rail point is in a pocket's mouth, where there is no cushion to bank off.
        /// </summary>
        private static bool IsNearPocket(
            TableState table,
            Vector2 point
        )
        {
            float reach = table.PocketRadius + table.BallRadius * 2f;

            return table.Pockets.Any(pocket => Vector2.DistanceSquared(pocket, point) < reach * reach);
        }
    }
}
