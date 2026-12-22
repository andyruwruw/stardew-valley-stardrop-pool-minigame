using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MinigameFramework.Entities;
using StardropPool.Enums;
using StardropPool.Render;

namespace StardropPool.Entities.Game.Table
{
    /// <summary>
    /// One tile of a <see cref="Table"/>: felt, an edge, a corner or a pocket.
    /// </summary>
    class TableSegment : Entity
    {
        /// <summary>
        /// Layer depth added to the front half so rails sit above balls.
        /// </summary>
        public const float FrontLayerOffset = 0.004f;

        /// <summary>
        /// Kind of segment.
        /// </summary>
        protected TableSegmentType _type;

        /// <summary>
        /// Row position in table.
        /// </summary>
        protected int _rowIndex;

        /// <summary>
        /// Column position in table.
        /// </summary>
        protected int _columnIndex;

        /// <summary>
        /// Instantiates a <see cref="TableSegment"/>.
        /// </summary>
        /// <param name="options">Layout, interaction and transition settings.</param>
        /// <param name="type">Kind of segment.</param>
        /// <param name="row">Row position in table.</param>
        /// <param name="column">Column position in table.</param>
        public TableSegment(
            EntityOptions? options = null,
            TableSegmentType? type = TableSegmentType.Felt,
            int row = 0,
            int column = 0
        ) : base(
            options
        )
        {
            _type = type ?? TableSegmentType.Felt;
            _rowIndex = row;
            _columnIndex = column;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return Textures.GetTableSegmentBackFromType(_type).Height;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"table-segment-{_rowIndex}-{_columnIndex}-{_type}-{_key}";
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return Textures.GetTableSegmentBackFromType(_type).Width;
        }

        /// <inheritdoc cref="Entity.DrawSelf"/>
        protected override void DrawSelf(
            SpriteBatch batch,
            Vector2 destination,
            Rectangle source,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        )
        {
            base.DrawSelf(batch, destination, source, color, rotation, origin, scale, effects, layerDepth);

            if (_type == TableSegmentType.Felt || _type == TableSegmentType.Empty)
            {
                return;
            }

            base.DrawSelf(
                batch,
                destination,
                Textures.GetTableSegmentFrontFromType(_type),
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth + FrontLayerOffset
            );
        }

        /// <inheritdoc cref="Entity.GetSource"/>
        protected override Rectangle GetSource(Rectangle? overrideSource = null)
        {
            return Textures.GetTableSegmentBackFromType(_type);
        }

        /// <inheritdoc cref="Entity.GetTileset"/>
        protected override Texture2D? GetTileset()
        {
            return Textures.Tileset.Default;
        }
    }
}
