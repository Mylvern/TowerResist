using AStarNavigator.Providers;
using System.Collections.Generic;
using AStarNavigator;
namespace TowerResist.Classes.Game.Pathfinding
{
	/// <summary>
	/// File name: StraightNeghborProvider.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Description: <br/><br/>
	/// Implements INeighborProvider. <br/>
	/// This class is an alternative to the default class (DiagonalNeighborProvider) in the library. <br/>
	/// Instead of diagonal movement, this class orders for the pathfinding algorithm to use only straight lines.
	/// </summary>
	/// 
	public class StraightNeighborProvider : INeighborProvider
	{
		private static readonly int[,] neighbors = new int[4, 2]
		{
				{ 0, -1 },
				{ 1, 0 },
				{ 0, 1 },
				{ -1, 0 }
		};

		public IEnumerable<Tile> GetNeighbors(Tile tile)
		{
			HashSet<Tile> hashSet = new HashSet<Tile>();
			for (int i = 0; i < neighbors.GetLongLength(0); i++)
			{
				hashSet.Add(new Tile(tile.X + neighbors[i, 0], tile.Y + neighbors[i, 1]));
			}

			return hashSet;
		}
	}
}
