using MinigameFramework.Render.Filters.Transitions;
using Microsoft.Xna.Framework;
using MinigameFramework.Enums;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities
{
    /// <summary>
    /// Layout, interaction and transition settings shared by every <see cref="Entity"/>.
    /// </summary>
    /// <remarks>
    /// Unset values fall back to the entity's defaults, see <see cref="Merge"/>.
    /// </remarks>
    class EntityOptions
    {
        /// <summary>
        /// Parent entity.
        /// </summary>
        public IEntity? Parent { get; set; }

        /// <summary>
        /// Unique key, a GUID when unset.
        /// </summary>
        public string? Key { get; set; }

        /// <summary>
        /// Top left position in minigame coordinates.
        /// </summary>
        public Vector2? Anchor { get; set; }

        /// <summary>
        /// How the entity is placed relative to its parent.
        /// </summary>
        public Position? Position { get; set; }

        /// <summary>
        /// Initial children.
        /// </summary>
        public IList<IEntity>? Children { get; set; }

        /// <summary>
        /// Layer depth for rendering.
        /// </summary>
        public float? LayerDepth { get; set; }

        /// <summary>
        /// Whether the entity reacts to hover.
        /// </summary>
        public bool? IsHoverable { get; set; }

        /// <summary>
        /// Whether the entity reacts to clicks.
        /// </summary>
        public bool? IsInteractable { get; set; }

        /// <summary>
        /// Transition played when entering.
        /// </summary>
        public ITransition? EnteringTransition { get; set; }

        /// <summary>
        /// Transition played when exiting.
        /// </summary>
        public ITransition? ExitingTransition { get; set; }

        /// <summary>
        /// Whether children are laid out in a row instead of a column.
        /// </summary>
        public bool? IsRow { get; set; }

        /// <summary>
        /// Whether to center children.
        /// </summary>
        public bool? CenterContent { get; set; }

        /// <summary>
        /// Whether to center within the parent.
        /// </summary>
        public bool? Center { get; set; }

        /// <summary>
        /// Scroll offset applied to content.
        /// </summary>
        public Vector2? ContentOffset { get; set; }

        /// <summary>
        /// Whether the entity sits at its parent's content origin, outside the flow.
        /// </summary>
        public bool? FixedPosition { get; set; }

        /// <summary>
        /// Space between children.
        /// </summary>
        public float? Gap { get; set; }

        /// <summary>
        /// Explicit height, negative to follow content.
        /// </summary>
        public float? Height { get; set; }

        /// <summary>
        /// Margin applied to every side not set individually.
        /// </summary>
        public float? Margin { get; set; }

        /// <summary>
        /// Bottom margin.
        /// </summary>
        public float? MarginBottom { get; set; }

        /// <summary>
        /// Left margin.
        /// </summary>
        public float? MarginLeft { get; set; }

        /// <summary>
        /// Right margin.
        /// </summary>
        public float? MarginRight { get; set; }

        /// <summary>
        /// Top margin.
        /// </summary>
        public float? MarginTop { get; set; }

        /// <summary>
        /// Maximum height, negative for none.
        /// </summary>
        public float? MaxHeight { get; set; }

        /// <summary>
        /// Maximum width, negative for none.
        /// </summary>
        public float? MaxWidth { get; set; }

        /// <summary>
        /// Minimum height, negative for none.
        /// </summary>
        public float? MinHeight { get; set; }

        /// <summary>
        /// Minimum width, negative for none.
        /// </summary>
        public float? MinWidth { get; set; }

        /// <summary>
        /// Whether content may overflow the bounds.
        /// </summary>
        public bool? Overflow { get; set; }

        /// <summary>
        /// Padding applied to every side not set individually.
        /// </summary>
        public float? Padding { get; set; }

        /// <summary>
        /// Bottom padding.
        /// </summary>
        public float? PaddingBottom { get; set; }

        /// <summary>
        /// Left padding.
        /// </summary>
        public float? PaddingLeft { get; set; }

        /// <summary>
        /// Right padding.
        /// </summary>
        public float? PaddingRight { get; set; }

        /// <summary>
        /// Top padding.
        /// </summary>
        public float? PaddingTop { get; set; }

        /// <summary>
        /// Explicit width, negative to follow content.
        /// </summary>
        public float? Width { get; set; }

        /// <summary>
        /// Fills every unset value in <paramref name="options"/> from <paramref name="defaults"/>.
        /// </summary>
        /// <param name="options">Caller supplied options, may be null.</param>
        /// <param name="defaults">Defaults of the entity type.</param>
        /// <returns>A new merged set of options.</returns>
        public static EntityOptions Merge(
            EntityOptions? options,
            EntityOptions defaults
        )
        {
            if (options == null)
            {
                return defaults;
            }

            return new EntityOptions
            {
                Parent = options.Parent ?? defaults.Parent,
                Key = options.Key ?? defaults.Key,
                Anchor = options.Anchor ?? defaults.Anchor,
                Position = options.Position ?? defaults.Position,
                Children = options.Children ?? defaults.Children,
                LayerDepth = options.LayerDepth ?? defaults.LayerDepth,
                IsHoverable = options.IsHoverable ?? defaults.IsHoverable,
                IsInteractable = options.IsInteractable ?? defaults.IsInteractable,
                EnteringTransition = options.EnteringTransition ?? defaults.EnteringTransition,
                ExitingTransition = options.ExitingTransition ?? defaults.ExitingTransition,
                IsRow = options.IsRow ?? defaults.IsRow,
                CenterContent = options.CenterContent ?? defaults.CenterContent,
                Center = options.Center ?? defaults.Center,
                ContentOffset = options.ContentOffset ?? defaults.ContentOffset,
                FixedPosition = options.FixedPosition ?? defaults.FixedPosition,
                Gap = options.Gap ?? defaults.Gap,
                Height = options.Height ?? defaults.Height,
                Margin = options.Margin ?? defaults.Margin,
                MarginBottom = options.MarginBottom ?? defaults.MarginBottom,
                MarginLeft = options.MarginLeft ?? defaults.MarginLeft,
                MarginRight = options.MarginRight ?? defaults.MarginRight,
                MarginTop = options.MarginTop ?? defaults.MarginTop,
                MaxHeight = options.MaxHeight ?? defaults.MaxHeight,
                MaxWidth = options.MaxWidth ?? defaults.MaxWidth,
                MinHeight = options.MinHeight ?? defaults.MinHeight,
                MinWidth = options.MinWidth ?? defaults.MinWidth,
                Overflow = options.Overflow ?? defaults.Overflow,
                Padding = options.Padding ?? defaults.Padding,
                PaddingBottom = options.PaddingBottom ?? defaults.PaddingBottom,
                PaddingLeft = options.PaddingLeft ?? defaults.PaddingLeft,
                PaddingRight = options.PaddingRight ?? defaults.PaddingRight,
                PaddingTop = options.PaddingTop ?? defaults.PaddingTop,
                Width = options.Width ?? defaults.Width,
            };
        }
    }
}
