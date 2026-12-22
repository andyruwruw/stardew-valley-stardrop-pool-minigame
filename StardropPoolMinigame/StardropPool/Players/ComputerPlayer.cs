using StardropPool.AI;
using StardropPool.AI.Modifiers;
using StardropPool.Data;

namespace StardropPool.Players
{
    /// <summary>
    /// A townsperson at the table, planning shots by their traits and getting rattled as the game goes.
    /// </summary>
    class ComputerPlayer : PoolPlayer
    {
        /// <summary>
        /// Instantiates a <see cref="ComputerPlayer"/>.
        /// </summary>
        /// <param name="profile">Who is playing.</param>
        /// <param name="traits">How they play this game, after difficulty and record.</param>
        /// <param name="random">Source of randomness, seedable for tests.</param>
        public ComputerPlayer(
            OpponentProfile profile,
            SkillTraits traits,
            Random random
        ) : base(
            profile.Name,
            false
        )
        {
            Profile = profile;
            Traits = traits;
            Random = random;
        }

        /// <summary>
        /// Who is playing.
        /// </summary>
        public OpponentProfile Profile { get; }

        /// <summary>
        /// How they play this game before tilt.
        /// </summary>
        public SkillTraits Traits { get; }

        /// <summary>
        /// Source of randomness.
        /// </summary>
        public Random Random { get; }

        /// <summary>
        /// How rattled they are.
        /// </summary>
        public MoodState Mood { get; } = new MoodState();

        /// <summary>
        /// Traits for the next shot, tilt included.
        /// </summary>
        public SkillTraits GetCurrentTraits()
        {
            return new TiltModifier(Mood.Tilt).Apply(Traits);
        }
    }
}
