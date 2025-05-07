using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TowerResist.Classes.Menu
{
    /// <summary>
    /// File name: Label.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-05-07 <br/>
    /// Version: 2 <br/>
    /// Description: <br/><br/>
    /// Used in certain scenes. <br/>
    /// Shows as a Label when used, can be configured with a specific message
    /// </summary>
    public class Label
    {
        private string _text;
        private SpriteFont _font;

        public string Text { get => _text; set => _text = value; }

        /// <summary>
        /// Initializes the label. Sets the text and the font
        /// </summary>
        /// <param name="text">Text to show on the label</param>
        public Label(string text) 
        {
            _text = text;
            _font = Globals.Content.Load<SpriteFont>("buttonFont");
        }

        /// <summary>
        /// Draws the label on the screen
        /// </summary>
        /// <param name="position">position of the thing the label precedes</param>
        public void Draw(Vector2 position, Color textColor)
        {
            position = new Vector2(position.X - _font.MeasureString(_text).X, position.Y + _font.MeasureString(_text).Y / 2);
            Globals.SpriteBatch.DrawString(_font, _text, position, textColor);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>The size of the text that will be written.</returns>
        public Vector2 MeasureString()
        {
            return _font.MeasureString(_text);
        }
    }
}
