using System.Diagnostics;
using Microsoft.Xna.Framework;
using StardropPool.AI.Generators;
using StardropPool.Enums;
using StardropPool.Rules;
using StardropPool.Simulation;

namespace StardropPool.AI
{
    /// <summary>
    /// Chooses a computer player's shot: geometry proposes, simulation checks, a little at a time so frames never hitch.
    /// </summary>
    class ShotPlanner
    {
        /// <summary>
        /// Milliseconds of simulation allowed per tick.
        /// </summary>
        public const double StepBudgetMilliseconds = 4.0;

        /// <summary>
        /// Shot depth needed to consider bank shots.
        /// </summary>
        public const float BankDepth = 0.35f;

        /// <summary>
        /// Shot depth needed to consider combinations.
        /// </summary>
        public const float ComboDepth = 0.55f;

        /// <summary>
        /// Shot depth needed for noisy trials of the best few shots.
        /// </summary>
        public const float TrialDepth = 0.3f;

        /// <summary>
        /// How many of the best pots get noisy trials.
        /// </summary>
        public const int TrialCandidates = 3;

        /// <summary>
        /// Value of a shot that loses the game.
        /// </summary>
        public const float LossPenalty = 2f;

        /// <summary>
        /// Value lost by giving up ball in hand.
        /// </summary>
        public const float FoulPenalty = 0.4f;

        /// <summary>
        /// Shared physics for every lookahead.
        /// </summary>
        private BallSimulator? _simulator;

        /// <summary>
        /// Scores how much a table leaves to shoot at.
        /// </summary>
        private readonly DirectShotGenerator _direct = new DirectShotGenerator();

        /// <summary>
        /// Work still to do, in order.
        /// </summary>
        private readonly Queue<Action> _jobs = new Queue<Action>();

        /// <summary>
        /// Pot candidates being simulated.
        /// </summary>
        private readonly List<ShotCandidate> _pots = new List<ShotCandidate>();

        /// <summary>
        /// Safety candidates being simulated.
        /// </summary>
        private readonly List<ShotCandidate> _safeties = new List<ShotCandidate>();

        /// <summary>
        /// Leave quality found by the clean simulation of each pot.
        /// </summary>
        private readonly Dictionary<ShotCandidate, float> _leaves = new Dictionary<ShotCandidate, float>();

        /// <summary>
        /// What the planner knows.
        /// </summary>
        private PlanningContext? _context;

        /// <summary>
        /// Source of randomness.
        /// </summary>
        private Random _random = new Random();

        /// <summary>
        /// Shot chosen once planning is done.
        /// </summary>
        private ShotCandidate? _result;

        /// <summary>
        /// Whether the trial stage has been queued.
        /// </summary>
        private bool _trialsQueued = false;

        /// <summary>
        /// Starts planning a shot.
        /// </summary>
        /// <param name="context">What the planner knows; its table is not changed.</param>
        /// <param name="random">Source of randomness for trials and the break.</param>
        public void Begin(
            PlanningContext context,
            Random random
        )
        {
            _context = context;
            _random = random;
            _simulator = new BallSimulator();
            _jobs.Clear();
            _pots.Clear();
            _safeties.Clear();
            _leaves.Clear();
            _result = null;
            _trialsQueued = false;

            if (context.Shot.IsBreak)
            {
                _result = CreateBreak(context);
                return;
            }

            Generate(context);
        }

        /// <summary>
        /// Does up to one tick's worth of planning.
        /// </summary>
        /// <returns>Whether a shot has been chosen.</returns>
        public bool Step()
        {
            if (_result != null || _context == null)
            {
                return true;
            }

            Stopwatch watch = Stopwatch.StartNew();

            while (watch.Elapsed.TotalMilliseconds < StepBudgetMilliseconds)
            {
                if (_jobs.Count > 0)
                {
                    _jobs.Dequeue()();
                    continue;
                }

                if (!_trialsQueued)
                {
                    _trialsQueued = true;
                    QueueTrials(_context);
                    continue;
                }

                _result = Select(_context);
                return true;
            }

            return false;
        }

        /// <summary>
        /// The chosen shot, once <see cref="Step"/> has returned true.
        /// </summary>
        public ShotCandidate? GetResult()
        {
            return _result;
        }

