using MinigameFramework.Controls;
using StardropPool.Enums;

namespace StardropPool.Turns
{
    /// <summary>
    /// A person at the table, playing with the mouse.
    /// </summary>
    class HumanTurnController : TurnController
    {
        /// <summary>
        /// How close the mouse must be to a pocket to call it.
        /// </summary>
        public const float PocketReach = 28f;

        /// <summary>
        /// Instantiates a <see cref="HumanTurnController"/>.
        /// </summary>
        /// <param name="host">The table being played.</param>
        public HumanTurnController(ITurnHost host) : base(host)
        {
        }

        /// <inheritdoc cref="TurnController.UpdatePlacing"/>
        public override void UpdatePlacing(int ticks)
        {
            _host.MoveCueBall(Input.Position);
        }

        /// <inheritdoc cref="TurnController.UpdateCalling"/>
        public override void UpdateCalling(int ticks)
        {
            _host.HoverPocket(FindPocketNear(Input.Position, PocketReach));
        }

        /// <inheritdoc cref="TurnController.UpdateAiming"/>
        public override void UpdateAiming(int ticks)
        {
            _host.GetCue().Aim(Input.Position - _host.GetTable().GetCueBall());
        }

        /// <inheritdoc cref="TurnController.UpdateCharging"/>
        public override void UpdateCharging(int ticks)
        {
        }

        /// <inheritdoc cref="TurnController.HandleClick"/>
        public override void HandleClick(TurnState state)
        {
            switch (state)
            {
                case TurnState.PlacingBall:
                    _host.ConfirmPlacement();
                    break;
                case TurnState.CallingPocket:
                    int? pocket = FindPocketNear(Input.Position, PocketReach);

                    if (pocket.HasValue)
                    {
                        _host.CallPocket(pocket.Value);
                    }
                    break;
                case TurnState.SelectingAngle:
                    _host.LockAngle(null);
                    break;
                case TurnState.SelectingPower:
                    _host.Shoot(_host.GetCue().GetPower());
                    break;
            }
        }

        /// <inheritdoc cref="TurnController.HandleRightClick"/>
        public override void HandleRightClick(TurnState state)
        {
            if (state == TurnState.SelectingPower)
            {
                _host.UnlockAngle();
            }
        }
    }
}
