using System.Text.Json;
using StardewValley;

namespace StardropPool.Data
{
    /// <summary>
    /// Reads and writes opponent records in the current farmer's mod data, so each farmer keeps their own history.
    /// </summary>
    static class RecordStore
    {
        /// <summary>
        /// Prefix of every record key in <see cref="Farmer.modData"/>.
        /// </summary>
        public const string KeyPrefix = "andyruwruw.StardropPoolMinigame/record/";

        /// <summary>
        /// The current farmer's record against an opponent, empty if they have never played.
        /// </summary>
        /// <param name="opponent">Opponent to look up.</param>
        public static OpponentRecord Get(OpponentProfile opponent)
        {
            if (Game1.player == null || !Game1.player.modData.TryGetValue(GetKey(opponent), out string? json))
            {
                return new OpponentRecord();
            }

            try
            {
                return JsonSerializer.Deserialize<OpponentRecord>(json) ?? new OpponentRecord();
            }
            catch (JsonException)
            {
                return new OpponentRecord();
            }
        }

        /// <summary>
        /// Saves the current farmer's record against an opponent.
        /// </summary>
        /// <param name="opponent">Opponent the record is against.</param>
        /// <param name="record">Record to save.</param>
        public static void Save(
            OpponentProfile opponent,
            OpponentRecord record
        )
        {
            if (Game1.player == null)
            {
                return;
            }

            Game1.player.modData[GetKey(opponent)] = JsonSerializer.Serialize(record);
        }

        /// <summary>
        /// Adds a finished game to the current farmer's record.
        /// </summary>
        /// <param name="opponent">Opponent played.</param>
        /// <param name="won">Whether the farmer won.</param>
        public static void AddResult(
            OpponentProfile opponent,
            bool won
        )
        {
            OpponentRecord record = Get(opponent);

            record.Add(won);
            Save(opponent, record);
        }

        /// <summary>
        /// Mod data key for an opponent.
        /// </summary>
        private static string GetKey(OpponentProfile opponent)
        {
            return KeyPrefix + opponent.TranslationPrefix;
        }
    }
}
