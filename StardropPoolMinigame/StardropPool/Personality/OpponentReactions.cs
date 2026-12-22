using MinigameFramework.Enums;

namespace StardropPool.Personality
{
    /// <summary>
    /// How each opponent reacts to each moment: the face they make, the line key, and which moment wins when several happen at once.
    /// </summary>
    static class OpponentReactions
    {
        /// <summary>
        /// Line key suffix, priority (higher wins) and default face per trigger.
        /// </summary>
        private static readonly IReadOnlyDictionary<ReactionTrigger, (string Key, int Priority, PortraitEmotion Emotion)> Defaults =
            new Dictionary<ReactionTrigger, (string, int, PortraitEmotion)>
            {
                { ReactionTrigger.Wins, ("wins", 100, PortraitEmotion.Laugh) },
                { ReactionTrigger.Loses, ("loses", 100, PortraitEmotion.Sad) },
                { ReactionTrigger.Scratch, ("scratch", 80, PortraitEmotion.Shock) },
                { ReactionTrigger.PlayerScratch, ("player-scratch", 80, PortraitEmotion.Laugh) },
                { ReactionTrigger.GivenScore, ("given-score", 75, PortraitEmotion.Laugh) },
                { ReactionTrigger.Foul, ("foul", 70, PortraitEmotion.Sad) },
                { ReactionTrigger.PlayerFoul, ("player-foul", 70, PortraitEmotion.Devious) },
                { ReactionTrigger.Run, ("run", 60, PortraitEmotion.Determined) },
                { ReactionTrigger.PlayerRun, ("player-run", 60, PortraitEmotion.Shock) },
                { ReactionTrigger.Group, ("group", 50, PortraitEmotion.Default) },
                { ReactionTrigger.Scores, ("scores", 40, PortraitEmotion.Laugh) },
                { ReactionTrigger.PlayerScores, ("player-score", 40, PortraitEmotion.Default) },
                { ReactionTrigger.NearMiss, ("near-miss", 30, PortraitEmotion.Sad) },
                { ReactionTrigger.PlayerNearMiss, ("player-near-miss", 30, PortraitEmotion.Devious) },
            };

        /// <summary>
        /// Faces that differ from the default for a particular opponent.
        /// </summary>
        private static readonly IReadOnlyDictionary<(DisplayableNPC, ReactionTrigger), PortraitEmotion> Overrides =
            new Dictionary<(DisplayableNPC, ReactionTrigger), PortraitEmotion>
            {
                { (DisplayableNPC.Sebastian, ReactionTrigger.Scores), PortraitEmotion.StraightFace },
                { (DisplayableNPC.Sebastian, ReactionTrigger.PlayerScores), PortraitEmotion.StraightFace },
                { (DisplayableNPC.Sebastian, ReactionTrigger.Run), PortraitEmotion.Devious },
                { (DisplayableNPC.Sebastian, ReactionTrigger.Wins), PortraitEmotion.Devious },
                { (DisplayableNPC.Sam, ReactionTrigger.Scratch), PortraitEmotion.Laugh },
                { (DisplayableNPC.Sam, ReactionTrigger.PlayerScores), PortraitEmotion.Shock },
                { (DisplayableNPC.Abigail, ReactionTrigger.PlayerRun), PortraitEmotion.Glare },
                { (DisplayableNPC.Abigail, ReactionTrigger.Foul), PortraitEmotion.Glare },
                { (DisplayableNPC.Gus, ReactionTrigger.PlayerScores), PortraitEmotion.Laugh },
                { (DisplayableNPC.Gus, ReactionTrigger.Loses), PortraitEmotion.Laugh },
                { (DisplayableNPC.Gus, ReactionTrigger.Run), PortraitEmotion.Powerful },
            };

        /// <summary>
        /// i18n key suffix for a trigger, such as <c>scores</c>.
        /// </summary>
        public static string GetKey(ReactionTrigger trigger)
        {
            return Defaults[trigger].Key;
        }

        /// <summary>
        /// Which trigger wins when several happen on one shot; higher wins.
        /// </summary>
        public static int GetPriority(ReactionTrigger trigger)
        {
            return Defaults[trigger].Priority;
        }

        /// <summary>
        /// Face an opponent makes for a trigger.
        /// </summary>
        public static PortraitEmotion GetEmotion(
            DisplayableNPC npc,
            ReactionTrigger trigger
        )
        {
            return Overrides.TryGetValue((npc, trigger), out PortraitEmotion emotion) ? emotion : Defaults[trigger].Emotion;
        }
    }
}
