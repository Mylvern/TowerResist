using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Classes.Game.Map.Tiles
{
	/// <summary>
	/// File name: Base.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Version: 1
	/// Description: <br/><br/>
	/// A sand tile with sea shells to represent the base, part of the path, which can also take damage.
	/// </summary>
	public class Base : Tile
	{
		public int HP;
		public int MaxHP;
		public Base()
		{
			_size = new(Globals.TILE_SIZE, Globals.TILE_SIZE);
			_texture = Globals.Content.Load<Texture2D>("base");
		}
	}
}
