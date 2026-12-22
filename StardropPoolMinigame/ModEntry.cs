using StardewValley;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using MinigameFramework.Utilities;
using StardropPool.AI.Modifiers;
using StardropPool.Data;
using StardropPool.Enums;
using StardropPool.Integrations;

namespace StardropPool
{
    public class ModEntry : Mod
    {
        /// <summary>
        /// Generic Mod Config Menu's mod id.
        /// </summary>
        public const string ConfigMenuId = "spacechase0.GenericModConfigMenu";

        /// <summary>
        /// Mod entry.
        /// </summary>
        public override void Entry(IModHelper helper)
        {
            // Multiplayer.SetHelper(helper);
            Logger.SetMonitor(Monitor);
            Translations.SetHelper(helper.Translation);
            ModConfig.Current = helper.ReadConfig<ModConfig>();

            helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            helper.Events.Input.ButtonPressed += OnButtonPressed;

#if DEBUG
            foreach (string violation in OpponentTraitResolver.FindOrderViolations())
            {
                Monitor.Log($"Opponent order broken: {violation}", LogLevel.Error);
            }
#endif
        }

        /// <summary>
        /// Adds the difficulty to Generic Mod Config Menu when it is installed.
        /// </summary>
        private void OnGameLaunched(
            object? sender,
            GameLaunchedEventArgs e
        )
        {
            IGenericModConfigMenuApi? menu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(ConfigMenuId);

            if (menu == null)
            {
                return;
            }

            menu.Register(
                ModManifest,
                () => ModConfig.Current = new ModConfig(),
                () => Helper.WriteConfig(ModConfig.Current)
            );
            menu.AddTextOption(
                ModManifest,
                () => ModConfig.Current.Difficulty.ToString(),
                value => ModConfig.Current.Difficulty = Enum.Parse<DifficultyTier>(value),
                () => Translations.GetTranslation("config.difficulty.name"),
                () => Translations.GetTranslation("config.difficulty.description"),
                Enum.GetNames<DifficultyTier>(),
                value => Translations.GetTranslation($"config.difficulty.{value.ToLowerInvariant()}")
            );
        }

        /// <summary>
        /// Hanldes button presses. No need to handle after start, as button presses are passed to minigames.
        /// </summary>
        private void OnButtonPressed(
            object? sender,
            ButtonPressedEventArgs e
        ) {
            if (!Context.IsWorldReady)
            {
                return;
            }

            if (e.Button.IsActionButton() && !typeof(StardropPoolMinigame).IsInstanceOfType(Game1.currentMinigame)) //  && PoolTableDetector.IsPoolTable()
            {
                Logger.Debug("StardropPoolMinigame recieved Action Button");
                StartGame();
            }
        }

        /// <summary>
        /// Starts the minigame.
        /// </summary>
        private void StartGame()
        {
            Game1.currentMinigame = new StardropPoolMinigame();
        }

        /// <summary>
        /// A message!
        /// </summary>
        private void OnModMessageRecieved(
            object sender,
            ModMessageReceivedEventArgs e
        )
        {
            //if (e.FromModID == ModManifest.UniqueID)
            //{
            //    IModMessage message;

            //    switch (e.Type)
            //    {
            //        case "Test":
            //            message = e.ReadAs<IModMessage>();
            //            break;
            //        default:
            //            break;
            //    }
            //}
        }
    }
}
