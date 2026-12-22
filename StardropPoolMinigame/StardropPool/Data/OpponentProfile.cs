using Microsoft.Xna.Framework;
using MinigameFramework.Enums;
using StardropPool.AI;
using StardropPool.Constants;

namespace StardropPool.Data
{
    /// <summary>
    /// A townsperson you can challenge, with how they play.
    /// </summary>
    class OpponentProfile
    {
        /// <summary>
        /// Every challengeable opponent in unlock order, weakest first. Beating one unlocks the next.
        /// </summary>
        public static readonly IReadOnlyList<OpponentProfile> All = new List<OpponentProfile>
        {
            new OpponentProfile(
                DisplayableNPC.Sam,
                "Sam",
                "sam",
                new SkillTraits(
                    aimAccuracy: 0.35f,
                    powerControl: 0.35f,
                    shotDepth: 0.1f,
                    positionPlay: 0.1f,
                    breakStrength: 0.5f,
                    confidence: 0.75f,
                    safetyPlay: 0.05f,
                    thinkTime: 0.3f,
                    tiltSusceptibility: 0.8f
                ),
                TextureConstants.Cue.Sam,
                SoundConstants.SamTheme
            ),
            new OpponentProfile(
                DisplayableNPC.Sebastian,
                "Sebastian",
                "sebastian",
                new SkillTraits(
                    aimAccuracy: 0.6f,
                    powerControl: 0.55f,
                    shotDepth: 0.4f,
                    positionPlay: 0.35f,
                    breakStrength: 0.7f,
                    confidence: 0.55f,
                    safetyPlay: 0.4f,
                    thinkTime: 0.6f,
                    tiltSusceptibility: 0.3f
                ),
                TextureConstants.Cue.Sebastian,
                SoundConstants.SebastianTheme
            ),
            new OpponentProfile(
                DisplayableNPC.Abigail,
                "Abigail",
                "abigail",
                new SkillTraits(
                    aimAccuracy: 0.72f,
                    powerControl: 0.65f,
                    shotDepth: 0.6f,
                    positionPlay: 0.5f,
                    breakStrength: 0.85f,
                    confidence: 0.85f,
                    safetyPlay: 0.25f,
                    thinkTime: 0.4f,
                    tiltSusceptibility: 0.5f
                ),
                TextureConstants.Cue.Abigail,
                SoundConstants.AbigailTheme
            ),
            new OpponentProfile(
                DisplayableNPC.Gus,
                "Gus",
                "gus",
                new SkillTraits(
                    aimAccuracy: 0.88f,
                    powerControl: 0.85f,
                    shotDepth: 0.9f,
                    positionPlay: 0.8f,
                    breakStrength: 0.9f,
                    confidence: 0.5f,
                    safetyPlay: 0.8f,
                    thinkTime: 0.8f,
                    tiltSusceptibility: 0.1f
                ),
                TextureConstants.Cue.Gus,
                SoundConstants.GusTheme
            ),
        };

        /// <summary>
        /// Instantiates an <see cref="OpponentProfile"/>.
        /// </summary>
        public OpponentProfile(
            DisplayableNPC npc,
            string name,
            string translationPrefix,
            SkillTraits traits,
            Rectangle cue,
            string theme
        )
        {
            Npc = npc;
            Name = name;
            TranslationPrefix = translationPrefix;
            Traits = traits;
            Cue = cue;
            Theme = theme;
        }

        /// <summary>
        /// Portrait and identity.
        /// </summary>
        public DisplayableNPC Npc { get; }

        /// <summary>
        /// Display name, also the game's internal NPC name used for friendship.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Start of this opponent's i18n keys, such as <c>sam</c>.
        /// </summary>
        public string TranslationPrefix { get; }

        /// <summary>
        /// How they play before difficulty and record adjustments.
        /// </summary>
        public SkillTraits Traits { get; }

        /// <summary>
        /// Cue sprite.
        /// </summary>
        public Rectangle Cue { get; }

        /// <summary>
        /// Music played during their games.
        /// </summary>
        public string Theme { get; }

        /// <summary>
        /// Position in <see cref="All"/>.
        /// </summary>
        public int GetIndex()
        {
            return ((List<OpponentProfile>)All).IndexOf(this);
        }

        /// <summary>
        /// Whether the opponent can be challenged: the first always, the rest once the one before has been beaten.
        /// </summary>
        public bool IsUnlocked()
        {
            int index = GetIndex();

            return index <= 0 || RecordStore.Get(All[index - 1]).Wins > 0;
        }
    }
}
