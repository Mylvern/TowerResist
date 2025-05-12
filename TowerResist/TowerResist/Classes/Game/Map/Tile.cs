using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TowerResist.Classes.Game.Map
{
	/// <summary>
	/// File name: Tile.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2024-10-29 <br/>
	/// Version: 2 <br/>
	/// Description: <br/><br/>
	/// Contains the basic building blocks for diffent tiles (e.g. Sand tiles, grass tiles) <br/>
	/// </summary>
	public abstract class Tile
	{
		/// <summary>
		/// Size in pixels
		/// </summary>
		protected Point _size;
		protected Texture2D _texture;

		public Point Size { get => _size; protected set => _size = value; }
		public Texture2D Texture { get => _texture; protected set => _texture = value; }

		public void Draw(int x, int y)
		{
			Globals.SpriteBatch.Draw(_texture, new Rectangle(x, y, _texture.Width, _texture.Height), null, Color.White, 0, Size.ToVector2() / 2, SpriteEffects.None, 0);
		}
	}
}
