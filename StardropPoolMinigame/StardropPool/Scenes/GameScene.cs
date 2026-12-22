using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Controls;
using MinigameFramework.Entities;
using MinigameFramework.Entities.Popups;
using MinigameFramework.Entities.UI;
using MinigameFramework.Entities.UI.Text;
using MinigameFramework.Enums;
using MinigameFramework.Utilities;
using StardewValley;
using StardropPool.AI;
using StardropPool.AI.Modifiers;
using StardropPool.Constants;
using StardropPool.Data;
using StardropPool.Entities.Game;
using StardropPool.Entities.Game.Table;
using StardropPool.Entities.Popups;
using StardropPool.Enums;
using StardropPool.Personality;
using StardropPool.Players;
using StardropPool.Rules;
using StardropPool.Simulation;
using StardropPool.Turns;

namespace StardropPool.Scenes
{
    /// <summary>
    /// A game of pool against a townsperson.
    /// </summary>
    class GameScene : PoolScene, ITurnHost, ISimulationListener
    {
        /// <summary>
        /// Ticks to linger on the final table before the summary.
        /// </summary>
        public const int GameOverTicks = 120;

        /// <summary>
        /// Top of the status line.
        /// </summary>
        public const float StatusTop = 6f;

        /// <summary>
        /// Top of event popups such as scratches.
        /// </summary>
        public const float EventPopupTop = 90f;

        /// <summary>
        /// Top of whose turn popups.
        /// </summary>
        public const float TurnPopupTop = 110f;

        /// <summary>
        /// Balls in a row that count as a run.
        /// </summary>
        public const int RunLength = 3;

        /// <summary>
        /// Choices made before the game.
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// Rule set judging shots.
        /// </summary>
        private readonly IRules _rules = new EightBall();

        /// <summary>
        /// Shared source of randomness for the game.
        /// </summary>
        private readonly Random _random = new Random();

        /// <summary>
        /// The person playing.
        /// </summary>
        private readonly PoolPlayer _human;

        /// <summary>
        /// The townsperson being played.
        /// </summary>
        private readonly ComputerPlayer _computer;

        /// <summary>
        /// Drives the person's turns.
        /// </summary>
        private readonly HumanTurnController _humanController;

        /// <summary>
        /// Drives the townsperson's turns.
        /// </summary>
        private readonly ComputerTurnController _computerController;

        /// <summary>
        /// Moves the balls.
        /// </summary>
        private readonly BallSimulator _simulator = new BallSimulator();

        /// <summary>
        /// Ball entities indexed by number, the cue ball first.
        /// </summary>
        private readonly Ball[] _balls = new Ball[BallNumbers.Highest + 1];

        /// <summary>
        /// Pocket rings shown while calling the eight.
        /// </summary>
        private readonly List<PocketMarker> _pocketMarkers = new List<PocketMarker>();

        /// <summary>
        /// Popups by the event they announce.
        /// </summary>
        private readonly Dictionary<string, Popup> _popups = new Dictionary<string, Popup>();

        /// <summary>
        /// Player whose turn it is.
        /// </summary>
        private PoolPlayer _current;

        /// <summary>
        /// Where the current turn is.
        /// </summary>
        private TurnState _turnState = TurnState.Start;

        /// <summary>
        /// Ticks spent in the current turn state.
        /// </summary>
        private int _stateTicks = 0;

        /// <summary>
        /// Physical state of every ball, the source of truth the entities follow.
        /// </summary>
        private TableState? _state;

        /// <summary>
        /// Events from the shot in progress.
        /// </summary>
        private ShotSummary _shot = new ShotSummary();

        /// <summary>
        /// Situation the shot in progress was taken in.
        /// </summary>
        private ShotContext _shotContext = new ShotContext();

        /// <summary>
        /// Whether the opening shot has been taken.
        /// </summary>
        private bool _hasBroken = false;

        /// <summary>
        /// Whether the current shooter places the cue ball by hand.
        /// </summary>
        private bool _ballInHand = false;

        /// <summary>
        /// Whether ball in hand is limited to the kitchen and the first hit must be beyond the head string.
        /// </summary>
        private bool _kitchenOnly = false;

        /// <summary>
        /// Pocket called for the eight this shot.
        /// </summary>
        private int? _calledPocket;

        /// <summary>
        /// Balls dropped in a row by the current shooter.
        /// </summary>
        private int _run = 0;

