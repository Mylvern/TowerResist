using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
namespace TowerResist.Classes.Menu
{
    /// <summary>
    /// File name: Button.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Used in certain scenes. <br/>
    /// Shows as a button when used, can be configured with a specific message
    /// </summary>
    public class Button
    {
        private Texture2D _texture;
        private Vector2 _position;
        private Rectangle _rectangle;
        private Color _colour;
        private MouseState _lastState;
        private string _message;
        private SpriteFont _font;

        public Texture2D Texture { get => _texture; private set => _texture = value; }
        public Vector2 Position { get => _position; set => _position = value; }
        public Rectangle Rectangle { get => _rectangle; set => _rectangle = value; }
        public Color Colour { get => _colour; set => _colour = value; }
        public string Message { get => _message; set => _message = value; }

        /// <summary>
        /// When called without a rectangle, calls another constructor with a default Rectangle
        /// </summary>
        /// <param name="texture">Button texture</param>
        /// <param name="position">Where it appears on the scene</param>
        /// <param name="message">What message to write on the button</param>
        public Button(Texture2D texture, Vector2 position, string message) : this(texture, position, new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height), message)
        {

        }

        /// <summary>
        /// Called when the button is initialized, sets the font and color as well as the parameters given
        /// </summary>
        /// <param name="texture">Button texture</param>
        /// <param name="position">Where it appears on the scene</param>
        /// <param name="rectangle">Size and position of the button</param>
        /// <param name="message">What message to write on the button</param>
        public Button(Texture2D texture, Vector2 position, Rectangle rectangle, string message)
        {
            Texture = texture;
            Position = position;
            Rectangle = rectangle;
            Colour = Color.Gray;
            _message = message;
            _font = Globals.Content.Load<SpriteFont>("buttonFont");
        }

        /// <summary>
        /// Checks if the cursor is hovering over the button. <br/>
        /// Also checks if the button is clicked.
        /// </summary>
        /// <returns>true if button was pressed, false otherwise</returns>
        public bool Update()
        {
            MouseState mouseState = Mouse.GetState();
            Rectangle cursor = new Rectangle(mouseState.Position.X, mouseState.Position.Y, 1, 1);

            if (cursor.Intersects(this.Rectangle))
            {
                Colour = Color.DarkGray;

                if (mouseState.LeftButton == ButtonState.Pressed && _lastState.LeftButton == ButtonState.Released)
                {
                    _lastState = mouseState;
                    return true;
                }
            }
            else
            {
                Colour = Color.Gray;
            }

            _lastState = mouseState;
            return false;
        }

        /// <summary>
        /// Draws the button with the message on it
        /// </summary>
        public void Draw(Color color)
        {
            Globals.SpriteBatch.Draw(this.Texture, this.Rectangle, this.Colour);
            Globals.SpriteBatch.DrawString(_font, _message, new Vector2(this.Position.X + (this.Rectangle.Width / 2 - _font.MeasureString(_message).X / 2), this.Position.Y + (this.Rectangle.Height / 2 - _font.MeasureString(_message).Y / 2)), color);
        }

    }
}
