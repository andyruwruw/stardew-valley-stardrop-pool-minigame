using StardropPool.Enums;

namespace StardropPool.Data
{
    /// <summary>
    /// Player editable configuration.
    /// </summary>
    class ModConfig
    {
        /// <summary>
        /// Config loaded by <see cref="ModEntry"/>, defaults until then.
        /// </summary>
        public static ModConfig Current { get; set; } = new ModConfig();

        /// <summary>
        /// Dictates whether the player can play pool at anytime, regardless of NPCs being present.
        /// </summary>
        public bool PlayAnyTime { get; set; } = false;

        /// <summary>
        /// Whether to show particle animations.
        /// </summary>
        public bool ShowParticles { get; set; } = true;

        /// <summary>
        /// Whether to show transition animations.
        /// </summary>
        public bool ShowTransitions { get; set; } = false;

        /// <summary>
        /// How hard every opponent plays.
        /// </summary>
        public DifficultyTier Difficulty { get; set; } = DifficultyTier.Normal;
    }
}
