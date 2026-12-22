namespace StardropPool.Simulation
{
    /// <summary>
    /// Hears what happens while balls move, so the live table can play sounds.
    /// </summary>
    interface ISimulationListener
    {
        /// <summary>
        /// Two balls collided.
        /// </summary>
        void OnCollision();

        /// <summary>
        /// A ball bounced off a rail.
        /// </summary>
        /// <param name="speed">Speed after the bounce.</param>
        void OnBounce(float speed);

        /// <summary>
        /// A ball dropped.
        /// </summary>
        /// <param name="number">Ball number, 0 for the cue ball.</param>
        void OnPocketed(int number);
    }
}
