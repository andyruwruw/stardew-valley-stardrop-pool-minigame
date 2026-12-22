namespace StardropPool.AI.Modifiers
{
    /// <summary>
    /// Adjusts how an opponent plays.
    /// </summary>
    interface ITraitModifier
    {
        /// <summary>
        /// Adjusted copy of the traits.
        /// </summary>
        /// <param name="traits">Traits to adjust.</param>
        SkillTraits Apply(SkillTraits traits);
    }
}
