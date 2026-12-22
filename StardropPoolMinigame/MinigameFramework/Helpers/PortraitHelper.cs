using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Constants;
using MinigameFramework.Enums;

namespace MinigameFramework.Helpers
{
    /// <summary>
    /// Aid's in portrait fetching.
    /// </summary>
    static class PortraitHelper
    {
        /// <summary>
        /// Portrait sheet index per emotion for NPCs whose sheets have been mapped.
        /// </summary>
        private static readonly IReadOnlyDictionary<DisplayableNPC, IDictionary<PortraitEmotion, int>> Emotions = new Dictionary<DisplayableNPC, IDictionary<PortraitEmotion, int>>
        {
            { DisplayableNPC.Abigail, GenericTextureConstants.Portrait.Abigail },
            { DisplayableNPC.Gus, GenericTextureConstants.Portrait.Gus },
            { DisplayableNPC.Sam, GenericTextureConstants.Portrait.Sam },
            { DisplayableNPC.Sebastian, GenericTextureConstants.Portrait.Sebastian },
        };

        /// <summary>
        /// Retrieves a given portrait for a character and emotion.
        /// </summary>
        /// <remarks>
        /// Unmapped NPCs and emotions use index 0, the neutral face at the start of every vanilla portrait sheet.
        /// </remarks>
        /// <param name="name">NPC name.</param>
        /// <param name="emotion">Emotion Displayed.</param>
        public static int GetPortraitIndex(
            DisplayableNPC name,
            PortraitEmotion emotion = PortraitEmotion.Default
        )
        {
            if (Emotions.TryGetValue(name, out IDictionary<PortraitEmotion, int>? indices)
                && indices.TryGetValue(emotion, out int index))
            {
                return index;
            }

            return 0;
        }
    }
}
