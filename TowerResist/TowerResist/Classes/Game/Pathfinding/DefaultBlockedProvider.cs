using AStarNavigator.Providers;
using System.Collections.Generic;
using AStarNavigator;

namespace TowerResist.Classes.Game.Pathfinding
{
	/// <summary>
	/// File name: DefaultBlockedProvider.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Description: <br/><br/>
	/// Implements IBlockedProvider. <br/>
	/// This class is an alternative to the default class in the library. <br/>
	/// It tracks which cases are blocked for the pathfinding algorithm.
	/// </summary>
	/// 
	public class DefaultBlockedProvider : IBlockedProvider
	{
		/// <summary>
		/// Contains the tile as key, and a bool value to see if they are blocked
		/// </summary>
		private Dictionary<Tile, bool> _tiles;
		public DefaultBlockedProvider(short[,] tiles)
		{
			int sizeX = tiles.GetLength(1);
			int sizeY = tiles.GetLength(0);
			_tiles = new Dictionary<Tile, bool>();

			for (int i = 0; i < sizeX; i++)
			{
				for (int j = 0; j < sizeY; j++)
				{
					// if tile is 1, tile is usable
					_tiles.Add(new Tile(i, j), tiles[j, i] == 0);
				}
			}
		}

		public bool IsBlocked(Tile tile)
		{
			if (!_tiles.ContainsKey(tile))
				return true;

			return _tiles[tile];
		}
	}
}
