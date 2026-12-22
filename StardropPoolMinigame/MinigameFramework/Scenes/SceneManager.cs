using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Enums;

namespace MinigameFramework.Scenes
{
    /// <summary>
    /// Owns the active <see cref="IScene"/> and the one transitioning out.
    /// </summary>
    class SceneManager
    {
        /// <summary>
        /// Scene receiving input and updates.
        /// </summary>
        private IScene? _current;

        /// <summary>
        /// Previous scene, drawn and updated until its exit transition finishes.
        /// </summary>
        private IScene? _exiting;

        /// <summary>
        /// Retrieves the active scene.
        /// </summary>
        public IScene? GetCurrent()
        {
            return _current;
        }

        /// <summary>
        /// Makes a scene active, sending the current one out.
        /// </summary>
        /// <remarks>
        /// If a scene is still exiting when another transition starts, it is dropped immediately.
        /// </remarks>
        /// <param name="scene">Scene to activate.</param>
        public void SetScene(IScene scene)
        {
            if (_current != null)
            {
                _exiting = _current;
                _exiting.SetTransitionState(TransitionState.Exiting);
            }

            _current = scene;
            _current.Initialize();
            _current.Start();
        }

        /// <summary>
        /// Advances scenes and handles requested transitions.
        /// </summary>
        /// <param name="time">Current game time.</param>
        public void Update(GameTime time)
        {
            if (_current != null && _current.HasNewScene())
            {
                IScene? next = _current.GetNewScene();

                if (next != null)
                {
                    SetScene(next);
                }
            }

            _current?.Update(time);
            _exiting?.Update(time);

            if (_exiting != null && _exiting.GetTransitionState() == TransitionState.Dead)
            {
                _exiting = null;
            }
        }

        /// <summary>
        /// Draws the exiting scene beneath the active one.
        /// </summary>
        /// <param name="batch">Sprite batch to draw to.</param>
        public void Draw(SpriteBatch batch)
        {
            _exiting?.Draw(batch);
            _current?.Draw(batch);
        }

        /// <summary>
        /// Drops all scenes.
        /// </summary>
        public void Clear()
        {
            _current = null;
            _exiting = null;
        }
    }
}
