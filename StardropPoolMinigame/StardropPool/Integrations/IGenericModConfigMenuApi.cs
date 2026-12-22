using StardewModdingAPI;

namespace StardropPool.Integrations
{
    /// <summary>
    /// The parts of Generic Mod Config Menu's API this mod uses.
    /// </summary>
    public interface IGenericModConfigMenuApi
    {
        /// <summary>
        /// Registers a mod's config menu.
        /// </summary>
        void Register(
            IManifest mod,
            Action reset,
            Action save,
            bool titleScreenOnly = false
        );

        /// <summary>
        /// Adds a dropdown or text option.
        /// </summary>
        void AddTextOption(
            IManifest mod,
            Func<string> getValue,
            Action<string> setValue,
            Func<string> name,
            Func<string>? tooltip = null,
            string[]? allowedValues = null,
            Func<string, string>? formatAllowedValue = null,
            string? fieldId = null
        );
    }
}