        /// <summary>
        /// Generators the traits unlock, the plain pot always first.
        /// </summary>
        private IEnumerable<ShotCandidateGenerator> GetPotGenerators(SkillTraits traits)
        {
            yield return _direct;

            if (traits.ShotDepth >= BankDepth)
            {
                yield return new BankShotGenerator();
            }

            if (traits.ShotDepth >= ComboDepth)
            {
                yield return new ComboShotGenerator();
            }
        }

        /// <summary>
        /// Queues each generator as its own job, then the pick of the most promising for clean simulation.
        /// </summary>
        private void Generate(PlanningContext context)
        {
            SkillTraits traits = context.Traits;
            List<ShotCandidate> pots = new List<ShotCandidate>();
            List<ShotCandidate> safeties = new List<ShotCandidate>();

            foreach (ShotCandidateGenerator generator in GetPotGenerators(traits))
            {
                _jobs.Enqueue(() => generator.Generate(context, pots));
            }

            int safetyCount = (int)Math.Round(traits.SafetyPlay * traits.ShotDepth * 8f);

            if (safetyCount > 0)
            {
                _jobs.Enqueue(() => new SafetyShotGenerator().Generate(context, safeties));
            }

            _jobs.Enqueue(() =>
            {
                int potCount = 1 + (int)Math.Round(traits.ShotDepth * 5f);

                _pots.AddRange(pots.OrderByDescending(candidate => candidate.Chance).Take(potCount));
                _safeties.AddRange(safeties.OrderBy(candidate => candidate.CueTravel).Take(safetyCount));

                foreach (ShotCandidate pot in _pots)
                {
                    _jobs.Enqueue(() => EvaluatePot(context, pot));
                }

                foreach (ShotCandidate safety in _safeties)
                {
                    _jobs.Enqueue(() => EvaluateSafety(context, safety));
                }
            });
        }

        /// <summary>
        /// Plays a shot out on a copy of the table.
        /// </summary>
        private (TableState Table, ShotSummary Summary, ShotOutcome Outcome) Simulate(
            PlanningContext context,
            ShotCandidate candidate,
            Vector2 direction,
            float power
        )
        {
            TableState table = context.Table.Clone();

            table.Balls[BallNumbers.Cue].Velocity = direction * power * PowerCalculator.MaximumSpeed;

            ShotSummary summary = _simulator!.Run(table);
            ShotOutcome outcome = context.Rules.Judge(GetShotContext(context, candidate), summary);

            return (table, summary, outcome);
        }

        /// <summary>
        /// The situation a candidate would be judged in, calling its pocket when on the eight.
        /// </summary>
        private static ShotContext GetShotContext(
            PlanningContext context,
            ShotCandidate candidate
        )
        {
            return context.IsOnEightBall() && candidate.Pocket >= 0
                ? context.Shot.WithCalledPocket(candidate.Pocket)
                : context.Shot;
        }

        /// <summary>
        /// Whether a simulated pot did what it set out to.
        /// </summary>
        private static bool IsSuccess(
            ShotCandidate candidate,
            ShotSummary summary,
            ShotOutcome outcome
        )
        {
            if (outcome.Result == GameResult.ShooterWins)
            {
                return true;
            }

            return !outcome.IsFoul
                && outcome.Result == GameResult.None
                && summary.PocketedIn.TryGetValue(candidate.Pocketing, out int pocket)
                && pocket == candidate.Pocket;
        }

        /// <summary>
        /// Best chance the given group has from a table, after a shot.
        /// </summary>
        private float GetLeave(
            PlanningContext context,
            TableState table,
            BallType group
        )
        {
            ShotContext next = new ShotContext
            {
                ShooterGroup = group,
                Remaining = table.GetRemaining(),
                HeadStringX = context.Shot.HeadStringX,
            };

            return _direct.GetBestChance(new PlanningContext(table, context.Rules, next, context.Traits));
        }

        /// <summary>
        /// Group the shooter has after a shot, including one just claimed.
        /// </summary>
        private static BallType GetGroupAfter(
            PlanningContext context,
            ShotOutcome outcome
        )
        {
            return BallNumbers.IsAssigned(outcome.ClaimedGroup) ? outcome.ClaimedGroup : context.Shot.ShooterGroup;
        }

