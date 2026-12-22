using MinigameFramework.Entities;
using MinigameFramework.Utilities;
using StardropPool.Constants;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Holding screen while waiting for another farmer to join.
    /// </summary>
    /// <remarks>
    /// Networked play is not implemented yet, so this only offers a way back.
    /// </remarks>
    class MultiplayerWaitScene : PoolScene
    {
        /// <summary>
        /// Instantiates a <see cref="MultiplayerWaitScene"/>.
        /// </summary>
        public MultiplayerWaitScene() : base()
        {
            Sounds.PlayMusic(SoundConstants.GameTheme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "multiplayer-wait-scene";
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            return new List<IEntity>
            {
                CreateCenteredText(
                    "title",
                    Translations.GetTranslation("menu.title.multiplayer-wait"),
                    100f
                ),
                CreateBackButton(),
            };
        }
    }
}
