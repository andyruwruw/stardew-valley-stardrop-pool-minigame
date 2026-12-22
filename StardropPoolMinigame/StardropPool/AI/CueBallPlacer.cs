using System.Diagnostics;
using Microsoft.Xna.Framework;
using StardropPool.AI.Generators;
using StardropPool.Simulation;

namespace StardropPool.AI
{
    /// <summary>
    /// Chooses where a computer player puts the cue ball with ball in hand, a few spots per tick.
    /// </summary>
    class CueBallPlacer
    {
        /// <summary>
        /// Grid spacing for candidate spots, in ball diameters.
        /// </summary>
        public const float GridSpacing = 1.5f;

        /// <summary>
        /// Scores how good a spot is.
        /// </summary>
        private readonly DirectShotGenerator _direct = new DirectShotGenerator();

        /// <summary>
        /// Spots still to score.
        /// </summary>
        private readonly Queue<Vector2> _pending = new Queue<Vector2>();

        /// <summary>
        /// Scored spots.
        /// </summary>
        private readonly List<(Vector2 Spot, float Chance)> _scored = new List<(Vector2, float)>();

        /// <summary>
        /// Copy of the table the cue ball is moved around on.
        /// </summary>
        private TableState? _table;

        /// <summary>
        /// What the planner knows, pointed at <see cref="_table"/>.
        /// </summary>
        private PlanningContext? _probe;

        /// <summary>
        /// Source of randomness.
        /// </summary>
        private Random _random = new Random();

        /// <summary>
        /// Chosen spot, once scoring is done.
        /// </summary>
        private Vector2? _result;

        /// <summary>
        /// Starts looking for a spot.
        /// </summary>
        /// <param name="context">What the planner knows; the cue ball's position is ignored.</param>
        /// <param name="random">Source of randomness.</param>
        public void Begin(
            PlanningContext context,
            Random random
        )
        {
            _random = random;
            _result = null;
            _pending.Clear();
            _scored.Clear();
            _table = context.Table.Clone();
            _table.Balls[BallNumbers.Cue].IsPocketed = false;
            _probe = new PlanningContext(_table, context.Rules, context.Shot, context.Traits);

            bool kitchenOnly = context.Shot.KitchenOnly;
            Vector2 topLeft = _table.Playfield.GetAnchor();
            float step = _table.BallRadius * 2f * GridSpacing;
            float right = kitchenOnly ? _table.HeadStringX : topLeft.X + _table.Playfield.GetWidth();
            float bottom = topLeft.Y + _table.Playfield.GetHeight() - _table.BallRadius;

            for (float x = topLeft.X + _table.BallRadius; x <= right; x += step)
            {
                for (float y = topLeft.Y + _table.BallRadius; y <= bottom; y += step)
                {
                    Vector2 spot = new Vector2(x, y);

                    if (_table.IsPlacementLegal(spot, kitchenOnly))
                    {
                        _pending.Enqueue(spot);
                    }
                }
            }
        }

        /// <summary>
        /// Scores spots for up to one tick's budget.
        /// </summary>
        /// <returns>Whether a spot has been chosen.</returns>
        public bool Step()
        {
            if (_result != null || _table == null || _probe == null)
            {
                return true;
            }

            Stopwatch watch = Stopwatch.StartNew();

            while (_pending.Count > 0 && watch.Elapsed.TotalMilliseconds < ShotPlanner.StepBudgetMilliseconds)
            {
                Vector2 spot = _pending.Dequeue();

                _table.Balls[BallNumbers.Cue].Position = spot;
                _scored.Add((spot, _direct.GetBestChance(_probe)));
            }

            if (_pending.Count > 0)
            {
                return false;
            }

            _result = Choose(_probe.Traits);
            return true;
        }

        /// <summary>
        /// The chosen spot, once <see cref="Step"/> has returned true.
        /// </summary>
        public Vector2? GetResult()
        {
            return _result;
        }

        /// <summary>
        /// Picks among the best spots; less thorough players settle for one of the better spots rather than the best.
        /// </summary>
        private Vector2 Choose(SkillTraits traits)
        {
            if (_scored.Count == 0)
            {
                return _table!.FindNearestLegalPlacement(
                    new Vector2(_table.HeadStringX, _table.Playfield.GetCenterY()),
                    _probe!.Shot.KitchenOnly
                );
            }

            int choices = 1 + (int)Math.Round((1f - traits.ShotDepth) * 4f);
            List<(Vector2 Spot, float Chance)> best = _scored.OrderByDescending(spot => spot.Chance).Take(choices).ToList();

            return best[_random.Next(best.Count)].Spot;
        }
    }
}
