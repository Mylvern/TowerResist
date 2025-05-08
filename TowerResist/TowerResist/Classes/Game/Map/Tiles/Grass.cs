using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Classes.Game.Map.Tiles
{
	/// <summary>
	/// File name: Grass.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Version: 1
	/// Description: <br/><br/>
	/// A grass tile to represent the outside of the map, where you can place towers
	/// </summary>
	public class Grass : Tile
	{
		public bool Used;
		public Grass()
		{
			_size = new(Globals.TILE_SIZE, Globals.TILE_SIZE);
			_texture = Globals.Content.Load<Texture2D>("grass_tile");
			Used = false;
		}
	}
}
