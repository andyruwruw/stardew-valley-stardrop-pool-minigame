using Microsoft.Xna.Framework;
using MinigameFramework.Entities;
using MinigameFramework.Constants;
using MinigameFramework.Enums;
using MinigameFramework.Render;
using MinigameFramework.Render.Filters;

namespace MinigameFramework.Entities.UI.Text
{
    /// <summary>
    /// Displays text as an entity.
    /// </summary>
    class Text : Entity
    {
        /// <summary>
        /// Whether to center the text.
        /// </summary>
        protected bool _isCentered;

        /// <summary>
        /// The height resulting from the width and text displayed.
        /// </summary>
        protected float _resultingHeight;

        /// <summary>
        /// Text to display.
        /// </summary>
        protected string _text;

        /// <summary>
        /// Instantiates a new text item.
        /// </summary>
        /// <param name="text">The text to be displayed.</param>
        /// <param name="scale">Scale multiplier for sizing.</param>
        /// <param name="isCentered">Whether to center the content.</param>
        public Text(
            string text,
            EntityOptions? options = null,
            float scale = 1f,
            bool isCentered = false
        ) : base(
            options
        ) {
            _text = text;
            _scale = scale;
            _isCentered = isCentered;
            _resultingHeight = 0;

            InitializeCharacters();
        }

        /// <inheritdoc cref="IEntity.GetHeight"/>
        public override float GetHeight()
        {
            if (_height != -1)
            {
                return _height;
            }

            return _resultingHeight;
        }

        /// <inheritdoc cref="IEntity.GetName"/>
        public override string GetName()
        {
            return $"text-{_text}-{_key}";
        }

        /// <summary>
        /// Retrieves the text displayed.
        /// </summary>
        public string GetText()
        {
            return _text;
        }

        /// <inheritdoc cref="IEntity.GetWidth"/>
        public override float GetWidth()
        {
            if (_width != -1)
            {
                return _width;
            }

            float minimum = float.MaxValue;
            float maximum = float.MinValue;

            foreach (Character entity in GetChildren())
            {
                if (entity.GetAnchor().X < minimum)
                {
                    minimum = entity.GetAnchor().X;
                }
                if (entity.GetAnchor().X + entity.GetWidth() > maximum)
                {
                    maximum = entity.GetAnchor().X + entity.GetWidth();
                }
            }

            _width = maximum - minimum;

            return maximum - minimum;
        }

        /// <inheritdoc cref="IEntity.HandleHover"/>
        public override void HandleHover()
        {
            base.HandleHover();

            foreach (Character entity in GetChildren())
            {
                entity.HandleHover();
            }
        }

        /// <inheritdoc cref="IEntity.HandleUnhover"/>
        public override void HandleUnhover()
        {
            base.HandleUnhover();
            
            foreach (Character entity in GetChildren())
            {
                entity.HandleUnhover();
            }
        }

        /// <inheritdoc cref="IEntity.SetAnchor"/>
        public override void SetAnchor(Vector2 anchor)
        {
            Vector2 delta = anchor - _anchor;

            base.SetAnchor(anchor);

            foreach (IEntity character in _children)
            {
                character.SetAnchor(character.GetAnchor() + delta);
            }
        }

        /// <summary>
        /// Sets a new max width.
        /// </summary>
        public void SetMaxWidth(float maxWidth)
        {
            if (maxWidth <= 0 || maxWidth == _maxWidth)
            {
                return;
            }

            _maxWidth = maxWidth;

            _children = new List<IEntity>();
            _resultingHeight = 0;

            InitializeCharacters();
        }

