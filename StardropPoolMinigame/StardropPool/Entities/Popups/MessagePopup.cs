using MinigameFramework.Entities;
using MinigameFramework.Entities.Popups;
using MinigameFramework.Utilities;

namespace StardropPool.Entities.Popups
{
    /// <summary>
    /// A popup that shows a single translated line of text.
    /// </summary>
    abstract class MessagePopup : Popup
    {
        /// <summary>
        /// Short name used in <see cref="GetName"/>.
        /// </summary>
        private readonly string _name;

        /// <summary>
        /// Instantiates a new <see cref="MessagePopup"/>.
        /// </summary>
        /// <param name="name">Short name used in <see cref="GetName"/>.</param>
        /// <param name="translationKey">i18n key of the message.</param>
        /// <param name="options">Layout, interaction and transition settings.</param>
        /// <param name="visible">Whether to show immediately.</param>
        /// <param name="delay">Ticks to wait before drawing.</param>
        /// <param name="lifetime">Ticks to stay on screen.</param>
        /// <param name="dismissable">Whether the popup can be dismissed.</param>
        protected MessagePopup(
            string name,
            string translationKey,
            EntityOptions? options = null,
            bool? visible = false,
            int? delay = 0,
            int? lifetime = 100,
            bool? dismissable = true
        ) : base(
            options,
            visible,
            delay,
            lifetime,
            dismissable
        )
        {
            _name = name;

            Insert(new global::MinigameFramework.Entities.UI.Text.Text(
                Translations.GetTranslation(translationKey),
                options: new EntityOptions
                {
                    LayerDepth = _layerDepth,
                }
            ));
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"{_name}-popup-{_key}";
        }
    }
}