        /// <summary>
        /// Set once someone wins.
        /// </summary>
        private PoolPlayer? _winner;

        /// <summary>
        /// Whether this game's result has been written to the farmer's record.
        /// </summary>
        private bool _recorded = false;

        /// <summary>
        /// The table, built in <see cref="InitializeEntities"/>.
        /// </summary>
        private Table? _table;

        /// <summary>
        /// The cue stick.
        /// </summary>
        private Cue? _cue;

        /// <summary>
        /// Whose turn and which group, at the top of the screen.
        /// </summary>
        private Text? _status;

        /// <summary>
        /// Line marking the kitchen during ball in hand after a break foul.
        /// </summary>
        private Solid? _headString;

        /// <summary>
        /// Opponent's reactions during play.
        /// </summary>
        private OpponentPersonality? _personality;

        /// <summary>
        /// Instantiates a <see cref="GameScene"/>.
        /// </summary>
        /// <param name="settings">Choices made before the game.</param>
        public GameScene(GameSettings settings) : base()
        {
            OpponentProfile opponent = settings.Opponent;
            SkillTraits traits = OpponentTraitResolver.Resolve(
                opponent,
                ModConfig.Current.Difficulty,
                RecordStore.Get(opponent)
            );

            _settings = settings;
            _human = new PoolPlayer(Game1.player.Name, true);
            _computer = new ComputerPlayer(opponent, traits, _random);
            _humanController = new HumanTurnController(this);
            _computerController = new ComputerTurnController(this, _computer);
            _current = _random.Next(2) == 0 ? _human : _computer;

            Sounds.PlayMusic(opponent.Theme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "game-scene";
        }

        /// <inheritdoc cref="IScene.HandleClick"/>
        public override void HandleClick(
            int x,
            int y
        )
        {
            base.HandleClick(x, y);

            if (_current.IsHuman() && _state != null)
            {
                _humanController.HandleClick(_turnState);
            }
        }

        /// <inheritdoc cref="IScene.HandleRightClick"/>
        public override void HandleRightClick(
            int x,
            int y
        )
        {
            base.HandleRightClick(x, y);

            if (_current.IsHuman() && _state != null)
            {
                _humanController.HandleRightClick(_turnState);
            }
        }

        /// <inheritdoc cref="IScene.HandleQuit"/>
        public override void HandleQuit()
        {
            base.HandleQuit();
            RecordResult(false);
        }

        /// <inheritdoc cref="IScene.Update"/>
        public override void Update(GameTime time)
        {
            base.Update(time);

            if (_state == null || _cue == null)
            {
                return;
            }

            _stateTicks += 1;

            switch (_turnState)
            {
                case TurnState.Start:
                    StartTurn();
                    break;
                case TurnState.PlacingBall:
                    GetController().UpdatePlacing(_stateTicks);
                    break;
                case TurnState.CallingPocket:
                    GetController().UpdateCalling(_stateTicks);
                    break;
                case TurnState.SelectingAngle:
                    GetController().UpdateAiming(_stateTicks);
                    break;
                case TurnState.SelectingPower:
                    GetController().UpdateCharging(_stateTicks);
                    break;
                case TurnState.MovingBalls:
                    _simulator.Step(_state, _shot, this);
                    SyncBalls();

                    if (!_state.IsMoving())
                    {
                        SetTurnState(TurnState.Results);
                    }
                    break;
                case TurnState.Results:
                    UpdateResults();
                    break;
            }
        }

        /// <inheritdoc cref="ITurnHost.GetCue"/>
        public Cue GetCue()
        {
            return _cue!;
        }

        /// <inheritdoc cref="ITurnHost.GetTable"/>
        public TableState GetTable()
        {
            return _state!;
        }

        /// <inheritdoc cref="ITurnHost.GetRules"/>
        public IRules GetRules()
        {
            return _rules;
        }

        /// <inheritdoc cref="ITurnHost.GetShotContext"/>
        public ShotContext GetShotContext()
        {
            return new ShotContext
            {
                ShooterGroup = _current.GetGroup(),
                Remaining = _state!.GetRemaining(),
                IsBreak = !_hasBroken,
                KitchenOnly = _kitchenOnly,
                HeadStringX = _state.HeadStringX,
                CalledPocket = _calledPocket,
            };
        }

        /// <inheritdoc cref="ITurnHost.MoveCueBall"/>
        public void MoveCueBall(Vector2 point)
        {
            if (_turnState != TurnState.PlacingBall)
            {
                return;
            }

            Vector2 spot = _state!.ClampToPlacementArea(point, _kitchenOnly);

            _state.Balls[BallNumbers.Cue].Position = spot;
            _balls[BallNumbers.Cue].SetFlashing(!_state.IsPlacementLegal(spot, _kitchenOnly));
            SyncBalls();
        }

        /// <inheritdoc cref="ITurnHost.ConfirmPlacement"/>
        public bool ConfirmPlacement()
        {
            if (_turnState != TurnState.PlacingBall)
            {
                return false;
            }

            if (!_state!.IsPlacementLegal(_state.GetCueBall(), _kitchenOnly))
            {
                Sounds.PlaySound(SoundConstants.Scratch);
                return false;
            }

            _balls[BallNumbers.Cue].SetFlashing(false);
            Sounds.PlaySound(SoundConstants.CueLockAngle);
            BeginShotSelection();

            return true;
        }

        /// <inheritdoc cref="ITurnHost.HoverPocket"/>
        public void HoverPocket(int? pocket)
        {
            if (_turnState != TurnState.CallingPocket)
            {
                return;
            }

            for (int index = 0; index < _pocketMarkers.Count; index++)
            {
                _pocketMarkers[index].SetTint(index == pocket ? PocketMarker.Hovered : PocketMarker.Idle);
            }
        }

        /// <inheritdoc cref="ITurnHost.CallPocket"/>
        public void CallPocket(int pocket)
        {
            if (_turnState != TurnState.CallingPocket)
            {
                return;
            }

            _calledPocket = pocket;

            for (int index = 0; index < _pocketMarkers.Count; index++)
            {
                _pocketMarkers[index].SetTint(index == pocket ? PocketMarker.Called : null);
            }

            Sounds.PlaySound(SoundConstants.CueLockAngle);
            BeginAiming();
        }

        /// <inheritdoc cref="ITurnHost.LockAngle"/>
        public void LockAngle(float? targetPower)
        {
            if (_turnState != TurnState.SelectingAngle)
            {
                return;
            }

            _cue!.BeginCharging(targetPower);
            Sounds.PlaySound(SoundConstants.CueLockAngle);
            SetTurnState(TurnState.SelectingPower);
        }

        /// <inheritdoc cref="ITurnHost.UnlockAngle"/>
        public void UnlockAngle()
        {
            if (_turnState != TurnState.SelectingPower)
            {
                return;
            }

            _cue!.BeginAiming(_state!.GetCueBall());
            SetTurnState(TurnState.SelectingAngle);
        }

        /// <inheritdoc cref="ITurnHost.Shoot"/>
        public void Shoot(float power)
        {
            if (_turnState != TurnState.SelectingPower)
            {
                return;
            }

            Sounds.PlaySound(SoundConstants.CueLockPower);
            Sounds.PlaySound(SoundConstants.CueStrike);

            _shotContext = GetShotContext();
            _state!.Balls[BallNumbers.Cue].Velocity = _cue!.GetDirection() * Math.Max(power, PowerCalculator.MinimumPower) * GameConstants.Cue.StrikingSpeed;
            _cue.Hide();
            _shot = new ShotSummary();
            _hasBroken = true;
            SetTurnState(TurnState.MovingBalls);
        }

        /// <inheritdoc cref="ISimulationListener.OnCollision"/>
        public void OnCollision()
        {
            Sounds.PlaySound(SoundConstants.BallsColliding);
        }

        /// <inheritdoc cref="ISimulationListener.OnBounce"/>
        public void OnBounce(float speed)
        {
            Sounds.PlaySound(SoundConstants.BallBounce);
        }

        /// <inheritdoc cref="ISimulationListener.OnPocketed"/>
        public void OnPocketed(int number)
        {
            Sounds.PlaySound(number == BallNumbers.Cue ? SoundConstants.Scratch : SoundConstants.BallPocketed);
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            List<IEntity> entities = new List<IEntity>();

            _table = new Table(
                options: new EntityOptions
                {
                    Key = "table",
                    Anchor = Table.GetDefaultAnchor(),
                    LayerDepth = 0.0020f,
                },
                type: _settings.TableType
            );
            entities.Add(_table);

            BallState[] states = new BallState[BallNumbers.Highest + 1];

            states[BallNumbers.Cue] = new BallState(BallNumbers.Cue, _table.GetHeadSpot());

            foreach ((int number, Vector2 center) in _rules.CreateRack(_table.GetFootSpot(), GameConstants.Ball.Radius))
            {
                states[number] = new BallState(number, center);
            }

            _state = new TableState(states, _table.GetPlayfield(), _table.GetPockets(), _table.GetHeadSpot().X);

            for (int number = 0; number < states.Length; number++)
            {
                _balls[number] = CreateBall(number, states[number].Position);
                entities.Add(_balls[number]);
            }

            for (int pocket = 0; pocket < _state.Pockets.Count; pocket++)
            {
                PocketMarker marker = new PocketMarker(
                    _state.Pockets[pocket],
                    new EntityOptions
                    {
                        Key = $"pocket-marker-{pocket}",
                        LayerDepth = 0.0090f,
                    }
                );

                _pocketMarkers.Add(marker);
                entities.Add(marker);
            }

            _headString = new Solid(
                Color.Transparent,
                new EntityOptions
                {
                    Key = "head-string",
                    Position = Position.Absolute,
                    Anchor = new Vector2(_state.HeadStringX, _state.Playfield.GetAnchor().Y),
                    Width = 1f,
                    Height = _state.Playfield.GetHeight(),
                    LayerDepth = 0.0055f,
                }
            );
            entities.Add(_headString);

            _cue = new Cue(
                options: new EntityOptions
                {
                    Key = "cue",
                    LayerDepth = 0.0100f,
                }
            );
            entities.Add(_cue);

            _status = CreateCenteredText("status", "", StatusTop);
            entities.Add(_status);

            ReactionBubble bubble = new ReactionBubble(_settings.Opponent.Npc);

            _personality = new OpponentPersonality(_settings.Opponent, bubble, _random);
            entities.Add(bubble);

            AddPopup(entities, "your-turn", new YourTurnPopup(), TurnPopupTop);
            AddPopup(entities, "opponent-turn", new OpponentTurnPopup(), TurnPopupTop);
            AddPopup(entities, "scratch", new ScratchPopup(), EventPopupTop);
            AddPopup(entities, "foul", new FoulPopup(), EventPopupTop);
            AddPopup(entities, "ball-pocketed", new BallPocketedPopup(), EventPopupTop);
            AddPopup(entities, "victory", new VictoryPopup(lifetime: 0), EventPopupTop);
            AddPopup(entities, "defeat", new DefeatPopup(lifetime: 0), EventPopupTop);

            return entities;
        }

        /// <summary>
        /// Registers a popup centered on the screen.
        /// </summary>
        private void AddPopup(
            List<IEntity> entities,
            string name,
            Popup popup,
            float top
        )
        {
            CenterHorizontally(popup, top);
            _popups[name] = popup;
            entities.Add(popup);
        }

        /// <summary>
        /// Creates a table ball centered on a point.
        /// </summary>
        private static Ball CreateBall(
            int number,
            Vector2 center
        )
        {
            Ball ball = new Ball(
                options: new EntityOptions
                {
                    Key = $"ball-{number}",
                    LayerDepth = 0.0060f,
                },
                number: number
            );

            ball.SetCenter(center);

            return ball;
        }

        /// <summary>
        /// Controller for the player whose turn it is.
        /// </summary>
        private TurnController GetController()
        {
            return _current.IsHuman() ? _humanController : _computerController;
        }

        /// <summary>
        /// The player not shooting.
        /// </summary>
        private PoolPlayer GetOpponent()
        {
            return _current == _human ? _computer : _human;
        }

        /// <summary>
        /// Moves the ball entities to match the simulation, rolling their faces as they travel.
        /// </summary>
        private void SyncBalls()
        {
            for (int number = 0; number < _balls.Length; number++)
            {
                BallState state = _state!.Balls[number];
                Ball ball = _balls[number];
                Vector2 previous = ball.GetPhysics().GetPosition();

                if (state.Position != previous)
                {
                    ball.SetCenter(state.Position);
                    ball.Roll(state.Position - previous);
                }

                ball.GetPhysics().SetVelocity(state.Velocity);
                ball.SetPocketed(state.IsPocketed);
            }
        }

        /// <summary>
        /// Puts the eight back on the foot spot, sliding it toward the foot rail until it is clear.
        /// </summary>
        private void RespotEightBall()
        {
            Vector2 spot = _table!.GetFootSpot();
            float diameter = GameConstants.Ball.Radius * 2f;

            while (_state!.Balls.Any(ball => ball.Number != BallNumbers.Eight && !ball.IsPocketed && Vector2.Distance(ball.Position, spot) < diameter))
            {
                spot.X += diameter;
            }

            _state.Balls[BallNumbers.Eight].IsPocketed = false;
            _state.Balls[BallNumbers.Eight].Velocity = Vector2.Zero;
            _state.Balls[BallNumbers.Eight].Position = spot;
            SyncBalls();
        }

        /// <summary>
        /// Switches state, resets the tick counter and refreshes the prompt.
        /// </summary>
        private void SetTurnState(TurnState state)
        {
            _turnState = state;
            _stateTicks = 0;

            if (state != TurnState.MovingBalls && state != TurnState.Results)
            {
                UpdateStatus();
            }
        }

        /// <summary>
        /// Shows a popup by name.
        /// </summary>
        private void ShowPopup(string name)
        {
            _popups[name].Show();
        }

        /// <summary>
        /// Readies the table for the current player, starting with ball in hand after a foul.
        /// </summary>
        private void StartTurn()
        {
            _cue!.SetSource(_current.IsHuman() ? TextureConstants.Cue.Basic : _settings.Opponent.Cue);
            ShowPopup(_current.IsHuman() ? "your-turn" : "opponent-turn");
            GetController().BeginTurn();

            if (_ballInHand || _state!.Balls[BallNumbers.Cue].IsPocketed)
            {
                ref BallState cueBall = ref _state!.Balls[BallNumbers.Cue];

                cueBall.IsPocketed = false;
                cueBall.Velocity = Vector2.Zero;
                cueBall.Position = _state.FindNearestLegalPlacement(_table!.GetHeadSpot(), _kitchenOnly);
                SyncBalls();
            }

            if (_ballInHand)
            {
                _headString!.SetColor(_kitchenOnly ? Color.White * 0.35f : Color.Transparent);
                SetTurnState(TurnState.PlacingBall);
                return;
            }

            BeginShotSelection();
        }

        /// <summary>
        /// Moves on to calling the eight, or straight to aiming.
        /// </summary>
        private void BeginShotSelection()
        {
            if (_rules.IsOnEightBall(_current.GetGroup(), _state!.GetRemaining()))
            {
                _calledPocket = null;
                SetTurnState(TurnState.CallingPocket);
                HoverPocket(null);
                return;
            }

            BeginAiming();
        }

        /// <summary>
        /// Raises the cue behind the cue ball.
        /// </summary>
        private void BeginAiming()
        {
            _cue!.BeginAiming(_state!.GetCueBall());
            SetTurnState(TurnState.SelectingAngle);
        }

        /// <summary>
        /// Judges the finished shot once, then waits out the end of the game.
        /// </summary>
        private void UpdateResults()
        {
            if (_winner != null)
            {
                if (_stateTicks >= GameOverTicks)
                {
                    GoTo(new SummaryScene(_settings, _winner == _human));
                }

                return;
            }

            ShotOutcome outcome = _rules.Judge(_shotContext, _shot);
            bool computerShot = !_current.IsHuman();

            _rules.Apply(outcome, _current, GetOpponent());
            HidePocketMarkers();
            _headString!.SetColor(Color.Transparent);
            _calledPocket = null;

            if (outcome.Result != GameResult.None)
            {
                _winner = outcome.Result == GameResult.ShooterWins ? _current : GetOpponent();

                bool won = _winner == _human;

                RecordResult(won);
                ShowPopup(won ? "victory" : "defeat");
                _personality!.React(new[] { won ? ReactionTrigger.Loses : ReactionTrigger.Wins });

                if (won)
                {
                    Sounds.PlaySound(SoundConstants.Victory);
                }

                SetTurnState(TurnState.Results);
                return;
            }

            if (outcome.RespotEightBall)
            {
                RespotEightBall();
            }

            if (outcome.IsFoul)
            {
                ShowPopup(_shot.CueBallPocketed ? "scratch" : "foul");
            }
            else if (outcome.Events.Contains(GameEvent.BallPocketed))
            {
                ShowPopup("ball-pocketed");
            }

            int previousRun = _run;

            _run = outcome.ContinueTurn ? _run + _shot.Pocketed.Count : 0;
            _personality!.React(GetReactions(outcome, computerShot, previousRun));
            UpdateMood(outcome, computerShot, previousRun);

            _ballInHand = outcome.BallInHand;
            _kitchenOnly = outcome.KitchenOnly;

            if (!outcome.ContinueTurn)
            {
                _current = GetOpponent();
            }

            SetTurnState(TurnState.Start);
        }

        /// <summary>
        /// Moments in a shot the opponent might react to, from their point of view.
        /// </summary>
        private List<ReactionTrigger> GetReactions(
            ShotOutcome outcome,
            bool computerShot,
            int previousRun
        )
        {
            List<ReactionTrigger> triggers = new List<ReactionTrigger>();

            foreach (GameEvent gameEvent in outcome.Events)
            {
                switch (gameEvent)
                {
                    case GameEvent.Scratch:
                        triggers.Add(computerShot ? ReactionTrigger.Scratch : ReactionTrigger.PlayerScratch);
                        break;
                    case GameEvent.Foul:
                        triggers.Add(computerShot ? ReactionTrigger.Foul : ReactionTrigger.PlayerFoul);
                        break;
                    case GameEvent.IllegalPocket:
                        if (!computerShot)
                        {
                            triggers.Add(ReactionTrigger.GivenScore);
                        }
                        break;
                    case GameEvent.ChoseBallType:
                        triggers.Add(ReactionTrigger.Group);
                        break;
                    case GameEvent.BallPocketed:
                        triggers.Add(computerShot ? ReactionTrigger.Scores : ReactionTrigger.PlayerScores);
                        break;
                    case GameEvent.NearMiss:
                        triggers.Add(computerShot ? ReactionTrigger.NearMiss : ReactionTrigger.PlayerNearMiss);
                        break;
                }
            }

            if (previousRun < RunLength && _run >= RunLength)
            {
                triggers.Add(computerShot ? ReactionTrigger.Run : ReactionTrigger.PlayerRun);
            }

            return triggers;
        }

        /// <summary>
        /// Rattles or settles the opponent after a shot.
        /// </summary>
        private void UpdateMood(
            ShotOutcome outcome,
            bool computerShot,
            int previousRun
        )
        {
            MoodState mood = _computer.Mood;

            if (!computerShot)
            {
                if (previousRun < RunLength && _run >= RunLength)
                {
                    mood.OnOpponentRun();
                }

                return;
            }

            if (outcome.IsFoul)
            {
                mood.OnFoul();
            }
            else if (outcome.ContinueTurn)
            {
                mood.OnPot();
            }
            else
            {
                mood.OnMiss();
            }
        }

        /// <summary>
        /// Hides every pocket ring.
        /// </summary>
        private void HidePocketMarkers()
        {
            foreach (PocketMarker marker in _pocketMarkers)
            {
                marker.SetTint(null);
            }
        }

        /// <summary>
        /// Writes the game's result to the farmer's record once.
        /// </summary>
        /// <param name="won">Whether the farmer won.</param>
        private void RecordResult(bool won)
        {
            if (_recorded)
            {
                return;
            }

            _recorded = true;
            RecordStore.AddResult(_settings.Opponent, won);
        }

        /// <summary>
        /// Rewrites the status line: whose turn, their group, and what the person should do next.
        /// </summary>
        private void UpdateStatus()
        {
            if (_status == null || _state == null)
            {
                return;
            }

            string turn = _current.IsHuman()
                ? Translations.GetTranslation("game.status.your-turn")
                : Translations.GetTranslation("game.status.opponent-turn", new { name = _computer.GetName() });
            string detail;

            if (_current.IsHuman() && _turnState == TurnState.PlacingBall)
            {
                detail = Translations.GetTranslation(_kitchenOnly ? "game.hint.place-ball-kitchen" : "game.hint.place-ball");
            }
            else if (_current.IsHuman() && _turnState == TurnState.CallingPocket)
            {
                detail = Translations.GetTranslation("game.hint.call-pocket");
            }
            else if (_rules.IsOnEightBall(_current.GetGroup(), _state.GetRemaining()))
            {
                detail = Translations.GetTranslation("game.status.eight-ball");
            }
            else
            {
                detail = _current.GetGroup() switch
                {
                    BallType.Solid => Translations.GetTranslation("game.status.solids"),
                    BallType.Stripped => Translations.GetTranslation("game.status.stripes"),
                    _ => Translations.GetTranslation("game.status.open-table"),
                };
            }

            _status.SetText($"{turn}, {detail}");
            CenterHorizontally(_status, StatusTop);
        }
    }
}
