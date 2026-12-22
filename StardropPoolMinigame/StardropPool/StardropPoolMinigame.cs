using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Minigames;
using MinigameFramework.Scenes;
using MinigameFramework.Utilities;
using MinigameFramework.Render;
using MinigameFramework.Controls;
using StardropPool.Constants;
using StardropPool.Render;
using StardropPool.Scenes;
using MinigameFramework.Enums;

namespace StardropPool
{
    class StardropPoolMinigame : IMinigame
    {
        /// <summary>
        /// Active and exiting scenes.
        /// </summary>
        private readonly SceneManager _scenes = new SceneManager();

        /// <summary>
        /// Whether <see cref="unload"/> has already run.
        /// </summary>
        private bool _unloaded = false;

        /// <summary>
        /// Instantiates the minigame.
        /// </summary>
        public StardropPoolMinigame()
        {
            Textures.LoadTextures();
            GenericTextures.LoadTextures();

            _scenes.SetScene(new MainMenuScene());
        }

        /// <summary>
        /// Override draw function.
        /// </summary>
        /// <param name="batch">Sprite batch.</param>
        public void draw(SpriteBatch batch)
        {
            batch.Begin(
                SpriteSortMode.FrontToBack,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                null,
                null
            );

            _scenes.Draw(batch);

            batch.End();
        }

        /// <summary>
        /// Represents an ingame tick.
        /// </summary>
        /// <param name="time"><see cref="GameTime"/> representation of current time.</param>
        /// <returns></returns>
        public bool tick(GameTime time)
        {
            Input.SetPosition(
                Game1.getMouseX(),
                Game1.getMouseY()
            );

            _scenes.Update(time);

            return false;
        }

        /// <summary>
        /// Whether to override free mouse movement.
        /// </summary>
        /// <returns></returns>
        public bool overrideFreeMouseMovement()
        {
            return true;
        }

        /// <summary>
        /// Called upon main game updates.
        /// </summary>
        public bool doMainGameUpdates()
        {
            return false;
        }

        /// <summary>
        /// Handles a left click.
        /// </summary>
        /// <param name="x">X coordinate of the mouse click.</param>
        /// <param name="y">Y coordinate of the mouse click.</param>
        /// <param name="playSound">Whether to play the click sound.</param>
        public void receiveLeftClick(
            int x,
            int y,
            bool playSound = true
        )
        {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleClick(
                    x,
                    y
                );
            }
        }

        /// <summary>
        /// Handles a left held.
        /// </summary>
        /// <param name="x">X coordinate of the mouse click.</param>
        /// <param name="y">Y coordinate of the mouse click.</param>
        public void leftClickHeld(
            int x,
            int y
        ) {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleClickHeld(
                    x,
                    y
                );
            }
        }

        /// <summary>
        /// Handles a right click.
        /// </summary>
        /// <param name="x">X coordinate of the mouse click.</param>
        /// <param name="y">Y coordinate of the mouse click.</param>
        /// <param name="playSound">Whether to play the click sound.</param>
        public void receiveRightClick(
            int x,
            int y,
            bool playSound = true
        ) {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleRightClick(
                    x,
                    y
                );
            }
        }

        /// <summary>
        /// Handles a left released.
        /// </summary>
        /// <param name="x">X coordinate of the mouse click.</param>
        /// <param name="y">Y coordinate of the mouse click.</param>
        public void releaseLeftClick(
            int x,
            int y
        )
        {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleClickReleased(
                    x,
                    y
                );
            }
        }

        /// <summary>
        /// Handles a right released.
        /// </summary>
        /// <param name="x">X coordinate of the mouse click.</param>
        /// <param name="y">Y coordinate of the mouse click.</param>
        public void releaseRightClick(
            int x,
            int y
        )
        {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleRightClickReleased(
                    x,
                    y
                );
            }
        }

        /// <summary>
        /// Handles a key press.
        /// </summary>
        /// <param name="key"><see cref="Keys">Key</see> representation of the key pressed.</param>
        public void receiveKeyPress(Keys key)
        {
            // Quitting a game in progress counts as a loss.
            if (key == Keys.Escape)
            {
                Logger.Info("Force Quit");

                forceQuit();
                return;
            }

            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleKeyPress(key);
            }
        }

        /// <summary>
        /// Handles a key released.
        /// </summary>
        /// <param name="key"><see cref="Keys">Key</see> representation of the key pressed.</param>
        public void receiveKeyRelease(Keys key)
        {
            if (_scenes.GetCurrent() != null)
            {
                _scenes.GetCurrent()!.HandleKeyReleased(key);
            }
        }

        /// <summary>
        /// Handles a screen size change.
        /// </summary>
        public void changeScreenSize()
        {
        }

        /// <summary>
        /// Handles unloading the game.
        /// </summary>
        public void unload()
        {
            if (_unloaded)
            {
                return;
            }

            _unloaded = true;
            _scenes.GetCurrent()?.HandleQuit();
            _scenes.Clear();
            global::MinigameFramework.Utilities.Timer.Clear();

            Game1.stopMusicTrack(StardewValley.GameData.MusicContext.MiniGame);
            Game1.player.faceDirection(0);
        }

        /// <summary>
        /// Handles an event poke.
        /// </summary>
        /// <param name="data">Data of poke.</param>
        public void receiveEventPoke(int data)
        {
        }

        /// <summary>
        /// Returns the minigame ID.
        /// </summary>
        public string minigameId()
        {
            return GameConstants.MinigameId;
        }

        /// <summary>
        /// Force quits the minigame.
        /// </summary>
        public bool forceQuit()
        {
            unload();
            Game1.currentMinigame = null;

            return true;
        }
    }
}
