using Microsoft.Xna.Framework;
using StardropPool.AI;
using StardropPool.Players;
using StardropPool.Rules;
using StardropPool.Simulation;

namespace StardropPool.Turns
{
    /// <summary>
    /// A computer player at the table: thinks, sweeps the cue to its line, draws back and shoots.
    /// </summary>
    class ComputerTurnController : TurnController
    {
        /// <summary>
        /// Shortest look at the table before acting.
        /// </summary>
        public const int MinimumThinkTicks = 30;

        /// <summary>
        /// Extra look for the most deliberate players.
        /// </summary>
        public const int ThinkTimeTicks = 60;

        /// <summary>
        /// Most random extra think time.
        /// </summary>
        public const int ThinkJitterTicks = 20;

        /// <summary>
        /// Extra think time for the hardest shots.
        /// </summary>
        public const int DifficultShotTicks = 30;

        /// <summary>
        /// Ticks to glide the cue ball to its spot with ball in hand.
        /// </summary>
        public const int PlacementTicks = 40;

        /// <summary>
        /// Ticks to hold before committing to a spot, angle or power.
        /// </summary>
        public const int HoldTicks = 15;

        /// <summary>
        /// Ticks per radian of cue sweep.
        /// </summary>
        public const float SweepTicksPerRadian = 25f;

        /// <summary>
        /// Who is playing.
        /// </summary>
        private readonly ComputerPlayer _player;

        /// <summary>
        /// Plans shots a little each tick.
        /// </summary>
        private readonly ShotPlanner _planner = new ShotPlanner();

        /// <summary>
        /// Chooses a spot for the cue ball a little each tick.
        /// </summary>
        private readonly CueBallPlacer _placer = new CueBallPlacer();

        /// <summary>
        /// Whether a spot is being looked for this turn.
        /// </summary>
        private bool _placing = false;

        /// <summary>
        /// Whether planning has started this turn.
        /// </summary>
        private bool _planning = false;

        /// <summary>
        /// Chosen shot, once planning is done.
        /// </summary>
        private ShotCandidate? _plan;

        /// <summary>
        /// Direction actually played, error included.
        /// </summary>
        private Vector2 _direction;

        /// <summary>
        /// Power actually played, error included.
        /// </summary>
        private float _power;

        /// <summary>
        /// Ticks to think before acting this turn.
        /// </summary>
        private int _thinkTicks;

        /// <summary>
        /// Where the cue ball started and is headed with ball in hand, and the tick the glide began.
        /// </summary>
        private (Vector2 From, Vector2 To, int Start)? _placement;

        /// <summary>
        /// Aim when the sweep began, the tick it began and how long it lasts.
        /// </summary>
        private (Vector2 From, int Start, int Length)? _sweep;

        /// <summary>
        /// Tick the cue reached its power.
        /// </summary>
        private int? _chargedAt;

        /// <summary>
        /// Instantiates a <see cref="ComputerTurnController"/>.
        /// </summary>
        /// <param name="host">The table being played.</param>
        /// <param name="player">Who is playing.</param>
        public ComputerTurnController(
            ITurnHost host,
            ComputerPlayer player
        ) : base(host)
        {
            _player = player;
        }

        /// <inheritdoc cref="TurnController.BeginTurn"/>
        public override void BeginTurn()
        {
            _planning = false;
            _placing = false;
            _plan = null;
            _placement = null;
            _sweep = null;
            _chargedAt = null;
            _thinkTicks = MinimumThinkTicks
                + (int)(_player.GetCurrentTraits().ThinkTime * ThinkTimeTicks)
                + _player.Random.Next(ThinkJitterTicks + 1);
        }