        /// <summary>
        /// Clean simulation of a pot: does it drop, and what does it leave.
        /// </summary>
        private void EvaluatePot(
            PlanningContext context,
            ShotCandidate candidate
        )
        {
            (TableState table, ShotSummary summary, ShotOutcome outcome) = Simulate(context, candidate, candidate.Direction, candidate.Power);

            if (outcome.Result == GameResult.ShooterLoses)
            {
                candidate.Value = -LossPenalty;
                return;
            }

            if (outcome.IsFoul)
            {
                candidate.Value = candidate.Chance * 0.1f - FoulPenalty;
                return;
            }

            if (!IsSuccess(candidate, summary, outcome))
            {
                candidate.Value = candidate.Chance * 0.25f;
                return;
            }

            float leave = outcome.Result == GameResult.ShooterWins ? 1f : GetLeave(context, table, GetGroupAfter(context, outcome));

            _leaves[candidate] = leave;
            candidate.Value = candidate.Chance * (1f + context.Traits.PositionPlay * 0.6f * leave);
        }

        /// <summary>
        /// Clean simulation of a safety: legal, and how little it leaves the opponent.
        /// </summary>
        private void EvaluateSafety(
            PlanningContext context,
            ShotCandidate candidate
        )
        {
            (TableState table, ShotSummary summary, ShotOutcome outcome) = Simulate(context, candidate, candidate.Direction, candidate.Power);

            if (outcome.IsFoul || outcome.Result != GameResult.None)
            {
                candidate.Value = -1f;
                return;
            }

            BallType group = GetGroupAfter(context, outcome);
            BallType opponentGroup = BallNumbers.IsAssigned(group) ? BallNumbers.GetOpposite(group) : BallType.Any;
            float opponentChance = GetLeave(context, table, opponentGroup);

            // A safety that happens to pot a ball keeps the table, which is even better.
            candidate.Value = outcome.ContinueTurn
                ? 0.5f
                : context.Traits.SafetyPlay * (1f - opponentChance) * 0.5f;
        }

        /// <summary>
        /// Queues noisy trials of the best few pots, if the traits allow.
        /// </summary>
        private void QueueTrials(PlanningContext context)
        {
            if (context.Traits.ShotDepth < TrialDepth)
            {
                return;
            }

            int trials = 2 + (int)Math.Round(context.Traits.ShotDepth * 6f);

            foreach (ShotCandidate candidate in _pots.Where(pot => pot.Value > 0f).OrderByDescending(pot => pot.Value).Take(TrialCandidates).ToList())
            {
                TrialResults results = new TrialResults();

                for (int trial = 0; trial < trials; trial++)
                {
                    _jobs.Enqueue(() => RunTrial(context, candidate, results));
                }

                _jobs.Enqueue(() => ScoreTrials(context, candidate, results));
            }
        }

        /// <summary>
        /// One noisy attempt at a pot.
        /// </summary>
        private void RunTrial(
            PlanningContext context,
            ShotCandidate candidate,
            TrialResults results
        )
        {
            (Vector2 direction, float power) = ShotError.Apply(candidate.Direction, candidate.Power, candidate.CueTravel, context.Traits, _random);
            (TableState _, ShotSummary summary, ShotOutcome outcome) = Simulate(context, candidate, direction, power);

            results.Count += 1;

            if (outcome.Result == GameResult.ShooterLoses)
            {
                results.Losses += 1;
            }
            else if (outcome.IsFoul)
            {
                results.Fouls += 1;
            }
            else if (IsSuccess(candidate, summary, outcome))
            {
                results.Successes += 1;
            }
        }

        /// <summary>
        /// Replaces a pot's geometric chance with its trial record.
        /// </summary>
        private void ScoreTrials(
            PlanningContext context,
            ShotCandidate candidate,
            TrialResults results
        )
        {
            if (results.Count == 0)
            {
                return;
            }

            float success = results.Successes / (float)results.Count;
            float fouls = results.Fouls / (float)results.Count;
            float losses = results.Losses / (float)results.Count;
            float leave = _leaves.TryGetValue(candidate, out float found) ? found : 0f;

            candidate.Value = success * (1f + context.Traits.PositionPlay * 0.6f * leave)
                - fouls * FoulPenalty
                - losses * LossPenalty;
        }

