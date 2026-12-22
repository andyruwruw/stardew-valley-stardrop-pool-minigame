namespace StardropPool.Data
{
    /// <summary>
    /// The farmer's history against one opponent.
    /// </summary>
    class OpponentRecord
    {
        /// <summary>
        /// Games the farmer won.
        /// </summary>
        public int Wins { get; set; }

        /// <summary>
        /// Games the farmer lost, quitting included.
        /// </summary>
        public int Losses { get; set; }

        /// <summary>
        /// Current streak: positive for consecutive farmer wins, negative for consecutive losses.
        /// </summary>
        public int Streak { get; set; }

        /// <summary>
        /// Whether the opponent's first meeting lines have been shown.
        /// </summary>
        public bool RevealSeen { get; set; }

        /// <summary>
        /// Games played.
        /// </summary>
        public int GetGames()
        {
            return Wins + Losses;
        }

        /// <summary>
        /// Records a finished game.
        /// </summary>
        /// <param name="won">Whether the farmer won.</param>
        public void Add(bool won)
        {
            if (won)
            {
                Wins += 1;
                Streak = Streak > 0 ? Streak + 1 : 1;
            }
            else
            {
                Losses += 1;
                Streak = Streak < 0 ? Streak - 1 : -1;
            }
        }
    }
}
