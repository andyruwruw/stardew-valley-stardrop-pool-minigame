using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using MinigameFramework.Enums;
using MinigameFramework.Helpers;
using MinigameFramework.Controls;
using MinigameFramework.Render.Filters;
using MinigameFramework.Render.Filters.Transitions;
using MinigameFramework.Constants;
using MinigameFramework.Structures.Primitives;

namespace MinigameFramework.Entities
{
    /// <inheritdoc cref="IEntity"/>
    abstract class Entity : IEntity
    {
        /// <summary>
        /// On click handler.
        /// </summary>
        protected event EventHandler<string>? OnClick;

        /// <summary>
        /// On click handler.
        /// </summary>
        protected event EventHandler<string>? OnClickHeld;

        /// <summary>
        /// On click handler.
        /// </summary>
        protected event EventHandler<string>? OnClickReleased;

        /// <summary>
        /// On hover handler.
        /// </summary>
        protected event EventHandler<string>? OnHover;

        /// <summary>
        /// On key press handler.
        /// </summary>
        protected event EventHandler<string>? OnKeyPress;

        /// <summary>
        /// On key press handler.
        /// </summary>
        protected event EventHandler<string>? OnKeyRelease;

        /// <summary>
        /// On right-click handler.
        /// </summary>
        protected event EventHandler<string>? OnRightClick;

        /// <summary>
        /// On right-click handler.
        /// </summary>
        protected event EventHandler<string>? OnRightClickHeld;

        /// <summary>
        /// On right-click handler.
        /// </summary>
        protected event EventHandler<string>? OnRightClickReleased;

        /// <summary>
        /// On unhover handler.
        /// </summary>
        protected event EventHandler<string>? OnUnhover;

        /// <summary>
        /// Last know location of this element.
        /// </summary>
        protected Vector2 _anchor = Vector2.Zero;

        /// <summary>
        /// Whether children should be centered.
        /// </summary>
        protected bool _centerContent = false;

        /// <summary>
        /// Whether this item should be centered.
        /// </summary>
        protected bool _center = false;

        /// <summary>
        /// Used for scrolling.
        /// </summary>
        protected Vector2 _scroll = Vector2.Zero;

        /// <summary>
        /// Whether to care about sibling entities.
        /// </summary>
        protected bool _fixed = false;

        /// <summary>
        /// Reused buffer for the filters active this frame.
        /// </summary>
        private readonly List<IFilter> _activeFilters = new List<IFilter>();

        /// <summary>
        /// Reused boundary, refreshed on each <see cref="GetBoundary"/> call.
        /// </summary>
        private readonly Structures.Primitives.Rectangle _boundary = new Structures.Primitives.Rectangle(Vector2.Zero, 0f, 0f);

        /// <summary>
        /// Gap between children.
        /// </summary>
        protected float _gap = 0f;

        /// <summary>
        /// Children of this entity.
        /// </summary>
        protected IList<IEntity> _children;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> entering <see cref="Transition"/>.
        /// </summary>
        protected ITransition? _enteringTransition;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> exiting <see cref="Transition"/>.
        /// </summary>
        protected ITransition? _exitingTransition;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> perminant <see cref="IFilter">IFilters</see>.
        /// </summary>
        protected IList<IFilter>? _filters;

        /// <summary>
        /// Percentage of parent to occupy.
        /// <para>Default is -1f which just follows content.</para>
        /// </summary>
        protected float _height = -1f;

        /// <summary>
        /// Can this item be hovered?
        /// </summary>
        protected bool _isHoverable = false;

        /// <summary>
        /// Can this item be clicked?
        /// </summary>
        protected bool _isInteractable = false;

        /// <summary>
        /// Whether the <see cref="Entity"/> is being hovered by the cursor.
        /// </summary>
        protected bool _isHovered = false;

        /// <summary>
        /// Whether the <see cref="Entity"/> is being clicked.
        /// </summary>
        protected bool _isSelected = false;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> unique identifier.
        /// </summary>
        protected string _key;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> layer depth for rendering.
        /// </summary>
        protected float _layerDepth;

