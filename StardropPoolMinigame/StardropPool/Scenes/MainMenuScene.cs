using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Entities.UI;
using MinigameFramework.Entities.UI.Portraits;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Render;
using MinigameFramework.Scenes;
using MinigameFramework.Utilities;
using StardropPool.Constants;
using StardropPool.Entities.UI;
using StardropPool.Entities.UI.Backgrounds;
using StardropPool.Entities.UI.Buttons;
using MinigameFramework.Render.Filters;

namespace StardropPool.Scenes
{
    /// <summary>
    /// Just the main menu.
    /// </summary>
    class MainMenuScene : Scene
    {
        /// <summary>
        /// Instantiates a <see cref="MainMenuScene"/>.
        /// </summary>
        public MainMenuScene() : base()
        {
            Sounds.PlayMusic(SoundConstants.GameTheme);
        }

        /// <inheritdoc cref="IScene.GetKey"/>
        public override string GetKey()
        {
            return "main-menu-scene";
        }

        /// <inheritdoc cref="Scene.InitializeEntities"/>
        protected override IList<IEntity> InitializeEntities()
        {
            AddBannerEntities();
            AddButtonEntities();
            AddPortraitEntities();

            return new List<IEntity>();
        }

        /// <summary>
        /// Adds banner entities.
        /// </summary>
        protected void AddBannerEntities()
        {
            // Background
            _entities.Add(
                EntityKeys.MainMenu.BarShelves,
                new BarShelves(
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(0, 0),
                        LayerDepth = 0.0010f,
                    }
                )
            );

