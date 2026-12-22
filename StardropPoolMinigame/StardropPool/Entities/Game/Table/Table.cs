using Microsoft.Xna.Framework;
using MinigameFramework.Constants;
using MinigameFramework.Entities;
using MinigameFramework.Enums;
using StardropPool.Constants;
using StardropPool.Enums;

namespace StardropPool.Entities.Game.Table
{
    /// <summary>
    /// The pool table: a ring of rail and pocket segments around felt, plus the geometry balls play on.
    /// </summary>
    class Table : Entity
    {
        /// <summary>
        /// Rail, pocket and corner segments are this many minigame units square.
        /// </summary>
        public const int SegmentSize = GenericRenderConstants.TileSize * 2;

        /// <summary>
        /// Felt tiles are this many minigame units square.
        /// </summary>
        public const int FeltSize = GenericRenderConstants.TileSize;

        /// <summary>
        /// Segments across the classic table, odd so a side pocket sits in the middle.
        /// </summary>
        public const int Columns = 11;

        /// <summary>
        /// Segments down the classic table.
        /// </summary>
        public const int Rows = 6;

        /// <summary>
        /// Layout type.
        /// </summary>
        private readonly TableType _type;

        /// <summary>
        /// Area balls roll within, inside the rails.
        /// </summary>
        private readonly MinigameFramework.Structures.Primitives.Rectangle _playfield;

        /// <summary>
        /// Centers of every pocket.
        /// </summary>
        private readonly List<Vector2> _pockets = new List<Vector2>();

        /// <summary>
        /// Instantiates a <see cref="Table"/>.
        /// </summary>
        /// <remarks>
        /// Every layout currently builds the classic six pocket table.
        /// </remarks>
        /// <param name="options">Layout, interaction and transition settings. The anchor is the table's top left.</param>
        /// <param name="type">Layout type.</param>
        public Table(
            EntityOptions? options = null,
            TableType? type = TableType.Classic
        ) : base(
            options
        )
        {
            _type = type ?? TableType.Classic;

            float inset = RenderConstants.Entities.TableSegment.SpaceToBounceableSurface;

            _playfield = new MinigameFramework.Structures.Primitives.Rectangle(
                new Vector2(_anchor.X + inset, _anchor.Y + inset),
                Columns * SegmentSize - inset * 2,
                Rows * SegmentSize - inset * 2
            );

            BuildSegments();
            BuildPockets();
        }

        /// <summary>
        /// Default anchor that centers the table horizontally near the bottom of the screen.
        /// </summary>
        public static Vector2 GetDefaultAnchor()
        {
            return new Vector2(
                (GenericRenderConstants.MinigameScreen.Width - Columns * SegmentSize) / 2f,
                GenericRenderConstants.MinigameScreen.Height - Rows * SegmentSize - 8f
            );
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            return Rows * SegmentSize;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"table-{_type}-{_key}";
        }

        /// <summary>
        /// Area balls roll within, inside the rails.
        /// </summary>
        public MinigameFramework.Structures.Primitives.Rectangle GetPlayfield()
        {
            return _playfield;
        }

        /// <summary>
        /// Centers of every pocket.
        /// </summary>
        public IReadOnlyList<Vector2> GetPockets()
        {
            return _pockets;
        }

        /// <summary>
        /// Where the cue ball starts, a quarter of the way along the playfield.
        /// </summary>
        public Vector2 GetHeadSpot()
        {
            return new Vector2(
                _playfield.GetAnchor().X + _playfield.GetWidth() * 0.25f,
                _playfield.GetCenter().Y
            );
        }

        /// <summary>
        /// Where the front ball of the rack sits, three quarters of the way along the playfield.
        /// </summary>
        public Vector2 GetFootSpot()
        {
            return new Vector2(
                _playfield.GetAnchor().X + _playfield.GetWidth() * 0.75f,
                _playfield.GetCenter().Y
            );
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            return Columns * SegmentSize;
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

        /// <summary>
        /// Picks the segment for a ring position of the classic layout.
        /// </summary>
        /// <param name="row">Row in the ring.</param>
        /// <param name="column">Column in the ring.</param>
        private static TableSegmentType GetRingSegment(
            int row,
            int column
        )
        {
            bool top = row == 0;
            bool bottom = row == Rows - 1;
            bool left = column == 0;
            bool right = column == Columns - 1;
            int middle = Columns / 2;

            if (top && left) return TableSegmentType.NorthWestPocket;
            if (top && right) return TableSegmentType.NorthEastPocket;
            if (bottom && left) return TableSegmentType.SouthWestPocket;
            if (bottom && right) return TableSegmentType.SouthEastPocket;
            if (top && column == middle) return TableSegmentType.NorthPocket;
            if (bottom && column == middle) return TableSegmentType.SouthPocket;
            if (top && column == 1) return TableSegmentType.NorthWestEdge;
            if (top && column == Columns - 2) return TableSegmentType.NorthEastEdge;
            if (bottom && column == 1) return TableSegmentType.SouthWestEdge;
            if (bottom && column == Columns - 2) return TableSegmentType.SouthEastEdge;
            if (top) return TableSegmentType.NorthEdge;
            if (bottom) return TableSegmentType.SouthEdge;
            if (left) return TableSegmentType.WestEdge;
            return TableSegmentType.EastEdge;
        }

        /// <summary>
        /// Lays out the rail ring and fills the middle with felt.
        /// </summary>
        private void BuildSegments()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    bool ring = row == 0 || row == Rows - 1 || column == 0 || column == Columns - 1;

                    if (!ring)
                    {
                        continue;
                    }

                    _children.Add(CreateSegment(
                        GetRingSegment(row, column),
                        row,
                        column,
                        new Vector2(_anchor.X + column * SegmentSize, _anchor.Y + row * SegmentSize)
                    ));
                }
            }

            int feltColumns = (Columns - 2) * SegmentSize / FeltSize;
            int feltRows = (Rows - 2) * SegmentSize / FeltSize;

            for (int row = 0; row < feltRows; row++)
            {
                for (int column = 0; column < feltColumns; column++)
                {
                    _children.Add(CreateSegment(
                        TableSegmentType.Felt,
                        row,
                        column,
                        new Vector2(_anchor.X + SegmentSize + column * FeltSize, _anchor.Y + SegmentSize + row * FeltSize)
                    ));
                }
            }
        }

        /// <summary>
        /// Places pockets at the playfield corners and the middle of the long sides.
        /// </summary>
        private void BuildPockets()
        {
            Vector2 topLeft = _playfield.GetAnchor();
            float width = _playfield.GetWidth();
            float height = _playfield.GetHeight();

            _pockets.Add(topLeft);
            _pockets.Add(new Vector2(topLeft.X + width / 2f, topLeft.Y));
            _pockets.Add(new Vector2(topLeft.X + width, topLeft.Y));
            _pockets.Add(new Vector2(topLeft.X, topLeft.Y + height));
            _pockets.Add(new Vector2(topLeft.X + width / 2f, topLeft.Y + height));
            _pockets.Add(new Vector2(topLeft.X + width, topLeft.Y + height));
        }

        /// <summary>
        /// Creates a segment pinned to an absolute position.
        /// </summary>
        private TableSegment CreateSegment(
            TableSegmentType type,
            int row,
            int column,
            Vector2 anchor
        )
        {
            return new TableSegment(
                options: new EntityOptions
                {
                    Anchor = anchor,
                    Position = Position.Absolute,
                    LayerDepth = _layerDepth,
                },
                type: type,
                row: row,
                column: column
            );
        }
    }
}