        /// <summary>
        /// <see cref="Entity">Entity's</see> bottom margin.
        /// </summary>
        protected float _marginBottom = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> left margin.
        /// </summary>
        protected float _marginLeft = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> right margin.
        /// </summary>
        protected float _marginRight = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> top margin.
        /// </summary>
        protected float _marginTop = 0f;

        /// <summary>
        /// Maximum height this element can be.
        /// <para>Default is -1f which sets no limit.</para>
        /// </summary>
        protected float _maxHeight = -1f;

        /// <summary>
        /// Maximum width this element can be.
        /// <para>Default is -1f which sets no limit.</para>
        /// </summary>
        protected float _maxWidth = -1f;

        /// <summary>
        /// Minimum height this element can be.
        /// </summary>
        protected float _minHeight = -1f;
        /// <para>Default is -1f which sets no limit.</para>

        /// <summary>
        /// Minimum width this element can be.
        /// </summary>
        protected float _minWidth = -1f;
        /// <para>Default is -1f which sets no limit.</para>

        /// <summary>
        /// Whether to show overflow.
        /// </summary>
        protected bool _overflow = false;

        /// <summary>
        /// <see cref="Entity">Entity's</see> bottom padding.
        /// </summary>
        protected float _paddingBottom = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> left padding.
        /// </summary>
        protected float _paddingLeft = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> right padding.
        /// </summary>
        protected float _paddingRight = 0f;

        /// <summary>
        /// <see cref="Entity">Entity's</see> top padding.
        /// </summary>
        protected float _paddingTop = 0f;

        /// <summary>
        /// Entity's parent entity.
        /// </summary>
        protected IEntity? _parent = null;

        /// <summary>
        /// How to position the entity relative to its parent.
        /// </summary>
        protected Position? _position = Position.Relative;

        /// <summary>
        /// Unused :)
        /// </summary>
        protected float _rotation = 0f;

        /// <summary>
        /// Whether this item display children in a row.
        /// </summary>
        protected bool _row = false;

        /// <summary>
        /// Unused :)
        /// </summary>
        protected float _scale = 0f;

        /// <summary>
        /// <see cref="IEntity">IEntity's</see> current <see cref="TransitionState"/>.
        /// </summary>
        protected TransitionState _transitionState;

        /// <summary>
        /// Percentage of parent to occupy.
        /// <para>Default is -1f which just follows content.</para>
        /// </summary>
        protected float _width = -1f;

        /// <summary>
        /// <para>Instantiates an <see cref="Entity"/>.</para>
        /// </summary>
        /// <param name="options">Layout, interaction and transition settings.</param>
        public Entity(EntityOptions? options = null)
        {
            EntityOptions resolved = options ?? new EntityOptions();

            _parent = resolved.Parent;
            _key = resolved.Key ?? Guid.NewGuid().ToString();
            _anchor = resolved.Anchor ?? Vector2.Zero;
            _position = resolved.Position ?? Position.Relative;
            _children = resolved.Children ?? new List<IEntity>();
            _layerDepth = resolved.LayerDepth ?? 0.001f;
            _isHoverable = resolved.IsHoverable ?? false;
            _isInteractable = resolved.IsInteractable ?? false;
            _enteringTransition = resolved.EnteringTransition;
            _exitingTransition = resolved.ExitingTransition;
            _row = resolved.IsRow ?? false;
            _centerContent = resolved.CenterContent ?? false;
            _center = resolved.Center ?? false;
            _scroll = resolved.ContentOffset ?? Vector2.Zero;
            _fixed = resolved.FixedPosition ?? false;
            _gap = resolved.Gap ?? 0f;
            _height = resolved.Height ?? -1f;
            _marginBottom = resolved.MarginBottom ?? resolved.Margin ?? 0f;
            _marginLeft = resolved.MarginLeft ?? resolved.Margin ?? 0f;
            _marginRight = resolved.MarginRight ?? resolved.Margin ?? 0f;
            _marginTop = resolved.MarginTop ?? resolved.Margin ?? 0f;
            _maxHeight = resolved.MaxHeight ?? -1f;
            _maxWidth = resolved.MaxWidth ?? -1f;
            _minHeight = resolved.MinHeight ?? -1f;
            _minWidth = resolved.MinWidth ?? -1f;
            _overflow = resolved.Overflow ?? false;
            _paddingBottom = resolved.PaddingBottom ?? resolved.Padding ?? 0f;
            _paddingLeft = resolved.PaddingLeft ?? resolved.Padding ?? 0f;
            _paddingRight = resolved.PaddingRight ?? resolved.Padding ?? 0f;
            _paddingTop = resolved.PaddingTop ?? resolved.Padding ?? 0f;
            _width = resolved.Width ?? -1f;

            InitializeFilters();
            InitializeTransitionState();
        }

