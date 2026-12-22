using Microsoft.Xna.Framework;

namespace StardropPool.AI
{
    /// <summary>
    /// How rattled a computer player is during one game.
    /// </summary>
    class MoodState
    {
        /// <summary>
        /// Tilt gained from their own foul.
        /// </summary>
        public const float FoulTilt = 0.25f;

        /// <summary>
        /// Tilt gained from a turn that dropped nothing.
        /// </summary>
        public const float MissTilt = 0.08f;

        /// <summary>
        /// Tilt gained watching the farmer run balls.
        /// </summary>
        public const float OpponentRunTilt = 0.15f;

        /// <summary>
        /// Tilt shed by dropping a ball.
        /// </summary>
        public const float PotRelief = 0.12f;

        /// <summary>
        /// 0 calm to 1 fully rattled.
        /// </summary>
        public float Tilt { get; private set; }

        /// <summary>
        /// They fouled.
        /// </summary>
        public void OnFoul()
        {
            Change(FoulTilt);
        }

        /// <summary>
        /// Their turn ended without dropping a ball.
        /// </summary>
        public void OnMiss()
        {
            Change(MissTilt);
        }

        /// <summary>
        /// The farmer is on a run.
        /// </summary>
        public void OnOpponentRun()
        {
            Change(OpponentRunTilt);
        }

        /// <summary>
        /// They dropped a ball.
        /// </summary>
        public void OnPot()
        {
            Change(-PotRelief);
        }

        /// <summary>
        /// Moves tilt, keeping it within 0 to 1.
        /// </summary>
        private void Change(float amount)
        {
            Tilt = MathHelper.Clamp(Tilt + amount, 0f, 1f);
        }
    }
}
