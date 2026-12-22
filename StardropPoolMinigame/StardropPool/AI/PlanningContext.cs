using StardropPool.Enums;
using StardropPool.Rules;
using StardropPool.Simulation;

namespace StardropPool.AI
{
    /// <summary>
    /// Everything a computer player knows when planning a shot.
    /// </summary>
    class PlanningContext
    {
        /// <summary>
        /// Instantiates a <see cref="PlanningContext"/>.
        /// </summary>
        /// <param name="table">Table to plan on; not changed.</param>
        /// <param name="rules">Rules deciding what is legal.</param>
        /// <param name="shot">Situation the shot will be judged in.</param>
        /// <param name="traits">Who is planning.</param>
        public PlanningContext(
            TableState table,
            IRules rules,
            ShotContext shot,
            SkillTraits traits
        )
        {
            Table = table;
            Rules = rules;
            Shot = shot;
            Traits = traits;
        }

        /// <summary>
        /// Table to plan on.
        /// </summary>
        public TableState Table { get; }

        /// <summary>
        /// Rules deciding what is legal.
        /// </summary>
        public IRules Rules { get; }

        /// <summary>
        /// Situation the shot will be judged in.
        /// </summary>
        public ShotContext Shot { get; }

        /// <summary>
        /// Who is planning.
        /// </summary>
        public SkillTraits Traits { get; }

        /// <summary>
        /// Whether a ball may legally be hit first, respecting the kitchen restriction.
        /// </summary>
        /// <param name="number">Ball number.</param>
        public bool IsLegalFirstContact(int number)
        {
            if (!Rules.IsLegalTarget(Shot.ShooterGroup, number, Shot.Remaining))
            {
                return false;
            }

            return !Shot.KitchenOnly || Table.Balls[number].Position.X > Shot.HeadStringX;
        }

        /// <summary>
        /// Whether a ball may legally drop on this shot.
        /// </summary>
        /// <param name="number">Ball number.</param>
        public bool IsLegalToPocket(int number)
        {
            if (number == BallNumbers.Eight)
            {
                return Rules.IsOnEightBall(Shot.ShooterGroup, Shot.Remaining);
            }

            return !BallNumbers.IsAssigned(Shot.ShooterGroup) || BallNumbers.GetGroup(number) == Shot.ShooterGroup;
        }

        /// <summary>
        /// Whether the shooter must call a pocket and may only drop the eight there.
        /// </summary>
        public bool IsOnEightBall()
        {
            return Rules.IsOnEightBall(Shot.ShooterGroup, Shot.Remaining);
        }
    }
}