        /// <summary>
        /// Picks the best simulated shot, leaning toward pots for confident players.
        /// </summary>
        private ShotCandidate Select(PlanningContext context)
        {
            float boldness = 0.7f + 0.6f * context.Traits.Confidence;
            ShotCandidate? best = null;
            float bestValue = float.MinValue;

            foreach (ShotCandidate pot in _pots)
            {
                float value = pot.Value > 0f ? pot.Value * boldness : pot.Value;

                if (value > bestValue)
                {
                    best = pot;
                    bestValue = value;
                }
            }

            foreach (ShotCandidate safety in _safeties)
            {
                if (safety.Value > bestValue)
                {
                    best = safety;
                    bestValue = safety.Value;
                }
            }

            if (best == null || bestValue <= 0f)
            {
                return CreateFallback(context) ?? best ?? CreateBlind(context);
            }

            return best;
        }

        /// <summary>
        /// Hits the opening shot into the front of the rack.
        /// </summary>
        private ShotCandidate CreateBreak(PlanningContext context)
        {
            TableState table = context.Table;
            Vector2 cue = table.GetCueBall();
            int front = context.Shot.Remaining
                .OrderBy(number => Vector2.DistanceSquared(cue, table.Balls[number].Position))
                .First();
            Vector2 direction = Vector2.Normalize(table.Balls[front].Position - cue);
            float wobble = ShotError.NextGaussian(_random) * MathHelper.Lerp(0.02f, 0.004f, context.Traits.BreakStrength);

            return new ShotCandidate
            {
                Kind = ShotKind.Break,
                Target = front,
                Pocketing = front,
                Direction = ShotGeometry.Rotate(direction, wobble),
                Power = 0.75f + 0.25f * context.Traits.BreakStrength,
                CueTravel = Vector2.Distance(cue, table.Balls[front].Position),
            };
        }

        /// <summary>
        /// Least bad legal hit when nothing pots: the nearest legal ball with a clear line, struck softly.
        /// </summary>
        private static ShotCandidate? CreateFallback(PlanningContext context)
        {
            TableState table = context.Table;
            Vector2 cue = table.GetCueBall();

            foreach (int number in context.Shot.Remaining.OrderBy(number => Vector2.DistanceSquared(cue, table.Balls[number].Position)))
            {
                if (!context.IsLegalFirstContact(number))
                {
                    continue;
                }

                Vector2 target = table.Balls[number].Position;
                Vector2 approach = target - Vector2.Normalize(target - cue) * table.BallRadius * 2f;

                if (!ShotGeometry.IsPathClear(table, cue, approach, BallNumbers.Cue, number))
                {
                    continue;
                }

                return new ShotCandidate
                {
                    Kind = ShotKind.Fallback,
                    Target = number,
                    Pocketing = number,
                    Direction = Vector2.Normalize(target - cue),
                    Power = 0.35f,
                    CueTravel = Vector2.Distance(cue, target),
                };
            }

            return null;
        }

        /// <summary>
        /// Aims straight at the nearest legal ball even though something is in the way.
        /// </summary>
        private static ShotCandidate CreateBlind(PlanningContext context)
        {
            TableState table = context.Table;
            Vector2 cue = table.GetCueBall();
            int? nearest = context.Shot.Remaining
                .Where(number => context.Rules.IsLegalTarget(context.Shot.ShooterGroup, number, context.Shot.Remaining))
                .OrderBy(number => Vector2.DistanceSquared(cue, table.Balls[number].Position))
                .Select(number => (int?)number)
                .FirstOrDefault();
            Vector2 direction = nearest == null ? Vector2.UnitX : table.Balls[nearest.Value].Position - cue;

            return new ShotCandidate
            {
                Kind = ShotKind.Fallback,
                Target = nearest ?? BallNumbers.Cue,
                Pocketing = nearest ?? BallNumbers.Cue,
                Direction = direction == Vector2.Zero ? Vector2.UnitX : Vector2.Normalize(direction),
                Power = 0.5f,
                CueTravel = direction.Length(),
            };
        }

        /// <summary>
        /// Tally of noisy trials for one candidate.
        /// </summary>
        private class TrialResults
        {
            public int Count;

            public int Successes;

            public int Fouls;

            public int Losses;
        }
    }
}