        /// <summary>
        /// Set the displayed text to something else.
        /// </summary>
        /// <param name="text">New text to display.</param>
        public void SetText(string text)
        {
            _text = text;

            _children.Clear();
            _resultingHeight = 0;

            InitializeCharacters();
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
        /// Initializes the character entities from the text.
        /// </summary>
        protected void InitializeCharacters()
        {
            _children.Clear();

            float top = float.MaxValue;
            float bottom = float.MinValue;
            float left = float.MaxValue;
            float right = float.MinValue;

            string word = "";
            float wordLength = 0;

            string line = "";
            float lineLength = 0;

            int lineIndex = 0;
            _resultingHeight = 0;

            int characterIndex = 0;

            foreach (char character in _text)
            {
                IList<string> finishedLines = new List<string>();
                IList<float> finishedLineLengths = new List<float>();

                if (character == ' ' || character == '\n' || characterIndex == _text.Length - 1)
                {
                    if (characterIndex == _text.Length - 1)
                    {
                        Rectangle characterBounds = GenericTextures.GetCharacterBoundsFromChar(character);

                        word = $"{word}{character}";
                        wordLength += GenericRenderConstants.Font.SpaceBetweenCharacters * _scale + characterBounds.Width * _scale;
                    }

                    if (_maxWidth > 0 && lineLength + GenericRenderConstants.Font.SpaceWidth * _scale + wordLength > _maxWidth)
                    {
                        finishedLines.Add(line);
                        finishedLineLengths.Add(lineLength);

                        if (characterIndex == _text.Length - 1)
                        {
                            finishedLines.Add(word);
                            finishedLineLengths.Add(wordLength);
                        }
                        else
                        {
                            line = word;
                            lineLength = wordLength;
                        }
                    }
                    else if (character == '\n' || characterIndex == _text.Length - 1)
                    {
                        if (line != "")
                        {
                            finishedLines.Add($"{line} {word}");
                            finishedLineLengths.Add(lineLength + GenericRenderConstants.Font.SpaceWidth * _scale + wordLength);
                        }
                        else
                        {
                            finishedLines.Add(word);
                            finishedLineLengths.Add(wordLength);
                        }

                        if (character == '\n')
                        {
                            finishedLines.Add(" ");
                            finishedLineLengths.Add(0);
                        }

                        line = "";
                        lineLength = 0;
                    }
                    else
                    {
                        line = $"{line} {word}";
                        lineLength += GenericRenderConstants.Font.SpaceWidth * _scale + wordLength;
                    }

                    word = "";
                    wordLength = 0;
                }
                else
                {
                    Rectangle characterBounds = GenericTextures.GetCharacterBoundsFromChar(character);

                    word = $"{word}{character}";
                    wordLength += characterBounds.Width * _scale;

                    if (word != "")
                    {
                        wordLength += GenericRenderConstants.Font.SpaceBetweenCharacters * _scale;
                    }
                }

                if (finishedLines.Count > 0)
                {
                    for (int i = 0; i < finishedLines.Count; i++)
                    {
                        float cursor = 0;
                        float leftMargin = _isCentered && _maxWidth > 0 && _maxWidth < float.MaxValue ? (_maxWidth - finishedLineLengths[i]) / 2 : 0;

                        foreach (char lineCharacter in finishedLines[i])
                            if (lineCharacter == ' ')
                            {
                                cursor += GenericRenderConstants.Font.SpaceWidth * _scale;
                            }
                            else
                            {
                                Rectangle characterBounds = GenericTextures.GetCharacterBoundsFromChar(lineCharacter);

                                float x = GetAnchor().X + cursor + GenericRenderConstants.Font.SpaceBetweenCharacters * _scale + leftMargin;
                                float y = GetAnchor().Y + lineIndex * (GenericRenderConstants.Font.CharacterHeight * _scale + GenericRenderConstants.Font.LineSpacing * _scale);

                                _children.Add(new Character(
                                    lineCharacter,
                                    scale: _scale,
                                    options: new EntityOptions
                                    {
                                        Anchor = new Vector2(
                                            x,
                                            y
                                        ),
                                        Position = Position.Absolute,
                                        LayerDepth = _layerDepth,
                                    }
                                ));

                                if (x < left)
                                {
                                    left = x;
                                }
                                if (x + characterBounds.Width > right)
                                {
                                    right = x + characterBounds.Width;
                                }
                                if (y < top)
                                {
                                    top = y;
                                }
                                if (y + characterBounds.Height > bottom)
                                {
                                    bottom = y + characterBounds.Height;
                                }

                                cursor += GenericRenderConstants.Font.SpaceBetweenCharacters * _scale + characterBounds.Width * _scale;
                            }

                        lineIndex += 1;
                        _resultingHeight += GenericRenderConstants.Font.CharacterHeight * _scale + GenericRenderConstants.Font.LineSpacing * _scale;
                    }

                    finishedLines.Clear();
                    finishedLineLengths.Clear();
                }

                characterIndex += 1;
            }

            _height = _children.Count > 0 ? bottom - top : 0f;
            _width = _children.Count > 0 ? right - left : 0f;
        }
    }
}
