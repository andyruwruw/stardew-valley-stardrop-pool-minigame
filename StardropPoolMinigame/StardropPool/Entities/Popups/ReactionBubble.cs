using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.Popups;
using MinigameFramework.Entities.UI;
using MinigameFramework.Entities.UI.Portraits;
using MinigameFramework.Entities.UI.Text;
using MinigameFramework.Enums;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// The opponent's face and a one line reaction in the top left corner, without blocking play.
    /// </summary>
    class ReactionBubble : Popup
    {
        /// <summary>
        /// Portrait draw scale.
        /// </summary>
        public const float PortraitScale = 0.5f;

        /// <summary>
        /// Widest a reaction line may run before wrapping.
        /// </summary>
        public const float TextWidth = 120f;

        /// <summary>
        /// Ticks a reaction stays up.
        /// </summary>
        public const int Lifetime = 150;

        /// <summary>
        /// Distance from the screen edge.
        /// </summary>
        public const float Inset = 2f;

        /// <summary>
        /// The opponent's face.
        /// </summary>
        private readonly Portrait _portrait;

        /// <summary>
        /// The reaction line.
        /// </summary>
        private readonly Text _text;

        /// <summary>
        /// Instantiates a <see cref="ReactionBubble"/>.
        /// </summary>
        /// <param name="npc">Who is reacting.</param>
        public ReactionBubble(DisplayableNPC npc) : base(
            new EntityOptions
            {
                Key = "reaction-bubble",
                Anchor = new Vector2(Inset, Inset),
            },
            lifetime: Lifetime
        )
        {
            float portraitSize = GenericTextureConstants.Portrait.Size * PortraitScale;
            float textLeft = Inset * 2f + portraitSize;

            Insert(new Solid(
                Color.Black * 0.6f,
                new EntityOptions
                {
                    Position = Position.Absolute,
                    Anchor = new Vector2(Inset, Inset),
                    Width = textLeft + TextWidth,
                    Height = portraitSize + Inset,
                    LayerDepth = _layerDepth,
                }
            ));

            _portrait = new Portrait(
                npc,
                options: new EntityOptions
                {
                    Position = Position.Absolute,
                    Anchor = new Vector2(Inset * 1.5f, Inset * 1.5f),
                    LayerDepth = _layerDepth + 0.001f,
                },
                scale: PortraitScale
            );
            Insert(_portrait);

            _text = new Text(
                "",
                options: new EntityOptions
                {
                    Position = Position.Absolute,
                    Anchor = new Vector2(textLeft, Inset * 2f),
                    LayerDepth = _layerDepth + 0.001f,
                    MaxWidth = TextWidth,
                }
            );
            Insert(_text);
        }

        /// <summary>
        /// Shows a reaction.
        /// </summary>
        /// <param name="emotion">Face to make.</param>
        /// <param name="line">What they say.</param>
        public void React(
            PortraitEmotion emotion,
            string line
        )
        {
            _portrait.SetEmotion(emotion);
            _text.SetText(line);
            Show();
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"reaction-bubble-{_key}";
        }
    }
}