        /// <inheritdoc cref="IEntity.AddOnClickHandler"/>
        public virtual void AddOnClickHandler(EventHandler<string> handler)
        {
            OnClick += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnClickHeldHandler"/>
        public virtual void AddOnClickHeldHandler(EventHandler<string> handler)
        {
            OnClickHeld += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnClickReleasedHandler"/>
        public virtual void AddOnClickReleasedHandler(EventHandler<string> handler)
        {
            OnClickReleased += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnHoverHandler"/>
        public virtual void AddOnHoverHandler(EventHandler<string> handler)
        {
            OnHover += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnKeyPressHandler"/>
        public virtual void AddOnKeyPressHandler(EventHandler<string> handler)
        {
            OnKeyPress += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnKeyReleaseHandler"/>
        public virtual void AddOnKeyReleaseHandler(EventHandler<string> handler)
        {
            OnKeyRelease += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnRightClickHandler"/>
        public virtual void AddOnRightClickHandler(EventHandler<string> handler)
        {
            OnRightClick += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnRightClickHeldHandler"/>
        public virtual void AddOnRightClickHeldHandler(EventHandler<string> handler)
        {
            OnRightClickHeld += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnRightClickReleasedHandler"/>
        public virtual void AddOnRightClickReleasedHandler(EventHandler<string> handler)
        {
            OnRightClickReleased += handler;
        }

        /// <inheritdoc cref="IEntity.AddOnUnhoverHandler"/>
        public virtual void AddOnUnhoverHandler(EventHandler<string> handler)
        {
            OnUnhover += handler;
        }

        /// <inheritdoc cref="IEntity.Clear"/>
        public virtual void Clear() {
            _children.Clear();

            HandleChildUpdate();
        }

        /// <inheritdoc cref="IEntity.Draw"/>
        public virtual Vector2 Draw(
            SpriteBatch batch,
            Vector2? offset = null,
            Color? color = null,
            float? rotation = null,
            Vector2? origin = null,
            float? scale = 1f,
            SpriteEffects? effects = null,
            float? layerDepth = null
        )
        {
            // Entities in the flow are placed by their parent. Absolute ones keep their own anchor and
            // treat the offset as a translation, so a parent's slide still carries them along.
            Vector2 translation = Vector2.Zero;

            if (offset != null)
            {
                if (GetPosition() == Position.Absolute)
                {
                    translation = (Vector2)offset;
                }
                else if ((Vector2)offset != _anchor)
                {
                    SetAnchor((Vector2)offset);
                }
            }

            if (!ShouldDraw())
            {
                return Vector2.Zero;
            }

            Vector2 contentOffset = GetContentOffset() + translation;
            Vector2 filteredContentOffset = FilterDestination(contentOffset);
            Color resolvedColor = FilterColor(color ?? Color.White);
            float resolvedRotation = FilterRotation(rotation ?? 0f);
            Vector2 resolvedOrigin = FilterOrigin(origin ?? Vector2.Zero);
            float resolvedScale = FilterScale(scale ?? 1f);
            SpriteEffects resolvedEffects = FilterEffects(effects ?? SpriteEffects.None);
            float resolvedLayerDepth = layerDepth ?? _layerDepth;

            if (ShouldDrawChildren())
            {
                Vector2 childrenOrigin = GetChildrenOffset(contentOffset);
                Vector2 cursor = childrenOrigin;
                Vector2 childTranslation = translation + (filteredContentOffset - contentOffset);

                // Children receive values already run through this entity's filters, then apply their own,
                // so a parent's transition carries its children along.
                foreach (IEntity entity in GetChildren())
                {
                    bool inFlow = !entity.IsFixed() && entity.GetPosition() == Position.Relative;

                    Vector2 displacement = entity.Draw(
                        batch,
                        entity.GetPosition() == Position.Absolute
                            ? childTranslation
                            : FilterDestination(inFlow ? cursor : childrenOrigin),
                        resolvedColor,
                        resolvedRotation,
                        resolvedOrigin,
                        resolvedScale,
                        resolvedEffects,
                        FilterLayerDepth(resolvedLayerDepth + 0.002f)
                    );

                    if (inFlow)
                    {
                        if (IsRow())
                        {
                            cursor.X += displacement.X + _gap;
                        }
                        else
                        {
                            cursor.Y += displacement.Y + _gap;
                        }
                    }
                }
            }

            if (ShouldDrawSelf())
            {
                DrawSelf(
                    batch,
                    RenderHelpers.ConvertAdjustedScreenToRaw(filteredContentOffset),
                    FilterSource(GetSource()),
                    MultiplyColors(resolvedColor, GetRawColor()),
                    resolvedRotation,
                    resolvedOrigin,
                    resolvedScale * (_scale > 0f ? _scale : 1f) * RenderHelpers.TileScale(),
                    resolvedEffects,
                    FilterLayerDepth(resolvedLayerDepth + 0.001f)
                );
            }

            if (DevConstants.DebugVisuals)
            {
                DrawDebug(batch);
            }

            return new Vector2(
                GetWidth() + _marginLeft + _marginRight,
                GetHeight() + _marginTop + _marginBottom
            );
        }

        /// <inheritdoc cref="IEntity.Equals"/>
        public override bool Equals(object? obj)
        {
            return obj is Entity other
                && (ReferenceEquals(this, other)
                || (other.GetType() == GetType() && _key == other._key));
        }

        /// <inheritdoc cref="IEntity.GetAnchor"/>
        public virtual Vector2 GetAnchor()
        {
            return _anchor;
        }

        /// <inheritdoc cref="IEntity.GetBoundary"/>
        public virtual IRange GetBoundary()
        {
            _boundary.SetAnchor(GetAnchor());
            _boundary.SetWidth(GetWidth());
            _boundary.SetHeight(GetHeight());

            return _boundary;
        }

        /// <inheritdoc cref="IEntity.GetCenter"/>
        public virtual Vector2 GetCenter()
        {
            return new Vector2(
                GetAnchor().X + GetWidth() / 2,
                GetAnchor().Y + GetHeight() / 2
            );
        }

        /// <inheritdoc cref="IEntity.GetChildren"/>
        public virtual IList<IEntity> GetChildren()
        {
            return _children;
        }

        /// <inheritdoc cref="IEntity.GetEnteringTransition"/>
        public virtual ITransition? GetEnteringTransition()
        {
            return _enteringTransition;
        }

        /// <inheritdoc cref="IEntity.GetExitingTransition"/>
        public virtual ITransition? GetExitingTransition()
        {
            return _exitingTransition;
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public virtual float GetHeight()
        {
            if (_height >= 0f)
            {
                return _height;
            }

            return ClampSize(
                MeasureChildren().Y + _paddingTop + _paddingBottom,
                _minHeight,
                _maxHeight
            );
        }
        
        /// <inheritdoc cref="IEntity.GetHashCode"/>
        public override int GetHashCode()
        {
            return _key.GetHashCode();
        }

        /// <inheritdoc cref="IEntity.GetKey"/>
        public virtual string GetKey()
        {
            return _key;
        }

        /// <inheritdoc cref="IEntity.GetLayerDepth"/>
        public virtual float GetLayerDepth()
        {
            return _layerDepth;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public abstract string GetName();

        /// <inheritdoc cref="IEntity.GetName"/>
        public virtual float GetMarginBottom()
        {
            return _marginBottom;
        }

        /// <inheritdoc cref="IEntity.GetMarginLeft"/>
        public virtual float GetMarginLeft()
        {
            return _marginLeft;
        }

        /// <inheritdoc cref="IEntity.GetMarginRight"/>
        public virtual float GetMarginRight()
        {
            return _marginRight;
        }

        /// <inheritdoc cref="IEntity.GetMarginTop"/>
        public virtual float GetMarginTop()
        {
            return _marginTop;
        }

        /// <inheritdoc cref="IEntity.GetMaxHeight"/>
        public virtual float GetMaxHeight()
        {
            return _maxHeight;
        }

        /// <inheritdoc cref="IEntity.GetMaxWidth"/>
        public virtual float GetMaxWidth()
        {
            return _maxWidth;
        }

        /// <inheritdoc cref="IEntity.GetMinHeight"/>
        public virtual float GetMinHeight()
        {
            return _minHeight;
        }

        /// <inheritdoc cref="IEntity.GetMinWidth"/>
        public virtual float GetMinWidth()
        {
            return _minWidth;
        }

        /// <inheritdoc cref="IEntity.GetPaddingBottom"/>
        public virtual float GetPaddingBottom()
        {
            return _paddingBottom;
        }

        /// <inheritdoc cref="IEntity.GetPaddingLeft"/>
        public virtual float GetPaddingLeft()
        {
            return _paddingLeft;
        }

        /// <inheritdoc cref="IEntity.GetPaddingRight"/>
        public virtual float GetPaddingRight()
        {
            return _paddingRight;
        }

        /// <inheritdoc cref="IEntity.GetPaddingTop"/>
        public virtual float GetPaddingTop()
        {
            return _paddingTop;
        }

        /// <inheritdoc cref="IEntity.GetPosition"/>
        public virtual Position GetPosition()
        {
            return _position ?? Position.Relative;
        }

        /// <inheritdoc cref="IEntity.GetScroll"/>
        public virtual Vector2 GetScroll()
        {
            return _scroll;
        }

        /// <inheritdoc cref="IEntity.GetTransitionState"/>
        public virtual TransitionState GetTransitionState()
        {
            return _transitionState;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public virtual float GetWidth()
        {
            if (_width >= 0f)
            {
                return _width;
            }

            return ClampSize(
                MeasureChildren().X + _paddingLeft + _paddingRight,
                _minWidth,
                _maxWidth
            );
        }

        /// <inheritdoc cref="IEntity.Insert"/>
        public virtual void Insert(
            IEntity entity,
            int? index = -1
        )
        {
            if (index != null && index >= 0)
            {
                _children.Insert(
                    (int)index,
                    entity
                );
            }
            else
            {
                _children.Add(entity);
            }

            HandleChildUpdate();
        }

        /// <inheritdoc cref="IEntity.HandleChildUpdate"/>
        public virtual void HandleChildUpdate()
        {
        }

        /// <inheritdoc cref="IEntity.HandleClick"/>
        public virtual void HandleClick()
        {
            OnClick?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleClickHeld"/>
        public virtual void HandleClickHeld()
        {
            OnClickHeld?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleClickReleased"/>
        public virtual void HandleClickReleased()
        {
            OnClickReleased?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public virtual void HandleHover()
        {
            OnHover?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleKeyPress"/>
        public virtual void HandleKeyPress()
        {
            OnKeyPress?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleKeyRelease"/>
        public virtual void HandleKeyRelease()
        {
            OnKeyRelease?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleRightClick"/>
        public virtual void HandleRightClick()
        {
            OnRightClick?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleRightClickHeld"/>
        public virtual void HandleRightClickHeld()
        {
            OnRightClickHeld?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleRightClickReleased"/>
        public virtual void HandleRightClickReleased()
        {
            OnRightClickReleased?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.HandleUnhover"/>
        public virtual void HandleUnhover()
        {
            _isHovered = false;

            OnUnhover?.Invoke(
                this,
                GetKey()
            );
        }

        /// <inheritdoc cref="IEntity.IsCentered"/>
        public virtual bool IsCentered()
        {
            return _center;
        }

        /// <inheritdoc cref="IEntity.IsContentCentered"/>
        public virtual bool IsContentCentered()
        {
            return _centerContent;
        }

        /// <inheritdoc cref="IEntity.IsFixed"/>
        public virtual bool IsFixed()
        {
            return _fixed || GetPosition() == Position.Fixed;
        }

        /// <inheritdoc cref="IEntity.IsHoverable"/>
        public virtual bool IsHoverable()
        {
            return _isHoverable;
        }

        /// <inheritdoc cref="IEntity.IsHovered"/>
        public virtual bool IsHovered()
        {
            return _isHovered;
        }

        /// <inheritdoc cref="IEntity.IsInteractable"/>
        public virtual bool IsInteractable()
        {
            return _isInteractable;
        }

        /// <inheritdoc cref="IEntity.IsSelected"/>
        public virtual bool IsSelected()
        {
            return _isSelected;
        }

        /// <inheritdoc cref="IEntity.IsRow"/>
        public virtual bool IsRow()
        {
            return _row;
        }

        /// <inheritdoc cref="IEntity.Remove(string)"/>
        public virtual void Remove(string key)
        {
            IEntity? entity = _children.FirstOrDefault(e => e.GetKey() == key);

            if (entity != null) {
                _children.Remove(entity);
            }
        }

        /// <inheritdoc cref="IEntity.Remove(IEntity)"/>
        public virtual void Remove(IEntity entity)
        {
            _children.Remove(entity);
        }

        /// <inheritdoc cref="IEntity.SetAnchor"/>
        public virtual void SetAnchor(Vector2 anchor)
        {
            _anchor = anchor;
        }

        /// <inheritdoc cref="IEntity.SetChildren"/>
        public virtual void SetChildren(IList<IEntity> children)
        {
            _children = children;

            HandleChildUpdate();
        }

        /// <inheritdoc cref="IEntity.GetTransitionState"/>
        public virtual void SetTransitionState(
            TransitionState state,
            bool start = false
        ) {
            _transitionState = state;

            if (_transitionState == TransitionState.Entering
                && _enteringTransition != null
                && start)
            {
                _enteringTransition.ResetTransition();
                _enteringTransition.SetKey(_key);
                _enteringTransition.Start();
            }

            if (_transitionState == TransitionState.Exiting
                && _exitingTransition != null
                && start)
            {
                _exitingTransition.ResetTransition();
                _exitingTransition.SetKey(_key);
                _exitingTransition.Start();
            }
        }

        /// <inheritdoc cref="IEntity.ShouldDraw"/>
        public virtual bool ShouldDraw()
        {
            return GetTransitionState() != TransitionState.Dead;
        }

        /// <inheritdoc cref="IEntity.ShouldDrawChildren"/>
        public virtual bool ShouldDrawChildren()
        {
            return false;
        }

        /// <inheritdoc cref="IEntity.ShouldDrawSelf"/>
        public virtual bool ShouldDrawSelf()
        {
            return true;
        }

        /// <inheritdoc cref="IEntity.ShouldOverflow"/>
        public virtual bool ShouldOverflow()
        {
            return _overflow;
        }

        /// <summary>
        /// Override for ToString().
        /// </summary>
        public override string ToString()
        {
            return GetName();
        }

        /// <inheritdoc cref="IEntity.Update"/>
        public virtual void Update(GameTime time)
        {
            UpdateTransitionState();
            
            if (IsHoverable())
            {
                UpdateHover();
            }

            foreach (IEntity entity in GetChildren())
            {
                if (entity != null)
                {
                    entity.Update(time);
                }
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateClick()
        {
            if (IsInteractable() && _isHovered)
            {
                _isSelected = true;

                HandleClick();
            }

            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateClick();
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateClickHeld()
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateClickHeld();
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateClickReleased()
        {
            if (IsInteractable() && _isSelected)
            {
                _isSelected = false;
            }

            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateClickReleased();
            }
        }

        /// <summary>
        /// Updates <see cref="Entity">Entity's</see> <see cref="_isHovered"/> based on <see cref="Input"/> position.
        /// </summary>
        public void UpdateHover()
        {
            if (_isHovered && (!GetBoundary().Contains(Input.Position) || _transitionState != TransitionState.Present))
            {
                _isHovered = false;
                HandleUnhover();
            }
            else if (!_isHovered && _transitionState == TransitionState.Present && GetBoundary().Contains(Input.Position))
            {
                _isHovered = true;
                HandleHover();
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateKeyPress(Keys key)
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateKeyPress(key);
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateKeyReleased(Keys key)
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateKeyReleased(key);
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateRightClick()
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateRightClick();
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateRightClickHeld()
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateRightClickHeld();
            }
        }

        /// <summary>
        /// Updates based on an event.
        /// </summary>
        public virtual void UpdateRightClickReleased()
        {
            foreach (IEntity entity in GetChildren())
            {
                entity.UpdateRightClickReleased();
            }
        }

        /// <summary>
        /// Draws debug visuals if turned on.
        /// </summary>
        protected virtual void DrawDebug(SpriteBatch batch) { }

        /// <summary>
        /// Draws this entity. The draw function contains a lot of logic about drawing children, so this just separates out that logic.
        /// </summary>
        protected virtual void DrawSelf(
            SpriteBatch batch,
            Vector2 destination,
            Microsoft.Xna.Framework.Rectangle source,
            Color color,
            float rotation,
            Vector2 origin,
            float scale,
            SpriteEffects effects,
            float layerDepth
        )
        {
            Texture2D? tileset = GetTileset();

            if (tileset == null)
            {
                return;
            }

            batch.Draw(
                tileset,
                destination,
                source,
                color,
                rotation,
                origin,
                scale,
                effects,
                layerDepth
            );
        }

        /// <summary>
        /// Applies filters to a color.
        /// </summary>
        /// <param name="color">Desired color.</param>
        /// <returns>Filtered color.</returns>
        protected virtual Color FilterColor(Color color)
        {
            Color filtered = new Color(
                color.R,
                color.G,
                color.B,
                color.A
            );

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetColor(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to a destination vector.
        /// </summary>
        /// <param name="destination">Desired destination.</param>
        /// <returns>Filtered destination.</returns>
        protected virtual Vector2 FilterDestination(Vector2 destination)
        {
            Vector2 filtered = new Vector2(
                destination.X,
                destination.Y
            );

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetDestination(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to sprite effects.
        /// </summary>
        /// <param name="effects">Desired effects.</param>
        /// <returns>Filtered effects.</returns>
        protected virtual SpriteEffects FilterEffects(SpriteEffects scale)
        {
            SpriteEffects filtered = scale;

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetEffects(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to layer depth.
        /// </summary>
        /// <param name="layerDepth">Desired layer depth.</param>
        /// <returns>Filtered layer depth.</returns>
        protected virtual float FilterLayerDepth(float layerDepth)
        {
            float filtered = layerDepth;

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetLayerDepth(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to a origin vector.
        /// </summary>
        /// <param name="origin">Desired origin.</param>
        /// <returns>Filtered origin.</returns>
        protected virtual Vector2 FilterOrigin(Vector2 origin)
        {
            Vector2 filtered = new Vector2(
                origin.X,
                origin.Y
            );

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetOrigin(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to a rotation.
        /// </summary>
        /// <param name="rotation">Desired rotation.</param>
        /// <returns>Filtered rotation.</returns>
        protected virtual float FilterRotation(float rotation)
        {
            float filtered = rotation;

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetRotation(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to a scale.
        /// </summary>
        /// <param name="scale">Desired scale.</param>
        /// <returns>Filtered scale.</returns>
        protected virtual float FilterScale(float scale)
        {
            float filtered = scale;

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetScale(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Applies filters to a source bound.
        /// </summary>
        /// <param name="source">Desired source.</param>
        /// <returns>Filtered source.</returns>
        protected virtual Microsoft.Xna.Framework.Rectangle FilterSource(Microsoft.Xna.Framework.Rectangle source)
        {
            Microsoft.Xna.Framework.Rectangle filtered = new Microsoft.Xna.Framework.Rectangle(
                source.X,
                source.Y,
                source.Width,
                source.Height
            );

            foreach (IFilter filter in GetFilters())
            {
                filtered = filter.GetSource(filtered);
            }

            return filtered;
        }

        /// <summary>
        /// Combines a filtered tint with the entity's own color.
        /// </summary>
        protected static Color MultiplyColors(
            Color tint,
            Color raw
        )
        {
            return new Color(tint.ToVector4() * raw.ToVector4());
        }

        /// <summary>
        /// Clamps a measured size to optional minimum and maximum bounds.
        /// </summary>
        protected static float ClampSize(
            float size,
            float minimum,
            float maximum
        )
        {
            float clamped = minimum > 0f ? Math.Max(size, minimum) : size;

            return maximum > 0f ? Math.Min(clamped, maximum) : clamped;
        }

        /// <summary>
        /// Retrieves where we should begin drawing children.
        /// </summary>
        /// <param name="contentOffset">Where this entity's content begins.</param>
        protected virtual Vector2 GetChildrenOffset(Vector2 contentOffset)
        {
            return new Vector2(
                contentOffset.X + _paddingLeft,
                contentOffset.Y + _paddingTop
            );
        }

        /// <summary>
        /// Retrieves where we should begin drawing self, the anchor plus margins.
        /// </summary>
        protected virtual Vector2 GetContentOffset()
        {
            return new Vector2(
                _anchor.X + _marginLeft,
                _anchor.Y + _marginTop
            );
        }

        /// <summary>
        /// Color of the entity before filters.
        /// </summary>
        protected virtual Color GetRawColor()
        {
            return Color.White;
        }

        /// <summary>
        /// Measures the space taken by children in the flow.
        /// </summary>
        protected Vector2 MeasureChildren()
        {
            float primary = 0f;
            float secondary = 0f;
            int count = 0;

            foreach (IEntity entity in GetChildren())
            {
                if (entity.IsFixed() || entity.GetPosition() != Position.Relative)
                {
                    continue;
                }

                float width = entity.GetWidth() + entity.GetMarginLeft() + entity.GetMarginRight();
                float height = entity.GetHeight() + entity.GetMarginTop() + entity.GetMarginBottom();

                primary += IsRow() ? width : height;
                secondary = Math.Max(secondary, IsRow() ? height : width);
                count += 1;
            }

            if (count > 1)
            {
                primary += _gap * (count - 1);
            }

            return IsRow() ? new Vector2(primary, secondary) : new Vector2(secondary, primary);
        }

        /// <inheritdoc cref="IEntity.GetFilters"/>
        protected virtual IList<IFilter> GetFilters()
        {
            List<IFilter> filters = _activeFilters;
            filters.Clear();

            if (GetTransitionState() == TransitionState.Exiting && _exitingTransition != null)
            {
                filters.Add(_exitingTransition);
            }

            if (GetTransitionState() == TransitionState.Entering && _enteringTransition != null)
            {
                filters.Add(_enteringTransition);
            }

            if (_filters != null)
            {
                foreach (IFilter filter in _filters)
                {
                    filters.Add(filter);
                }
            }

            return filters;
        }

        /// <summary>
        /// Retrieves source after filters for drawing.
        /// </summary>
        /// <param name="overrideSource">Custom override for source.</param>
        protected virtual Microsoft.Xna.Framework.Rectangle GetSource(Microsoft.Xna.Framework.Rectangle? overrideSource = null)
        {
            return Game1.staminaRect.Bounds;
        }

        /// <summary>
        /// Retrieves the tileset for the sprite.
        /// </summary>
        protected virtual Texture2D? GetTileset()
        {
            return null;
        }

        /// <summary>
        /// Initializes <see cref="_filters"/> as an empty list of <see cref="IFilter">IFilters</see>.
        /// </summary>
        private void InitializeFilters()
        {
            _filters = new List<IFilter>();
        }

        /// <summary>
        /// Initializes <see cref="_transitionState"/> based on presence of <see cref="_enteringTransition"/>.
        /// </summary>
        private void InitializeTransitionState()
        {
            if (_enteringTransition != null)
            {
                _transitionState = TransitionState.Entering;
                _enteringTransition.SetKey(_key);
                _enteringTransition.Start();
            }
            else
            {
                _transitionState = TransitionState.Present;
            }
        }

        /// <summary>
        /// Updates <see cref="Entity">Entity's</see> <see cref="_transitionState"/> based on current <see cref="Transition"/>.
        /// </summary>
        protected void UpdateTransitionState()
        {
            if (_transitionState == TransitionState.Present || _transitionState == TransitionState.Dead) return;

            if (_transitionState == TransitionState.Entering
                && (_enteringTransition == null || _enteringTransition.IsFinished()))
                _transitionState = TransitionState.Present;
            else if (_transitionState == TransitionState.Exiting
                && (_exitingTransition != null && _exitingTransition.IsFinished()
                    || _exitingTransition == null))
                _transitionState = TransitionState.Dead;
        }
    }
}
