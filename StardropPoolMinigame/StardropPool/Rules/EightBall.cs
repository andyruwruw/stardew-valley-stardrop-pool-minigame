using Microsoft.Xna.Framework;
using StardropPool.Enums;
using StardropPool.Players;
using StardropPool.Simulation;

namespace StardropPool.Rules
{
    /// <summary>
    /// Eight ball as described in REVISED-8BALL-RULES.md: claim solids or stripes, clear them, then sink the eight in the called pocket.
    /// </summary>
    class EightBall : IRules
    {
        /// <summary>
        /// Rack order front to back, row by row, with the eight in the middle of the third row.
        /// </summary>
        private static readonly int[] RackOrder = { 1, 9, 2, 10, 8, 3, 11, 4, 12, 5, 13, 6, 14, 7, 15 };

        /// <inheritdoc cref="IRules.CreateRack"/>
        public IList<(int Number, Vector2 Center)> CreateRack(
            Vector2 footSpot,
            float radius
        )
        {
            List<(int, Vector2)> rack = new List<(int, Vector2)>();
            float diameter = radius * 2f + 0.1f;
            float rowStep = diameter * (float)Math.Sqrt(3) / 2f;
            int index = 0;

            for (int row = 0; row < 5; row++)
            {
                for (int slot = 0; slot <= row; slot++)
                {
                    rack.Add((
                        RackOrder[index],
                        new Vector2(
                            footSpot.X + row * rowStep,
                            footSpot.Y + (slot - row / 2f) * diameter
                        )
                    ));
                    index += 1;
                }
            }

            return rack;
        }

        /// <inheritdoc cref="IRules.Judge"/>
        public ShotOutcome Judge(
            ShotContext context,
            ShotSummary shot
        )
        {
            ShotOutcome outcome = new ShotOutcome();
            BallType group = context.ShooterGroup;
            bool onEight = IsOnEightBall(group, context.Remaining);
            bool eightPocketed = shot.Pocketed.Contains(BallNumbers.Eight);
            List<int> objectBalls = shot.Pocketed.Where(number => number != BallNumbers.Eight).ToList();

            // Dropping the eight on the break is not a loss, it goes back on the foot spot.
            if (eightPocketed && context.IsBreak)
            {
                outcome.RespotEightBall = true;
                eightPocketed = false;
            }

            bool illegalPocket = !context.IsBreak
                && BallNumbers.IsAssigned(group)
                && objectBalls.Any(number => BallNumbers.GetGroup(number) != group);
            bool badHit = shot.FirstContact == null
                || !IsLegalTarget(group, shot.FirstContact.Value, context.Remaining)
                || (context.KitchenOnly && shot.FirstContactPosition?.X <= context.HeadStringX);
            bool foul = shot.CueBallPocketed || badHit || illegalPocket;

            if (eightPocketed)
            {
                bool inCalledPocket = shot.PocketedIn.TryGetValue(BallNumbers.Eight, out int pocket) && pocket == context.CalledPocket;
                bool won = onEight && !foul && inCalledPocket;

                outcome.Result = won ? GameResult.ShooterWins : GameResult.ShooterLoses;
                outcome.Events.Add(won ? GameEvent.Win : GameEvent.Loss);
                return outcome;
            }

            if (illegalPocket)
            {
                outcome.Events.Add(GameEvent.IllegalPocket);
            }

            if (foul)
            {
                outcome.IsFoul = true;
                outcome.BallInHand = true;
                outcome.KitchenOnly = context.IsBreak;
                outcome.Events.Add(shot.CueBallPocketed ? GameEvent.Scratch : GameEvent.Foul);
                return outcome;
            }

            // The table stays open after the break, and the first legal pocket after it claims a group.
            if (!context.IsBreak && !BallNumbers.IsAssigned(group) && objectBalls.Count > 0)
            {
                outcome.ClaimedGroup = BallNumbers.GetGroup(objectBalls[0]);
                outcome.Events.Add(GameEvent.ChoseBallType);
            }

            if (objectBalls.Count > 0)
            {
                outcome.Events.Add(GameEvent.BallPocketed);
            }
            else if (shot.NearMisses.Any(number => IsLegalTarget(group, number, context.Remaining)))
            {
                outcome.Events.Add(GameEvent.NearMiss);
            }

            outcome.ContinueTurn = objectBalls.Count > 0;
            return outcome;
        }

        /// <inheritdoc cref="IRules.Apply"/>
        public void Apply(
            ShotOutcome outcome,
            PoolPlayer shooter,
            PoolPlayer opponent
        )
        {
            if (!BallNumbers.IsAssigned(outcome.ClaimedGroup))
            {
                return;
            }

            shooter.SetGroup(outcome.ClaimedGroup);
            opponent.SetGroup(BallNumbers.GetOpposite(outcome.ClaimedGroup));
        }

        /// <inheritdoc cref="IRules.IsLegalTarget"/>
        public bool IsLegalTarget(
            BallType group,
            int number,
            IReadOnlyCollection<int> remaining
        )
        {
            if (number == BallNumbers.Cue)
            {
                return false;
            }

            if (!BallNumbers.IsAssigned(group))
            {
                return number != BallNumbers.Eight;
            }

            if (number == BallNumbers.Eight)
            {
                return IsOnEightBall(group, remaining);
            }

            return BallNumbers.GetGroup(number) == group;
        }

        /// <inheritdoc cref="IRules.IsOnEightBall"/>
        public bool IsOnEightBall(
            BallType group,
            IReadOnlyCollection<int> remaining
        )
        {
            return BallNumbers.IsAssigned(group)
                && remaining.Contains(BallNumbers.Eight)
                && !remaining.Any(number => BallNumbers.GetGroup(number) == group);
        }
    }
}
