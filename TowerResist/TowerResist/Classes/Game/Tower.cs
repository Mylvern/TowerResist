using Microsoft.Xna.Framework;
using TowerResist.Classes.Game.Map;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: Tower.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class is an abstract class for other towers to inherit
	/// </summary>
	public abstract class Tower : Sprite
	{
		protected int _range;
		protected float _firerate;
		protected Tile _tile;

		public void SetPosition(Vector2 position)
		{
			Point tilePosition = (position / Globals.TILE_SIZE).ToPoint();
			_tile = Globals.Map.Tiles[tilePosition.X, tilePosition.Y];
			Position = tilePosition.ToVector2() * Globals.TILE_SIZE;
		}

		public void Draw()
		{
			Globals.SpriteBatch.Draw(_texture, Position, Color.White);
		}
	}
}
