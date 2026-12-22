using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI.Portraits;
using MinigameFramework.Entities.UI.Text;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Data;
using StardropPool.Personality;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Result of a game, with a parting line from the opponent.
    /// </summary>
    class SummaryScene : PoolScene
    {
        /// <summary>
        /// Top of the result title.
        /// </summary>
        public const float TitleTop = 96f;

        /// <summary>
        /// Height of one line of text plus a little air.
        /// </summary>
        public const float LineSpacing = 14f;

        /// <summary>
        /// Most parting lines shown.
        /// </summary>
        public const int MaximumLines = 3;

        /// <summary>
        /// Game that was played.
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// Whether the person won.
        /// </summary>
        private readonly bool _won;

        /// <summary>
        /// Instantiates a <see cref="SummaryScene"/>.
        /// </summary>
        /// <param name="settings">Game that was played.</param>
        /// <param name="won">Whether the person won.</param>
        public SummaryScene(
            GameSettings settings,
            bool won
        ) : base()
        {
            _settings = settings;
            _won = won;

            Sounds.PlayMusic(SoundConstants.GameTheme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "summary-scene";
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            OpponentProfile opponent = _settings.Opponent;
            string title = _won
                ? Translations.GetTranslation("game.summary.win")
                : Translations.GetTranslation("game.summary.loss", new { name = opponent.Name });

            List<IEntity> entities = new List<IEntity>
            {
                new Portrait(
                    opponent.Npc,
                    options: new EntityOptions
                    {
                        Key = "portrait",
                        Anchor = new Vector2(
                            (GenericRenderConstants.MinigameScreen.Width - GenericTextureConstants.Portrait.Size) / 2f,
                            24f
                        ),
                        LayerDepth = 0.0030f,
                    },
                    emotion: OpponentReactions.GetEmotion(opponent.Npc, _won ? ReactionTrigger.Loses : ReactionTrigger.Wins)
                ),
                CreateCenteredText("title", title, TitleTop),
            };

            float top = TitleTop + LineSpacing;

            foreach (string line in GetPartingLines(opponent, _won).Take(MaximumLines))
            {
                Text text = CreateCenteredText($"line-{entities.Count}", line, top, maxWidth: SpeechWidth);

                entities.Add(text);
                top += Math.Max(LineSpacing, text.GetHeight());
            }

            top += LineSpacing / 2f;

            entities.Add(CreateMenuButton(
                "play-again",
                Translations.GetTranslation("menu.button.play-again"),
                1,
                top,
                0,
                (sender, key) => GoTo(new GameScene(_settings))
            ));
            entities.Add(CreateMenuButton(
                "main-menu",
                Translations.GetTranslation("menu.button.main-menu"),
                8,
                top + ButtonSpacing,
                1,
                (sender, key) => GoTo(new MainMenuScene())
            ));

            return entities;
        }

        /// <summary>
        /// The opponent's parting words, from their point of view: their victory when you lose, in the mood the record puts them in.
        /// </summary>
        private static List<string> GetPartingLines(
            OpponentProfile opponent,
            bool won
        )
        {
            OpponentMood mood = OpponentDialogue.ResolveMood(RecordStore.Get(opponent));

            return OpponentDialogue.GetLines(opponent, won ? "defeat" : "victory", mood, new Random());
        }
    }
}
