using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI.Buttons;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;
using MinigameFramework.Utilities;

namespace StardropPool.Entities.UI.Buttons
{
    class SubmitButton : Button
    {
        /// <summary>
        /// Instantiates a <see cref="SubmitButton"/>. It has a different sound! Yay!
        /// </summary>
        /// <param name="text"><see cref="Text"/> displayed for <see cref="Button"/></param>
        /// <param name="isCentered">Whether the <see cref="Text"/> is centered</param>
        public SubmitButton(
            EntityOptions? options = null,
            string? text = "",
            int? number = 0,
            float? scale = 1f,
            bool? isCentered = false
        ) : base(
            text ?? "",
            options,
            scale ?? 1f
        )
        {
        }

        /// <inheritdoc cref="Button.ClickCallback"/>
        public override void HandleClick()
        {
            Sounds.PlaySound(GenericSoundConstants.SubmitClick);
            Sounds.StopMusic();
        }

        /// <inheritdoc cref="Button.GetName"/>
        public override string GetName()
        {
            return $"submit-button-{_key}";
        }
    }
}
