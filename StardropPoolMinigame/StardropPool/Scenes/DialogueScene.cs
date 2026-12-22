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
    /// The opponent says a few lines before the game starts.
    /// </summary>
    class DialogueScene : PoolScene
    {
        /// <summary>
        /// Top of the spoken line.
        /// </summary>
        public const float LineTop = 110f;

        /// <summary>
        /// Game about to be played.
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// Lines to say, in order.
        /// </summary>
        private readonly List<string> _lines;

        /// <summary>
        /// Index of the line on screen.
        /// </summary>
        private int _lineIndex = 0;

        /// <summary>
        /// Whether these are the first meeting lines, saved as seen once the last one is read.
        /// </summary>
        private readonly bool _isReveal;

        /// <summary>
        /// Entity showing the current line.
        /// </summary>
        private Text? _line;

        /// <summary>
        /// Instantiates a <see cref="DialogueScene"/>.
        /// </summary>
        /// <param name="settings">Game about to be played.</param>
        public DialogueScene(GameSettings settings) : base()
        {
            _settings = settings;
            _isReveal = !RecordStore.Get(settings.Opponent).RevealSeen;
            _lines = LoadLines(settings.Opponent, _isReveal);

            Sounds.PlaySound(GenericSoundConstants.DialogStart);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "dialogue-scene";
        }

        /// <inheritdoc cref="IScene.HandleClick"/>
        public override void HandleClick(
            int x,
            int y
        )
        {
            base.HandleClick(x, y);

            _lineIndex += 1;

            if (_lineIndex >= _lines.Count)
            {
                MarkRevealSeen();
                GoTo(new GameScene(_settings));
                return;
            }

            Sounds.PlaySound(GenericSoundConstants.DialogNext);
            ShowLine();
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            Portrait portrait = new Portrait(
                _settings.Opponent.Npc,
                options: new EntityOptions
                {
                    Key = "portrait",
                    Anchor = new Vector2(
                        (GenericRenderConstants.MinigameScreen.Width - GenericTextureConstants.Portrait.Size) / 2f,
                        24f
                    ),
                    LayerDepth = 0.0030f,
                }
            );

            _line = CreateCenteredText("line", "", LineTop, maxWidth: SpeechWidth);

            List<IEntity> entities = new List<IEntity>
            {
                portrait,
                _line,
                CreateCenteredText(
                    "hint",
                    Translations.GetTranslation("dialogue.continue"),
                    GenericRenderConstants.MinigameScreen.Height - 24f
                ),
            };

            ShowLine();

            return entities;
        }

        /// <summary>
        /// Puts the current line on screen.
        /// </summary>
        private void ShowLine()
        {
            if (_line == null || _lineIndex >= _lines.Count)
            {
                return;
            }

            _line.SetText(_lines[_lineIndex]);
            CenterHorizontally(_line, LineTop);
        }

        /// <summary>
        /// First meeting lines the first time, then an intro that fits the farmer's record.
        /// </summary>
        private static List<string> LoadLines(
            OpponentProfile opponent,
            bool isReveal
        )
        {
            OpponentRecord record = RecordStore.Get(opponent);
            List<string> lines = isReveal ? OpponentDialogue.GetReveal(opponent) : new List<string>();

            if (lines.Count == 0)
            {
                lines = OpponentDialogue.GetLines(opponent, "intro", OpponentDialogue.ResolveMood(record), new Random());
            }

            if (lines.Count == 0)
            {
                lines.Add(opponent.Name);
            }

            return lines;
        }

        /// <summary>
        /// Saves that the first meeting lines were read to the end.
        /// </summary>
        private void MarkRevealSeen()
        {
            if (!_isReveal)
            {
                return;
            }

            OpponentRecord record = RecordStore.Get(_settings.Opponent);
            record.RevealSeen = true;
            RecordStore.Save(_settings.Opponent, record);
        }
    }
}
