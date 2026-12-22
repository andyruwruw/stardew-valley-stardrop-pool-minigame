using StardropPool.Data;
using StardropPool.Entities.Popups;

namespace StardropPool.Personality
{
    /// <summary>
    /// Puts an opponent's reactions on screen as play happens.
    /// </summary>
    class OpponentPersonality
    {
        /// <summary>
        /// Who is reacting.
        /// </summary>
        private readonly OpponentProfile _opponent;

        /// <summary>
        /// Where reactions appear.
        /// </summary>
        private readonly ReactionBubble _bubble;

        /// <summary>
        /// Source of randomness for line variations.
        /// </summary>
        private readonly Random _random;

        /// <summary>
        /// Instantiates an <see cref="OpponentPersonality"/>.
        /// </summary>
        /// <param name="opponent">Who is reacting.</param>
        /// <param name="bubble">Where reactions appear.</param>
        /// <param name="random">Source of randomness for line variations.</param>
        public OpponentPersonality(
            OpponentProfile opponent,
            ReactionBubble bubble,
            Random random
        )
        {
            _opponent = opponent;
            _bubble = bubble;
            _random = random;
        }

        /// <summary>
        /// Reacts to the most important of several moments that have lines.
        /// </summary>
        /// <param name="triggers">What happened.</param>
        public void React(IEnumerable<ReactionTrigger> triggers)
        {
            foreach (ReactionTrigger trigger in triggers.Distinct().OrderByDescending(OpponentReactions.GetPriority))
            {
                string? line = OpponentDialogue.GetReaction(_opponent, trigger, _random);

                if (line == null)
                {
                    continue;
                }

                _bubble.React(OpponentReactions.GetEmotion(_opponent.Npc, trigger), line);
                return;
            }
        }
    }
}
