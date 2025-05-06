using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Classes.Game.Map.Tiles
{
	/// <summary>
	/// File name: Sand.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Version: 1
	/// Description: <br/><br/>
	/// A sand tile to represent the path
	/// </summary>
	public class Sand : Tile
	{
		public Sand() {
			_size = new(Globals.TILE_SIZE, Globals.TILE_SIZE);
			_texture = Globals.Content.Load<Texture2D>("sand_tile");
		}
	}
}