            // Add main title.
            _entities.Add(
                EntityKeys.MainMenu.GameTitle,
                new GameTitle(
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(
                            GenericTextures.GetMinigameScreenCenter().X - TextureConstants.GameTitle.Width / 2f,
                            RenderConstants.MainMenuScene.GameTitle.TopMargin
                        ),
                        LayerDepth = 0.0050f,
                        EnteringTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, -25),
                            duration: 60,
                            delay: 0
                        ),
                        ExitingTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, -25),
                            duration: 30,
                            delay: 0,
                            type: TransitionState.Exiting
                        ),
                    }
                )
            );
        }

        /// <summary>
        /// Adds button entities.
        /// </summary>
        protected void AddButtonEntities()
        {
            IEntity playButton = new BallButton(
                text: Translations.GetTranslation(EntityKeys.MainMenu.Play),
                number: 1,
                options: new EntityOptions
                {
                    Key = EntityKeys.MainMenu.Play,
                    Anchor = new Vector2(
                        GenericTextures.GetMinigameScreenCenter().X - RenderConstants.Entities.BallButton.LeftOffset,
                        RenderConstants.MainMenuScene.Buttons.TopMargin
                    ),
                    LayerDepth = 0.0040f,
                    EnteringTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        index: 0
                    ),
                    ExitingTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        delay: 0,
                        index: 0,
                        indexDelay: -4,
                        type: TransitionState.Exiting
                    ),
                }
            );
            playButton.AddOnClickHandler(OnPlayButtonClicked);
            IEntity multiplayerButton = new BallButton(
                text: Translations.GetTranslation(EntityKeys.MainMenu.Multiplayer),
                number: 10,
                options: new EntityOptions
                {
                    Key = EntityKeys.MainMenu.Multiplayer,
                    Anchor = new Vector2(
                        GenericTextures.GetMinigameScreenCenter().X - RenderConstants.Entities.BallButton.LeftOffset,
                        RenderConstants.MainMenuScene.Buttons.TopMargin + RenderConstants.MainMenuScene.Buttons.Height
                    ),
                    LayerDepth = 0.0040f,
                    EnteringTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        index: 1
                    ),
                    ExitingTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        delay: 0,
                        index: 1,
                        indexDelay: -4,
                        type: TransitionState.Exiting
                    ),
                }
            );
            multiplayerButton.AddOnClickHandler(OnMultiplayerButtonClicked);
            IEntity galleryButton = new BallButton(
                text: Translations.GetTranslation(EntityKeys.MainMenu.Gallery),
                number: 3,
                options: new EntityOptions
                {
                    Key = EntityKeys.MainMenu.Gallery,
                    Anchor = new Vector2(
                        GenericTextures.GetMinigameScreenCenter().X - RenderConstants.Entities.BallButton.LeftOffset,
                        RenderConstants.MainMenuScene.Buttons.TopMargin + RenderConstants.MainMenuScene.Buttons.Height * 2
                    ),
                    LayerDepth = 0.0040f,
                    EnteringTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        index: 2
                    ),
                    ExitingTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        delay: 0,
                        index: 2,
                        indexDelay: -4,
                        type: TransitionState.Exiting
                    ),
                }
            );
            galleryButton.AddOnClickHandler(OnGalleryButtonClicked);
            IEntity settingsButton = new BallButton(
                text: Translations.GetTranslation(EntityKeys.MainMenu.Settings),
                number: 12,
                options: new EntityOptions
                {
                    Key = EntityKeys.MainMenu.Settings,
                    Anchor = new Vector2(
                        GenericTextures.GetMinigameScreenCenter().X - RenderConstants.Entities.BallButton.LeftOffset,
                        RenderConstants.MainMenuScene.Buttons.TopMargin + RenderConstants.MainMenuScene.Buttons.Height * 3
                    ),
                    LayerDepth = 0.0040f,
                    EnteringTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        index: 3
                    ),
                    ExitingTransition = FilterGenerator.CreateSlideTransition(
                        difference: new Vector2(0, 8),
                        delay: 0,
                        index: 3,
                        indexDelay: -4,
                        type: TransitionState.Exiting
                    ),
                }
            );
            settingsButton.AddOnClickHandler(OnSettingsButtonClicked);

            Microsoft.Xna.Framework.Rectangle buttonBoundingBox = RenderHelpers.FindBoundingBox(new List<IEntity>() {
                playButton,
                multiplayerButton,
                galleryButton,
                settingsButton
            });

            float margin = (GenericRenderConstants.MinigameScreen.Width - buttonBoundingBox.Width) / 2;

            playButton.SetAnchor(new Vector2(
                margin,
                playButton.GetAnchor().Y
            ));
            multiplayerButton.SetAnchor(new Vector2(
                margin,
                multiplayerButton.GetAnchor().Y
            ));
            galleryButton.SetAnchor(new Vector2(
                margin,
                galleryButton.GetAnchor().Y
            ));
            settingsButton.SetAnchor(new Vector2(
                margin,
                settingsButton.GetAnchor().Y
            ));

            // Draw the buttons.
            _entities.Add(
                EntityKeys.MainMenu.Play,
                playButton
            );
            _entities.Add(
                EntityKeys.MainMenu.Multiplayer,
                multiplayerButton
            );
            _entities.Add(
                EntityKeys.MainMenu.Gallery,
                galleryButton
            );
            _entities.Add(
                EntityKeys.MainMenu.Settings,
                settingsButton
            );
        }

        /// <summary>
        /// Adds portrait entities.
        /// </summary>
        protected void AddPortraitEntities()
        {
            // Draw the silhouettes
            _entities.Add(
                EntityKeys.MainMenu.SamPortrait,
                new Portrait(
                    name: DisplayableNPC.Sam,
                    isSilhouette: true,
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(
                            GenericTextures.GetMinigameScreenCenter().X - (RenderConstants.MainMenuScene.Portraits.Gap * 2),
                            RenderConstants.MainMenuScene.Portraits.TopMargin
                        ),
                        LayerDepth = 0.0011f,
                        EnteringTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, 4),
                            duration: 25,
                            delay: 20
                        ),
                        ExitingTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(
                                0,
                                GenericTextureConstants.Portrait.Size / 2
                            ),
                            delay: 0,
                            randomDelay: true,
                            type: TransitionState.Exiting
                        ),
                    }
                )
            );
            _entities.Add(
                EntityKeys.MainMenu.SebastianPortrait,
                new Portrait(
                    name: DisplayableNPC.Sebastian,
                    isSilhouette: true,
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(
                            GenericTextures.GetMinigameScreenCenter().X - RenderConstants.MainMenuScene.Portraits.Gap,
                            RenderConstants.MainMenuScene.Portraits.TopMargin
                        ),
                        LayerDepth = 0.0011f,
                        EnteringTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, 4),
                            duration: 25,
                            delay: 20
                        ),
                        ExitingTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(
                                0,
                                GenericTextureConstants.Portrait.Size / 2
                            ),
                            delay: 0,
                            randomDelay: true,
                            type: TransitionState.Exiting
                        ),
                    }
                )
            );
            _entities.Add(
                EntityKeys.MainMenu.AbigailPortrait,
                new Portrait(
                    name: DisplayableNPC.Abigail,
                    isSilhouette: true,
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(
                            GenericTextures.GetMinigameScreenCenter().X,
                            RenderConstants.MainMenuScene.Portraits.TopMargin
                        ),
                        LayerDepth = 0.0011f,
                        EnteringTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, 4),
                            duration: 25,
                            delay: 20
                        ),
                        ExitingTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(
                                0,
                                GenericTextureConstants.Portrait.Size / 2
                            ),
                            delay: 0,
                            randomDelay: true,
                            type: TransitionState.Exiting
                        ),
                    }
                )
            );
            _entities.Add(
                EntityKeys.MainMenu.GusPortrait,
                new Portrait(
                    name: DisplayableNPC.Gus,
                    isSilhouette: true,
                    options: new EntityOptions
                    {
                        Anchor = new Vector2(
                            GenericTextures.GetMinigameScreenCenter().X + RenderConstants.MainMenuScene.Portraits.Gap,
                            RenderConstants.MainMenuScene.Portraits.TopMargin
                        ),
                        LayerDepth = 0.0011f,
                        EnteringTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(0, 4),
                            duration: 25,
                            delay: 20
                        ),
                        ExitingTransition = FilterGenerator.CreateSlideTransition(
                            difference: new Vector2(
                                0,
                                GenericTextureConstants.Portrait.Size / 2
                            ),
                            delay: 0,
                            randomDelay: true,
                            type: TransitionState.Exiting
                        ),
                    }
                )
            );
        }
    
        protected void OnPlayButtonClicked(
            object? obj,
            string key
        )
        {
            Logger.Debug("Play button was clicked!");
            _newScene = new GameSetupScene();
        }

        protected void OnMultiplayerButtonClicked(
            object? obj,
            string key
        )
        {
            _newScene = new MultiplayerWaitScene();
        }

        protected void OnGalleryButtonClicked(
            object? obj,
            string key
        )
        {
            _newScene = new GalleryScene();
        }

        protected void OnSettingsButtonClicked(
            object? obj,
            string key
        )
        {
            // Game1.currentMinigame = new StardropPoolMinigame();
        }
    }
}
