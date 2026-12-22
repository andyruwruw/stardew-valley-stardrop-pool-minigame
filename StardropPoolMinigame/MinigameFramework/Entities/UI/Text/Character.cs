using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Constants;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Render;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities.UI.Text
{
    /// <summary>
    /// Entity depicting a single character.
    /// </summary>
    class Character : Entity
    {
        /// <summary>
        /// Character to be displayed.
        /// </summary>
        protected char _character;

        /// <summary>
        /// Bounds of the character on the sprite sheet.
        /// </summary>
        protected Rectangle _charBounds;


        /// <summary>
        /// Instantiates a single character as an entity.
        /// </summary>
        /// <param name="character">Character to be displayed.</param>
        /// <param name="scale">Scale of the character.</param>
        public Character(
            char character,
            EntityOptions? options = null,
            float? scale = 1f
        ) : base(
            options
        )
        {
            _character = character;
            _scale = scale ?? 1f;
            
            _charBounds = GenericTextures.GetCharacterBoundsFromChar(character);
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return _charBounds.Height * _scale;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"text-character-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return _charBounds.Width * _scale;
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public override void HandleHover()
        {
            _isHovered = true;
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public override void HandleUnhover()
        {
            _isHovered = false;
        }

        /// <summary>
        /// Sets the display character to something else.
        /// </summary>
        /// <param name="character">New character to set to.</param>
        public void SetCharacter(char character)
        {
            _character = character;
            _charBounds = GenericTextures.GetCharacterBoundsFromChar(_character);
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return GenericTextures.Tileset.Default;
        }

        /// <summary>
        /// Color before filters.
        /// </summary>
        protected override Color GetRawColor()
        {
            if (IsHovered())
            {
                return GenericTextureConstants.Color.Solid.HoverAccent;
            }
            return Color.White;
        }

        /// <inheritdoc cref="Entity.FilterDestination"/>
        protected override Vector2 FilterDestination(Vector2 destination)
        {
            Vector2 filtered = base.FilterDestination(destination);

            return new Vector2(
                filtered.X,
                filtered.Y + GenericRenderConstants.Font.YOffset
            );
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Microsoft.Xna.Framework.Rectangle GetSource(Microsoft.Xna.Framework.Rectangle? overrideSource = null)
        {
            return _charBounds;
        }
    }
}