        /// <inheritdoc cref="TurnController.UpdatePlacing"/>
        public override void UpdatePlacing(int ticks)
        {
            if (_placement == null)
            {
                if (!_placing)
                {
                    _placer.Begin(CreateContext(), _player.Random);
                    _placing = true;
                }

                if (!_placer.Step())
                {
                    return;
                }

                _placement = (_host.GetTable().GetCueBall(), _placer.GetResult()!.Value, ticks);
            }

            (Vector2 from, Vector2 to, int start) = _placement.Value;
            float progress = Math.Min(1f, (ticks - start) / (float)PlacementTicks);

            _host.MoveCueBall(Vector2.Lerp(from, to, Ease(progress)));

            if (ticks < start + PlacementTicks + HoldTicks)
            {
                return;
            }

            if (!_host.ConfirmPlacement())
            {
                TableState table = _host.GetTable();

                _host.MoveCueBall(table.FindNearestLegalPlacement(to, _host.GetShotContext().KitchenOnly));
                _host.ConfirmPlacement();
            }
        }

        /// <inheritdoc cref="TurnController.UpdateCalling"/>
        public override void UpdateCalling(int ticks)
        {
            if (!IsPlanReady(ticks))
            {
                return;
            }

            if (_plan!.Pocket >= 0)
            {
                _host.CallPocket(_plan.Pocket);
                return;
            }

            Vector2 eight = _host.GetTable().Balls[BallNumbers.Eight].Position;

            _host.CallPocket(FindPocketNear(eight, float.MaxValue) ?? 0);
        }

        /// <inheritdoc cref="TurnController.UpdateAiming"/>
        public override void UpdateAiming(int ticks)
        {
            if (_plan == null && !IsPlanReady(ticks))
            {
                return;
            }

            if (_sweep == null)
            {
                Vector2 from = _host.GetCue().GetDirection();
                float angle = Math.Abs(ShotGeometry.AngleBetween(from, _direction));

                _sweep = (from, ticks, Math.Max(1, (int)(angle * SweepTicksPerRadian)));
            }

            (Vector2 origin, int start, int length) = _sweep.Value;
            float progress = Math.Min(1f, (ticks - start) / (float)length);

            _host.GetCue().Aim(ShotGeometry.Rotate(origin, ShotGeometry.AngleBetween(origin, _direction) * Ease(progress)));

            if (ticks >= start + length + HoldTicks)
            {
                _host.GetCue().Aim(_direction);
                _host.LockAngle(_power);
            }
        }

        /// <inheritdoc cref="TurnController.UpdateCharging"/>
        public override void UpdateCharging(int ticks)
        {
            if (!_host.GetCue().IsCharged())
            {
                return;
            }

            _chargedAt ??= ticks;

            if (ticks >= _chargedAt.Value + HoldTicks)
            {
                _host.Shoot(_power);
            }
        }

        /// <summary>
        /// What the player knows right now.
        /// </summary>
        private PlanningContext CreateContext()
        {
            ShotContext shot = _host.GetShotContext();

            return new PlanningContext(_host.GetTable().Clone(), _host.GetRules(), shot, _player.GetCurrentTraits());
        }

        /// <summary>
        /// Plans a little more; true once a shot is chosen and the player has thought long enough.
        /// </summary>
        private bool IsPlanReady(int ticks)
        {
            if (_plan != null)
            {
                return true;
            }

            if (!_planning)
            {
                _planner.Begin(CreateContext(), _player.Random);
                _planning = true;
            }

            if (!_planner.Step())
            {
                return false;
            }

            ShotCandidate result = _planner.GetResult()!;
            int extra = (int)((1f - MathHelper.Clamp(result.Chance, 0f, 1f)) * DifficultShotTicks);

            if (ticks < _thinkTicks + extra)
            {
                return false;
            }

            Commit(result);
            return true;
        }

        /// <summary>
        /// Locks in the chosen shot with the player's mistakes applied.
        /// </summary>
        private void Commit(ShotCandidate plan)
        {
            _plan = plan;

            if (plan.Kind == ShotKind.Break)
            {
                _direction = plan.Direction;
                _power = plan.Power;
                return;
            }

            (_direction, _power) = ShotError.Apply(plan.Direction, plan.Power, plan.CueTravel, _player.GetCurrentTraits(), _player.Random);
        }

        /// <summary>
        /// Smooth start and stop for glides and sweeps.
        /// </summary>
        private static float Ease(float progress)
        {
            return progress * progress * (3f - 2f * progress);
        }
    }
}
