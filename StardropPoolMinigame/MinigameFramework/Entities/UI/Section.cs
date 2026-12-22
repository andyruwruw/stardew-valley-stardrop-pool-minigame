using Microsoft.Xna.Framework;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities.UI
{
    /// <summary>
    /// Container of entities!
    /// </summary>
    class Section : Entity
    {
        /// <summary>
        /// Instantiates a new <see cref="Section"/>.
        /// </summary>
        public Section(
            EntityOptions? options = null
        ) : base(
            options
        )
        {
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"section-{_key}";
        }

        /// <inheritdoc cref="IEntity.ShouldDrawChildren"/>
        public override bool ShouldDrawChildren()
        {
            return true;
        }

        /// <inheritdoc cref="IEntity.ShouldDrawSelf"/>
        public override bool ShouldDrawSelf()
        {
            return false;
        }
    }
}
