using Microsoft.Xna.Framework;
using StardropPool.Entities.Game;
using StardropPool.Rules;
using StardropPool.Simulation;

namespace StardropPool.Turns
{
    /// <summary>
    /// What a turn controller may see and do at the table.
    /// </summary>
    interface ITurnHost
    {
        /// <summary>
        /// The cue stick.
        /// </summary>
        Cue GetCue();

        /// <summary>
        /// Live table state; controllers must not change it directly.
        /// </summary>
        TableState GetTable();

        /// <summary>
        /// Rules judging shots.
        /// </summary>
        IRules GetRules();

        /// <summary>
        /// The situation the coming shot will be judged in.
        /// </summary>
        ShotContext GetShotContext();

        /// <summary>
        /// Moves the cue ball while placing it with ball in hand, kept inside the allowed area.
        /// </summary>
        /// <param name="point">Desired cue ball center.</param>
        void MoveCueBall(Vector2 point);

        /// <summary>
        /// Puts the cue ball down where it is.
        /// </summary>
        /// <returns>Whether the spot was legal and the turn moved on.</returns>
        bool ConfirmPlacement();

        /// <summary>
        /// Highlights a pocket while calling the eight, or none.
        /// </summary>
        /// <param name="pocket">Pocket index, or null.</param>
        void HoverPocket(int? pocket);

        /// <summary>
        /// Calls the pocket for the eight and moves on to aiming.
        /// </summary>
        /// <param name="pocket">Pocket index.</param>
        void CallPocket(int pocket);

        /// <summary>
        /// Locks the aim and starts drawing the cue back.
        /// </summary>
        /// <param name="targetPower">Power to stop at for computer players, null to oscillate.</param>
        void LockAngle(float? targetPower);

        /// <summary>
        /// Goes back from power to aiming.
        /// </summary>
        void UnlockAngle();

        /// <summary>
        /// Strikes the cue ball along the cue.
        /// </summary>
        /// <param name="power">Power from 0 to 1.</param>
        void Shoot(float power);
    }
}
