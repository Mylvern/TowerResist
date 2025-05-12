using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Classes.Game.Map
{
	/// <summary>
	/// File name: TileMap.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2024-10-29 <br/>
	/// Version: 2 <br/>
	/// Description: <br/><br/>
	/// Puts all the tiles together and holds them in one class
	/// </summary>
	public class TileMap
	{
		/// <summary>
		/// In tiles
		/// </summary>
		private Point _size;
		private Tile[,] _tiles;


		public Point Size { get => _size; set => _size = value; }
		public Tile[,] Tiles { get => _tiles; set => _tiles = value; }

		public Vector2 Position { get; set; }


		public TileMap(Point size, Tile[,] tiles)
		{
			_size = size;
			int halfSizeX = _size.X / 2;
			int halfSizeY = _size.Y / 2;
			Tiles = tiles;
			Position = new Vector2(-halfSizeX, -halfSizeY);
		}
		public void Draw()
		{
			int xPos = 0;
			int yPos = 0;
			for (int x = 0; x < _size.X; x++)
			{
				for (int y = 0; y < _size.Y; y++)
				{
					_tiles[x, y].Draw(/*((int)Position.X * Globals.TILE_SIZE) - Globals.TILE_SIZE / 2 + */xPos + Globals.TILE_SIZE / 2, yPos + Globals.TILE_SIZE / 2);
					yPos += _tiles[x, y].Size.Y;
				}
				xPos += _tiles[x, 0].Size.X;
				yPos = 0;
			}
		}
	}
}
