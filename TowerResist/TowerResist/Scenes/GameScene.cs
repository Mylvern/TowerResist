using TowerResist.Managers;
using System.Xml;
using System.IO;
using System.Diagnostics;
using AstarTile = AStarNavigator.Tile;
using AStarNavigator;
using AStarNavigator.Algorithms;
using System.Linq;
using System.Collections.Generic;
using TowerResist.Classes.Game.Pathfinding;
using TowerResist.Classes.Game.Map;
using GameTile = TowerResist.Classes.Game.Map.Tile;
using TowerResist.Classes.Game.Map.Tiles;
using TowerResist.Classes.Game;
using Microsoft.Xna.Framework;
using System;
using Microsoft.Xna.Framework.Graphics;
using TowerResist.Classes.Menu;


namespace TowerResist.Scenes
{
	/// <summary>
	/// File name: GameScene.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Description: <br/><br/>
	/// Called by SceneManager.cs <br></br>
	/// Can be opened from the Menu scene. <br/>
	/// Contains the game
	/// </summary>
	///
	public class GameScene : Scene
    {
		private Wave _currentWave;
        private TileMap _map;
        private int _mapWidth;
		private int _mapHeight;
		private bool _paused = false;
		private TowerMenu _towerMenu;
		private List<Tower> _towers;
        /// <summary>
        /// Calls the parent constructor
        /// </summary>
        /// <param name="game">Game Manager</param>
        public GameScene(GameManager game) : base(game) 
        {

        }

        protected override void LoadContent()
        {

        }
        /// <summary>
        /// Called when the scene is activated. <br/>
        /// </summary>
        public override void Activate()
        {
            // Game doesn't need to switch (just got activated)
            _switching = false;
            XmlDocument map = new XmlDocument();
            string path = Globals.GetFullPath("map.xml");
			if (path == null)
				throw new FileNotFoundException();

			map.Load(path);
			var mapsize = map.GetElementsByTagName("mapsize")[0];
			string mapWidth = mapsize.Attributes["width"].Value;
			string mapHeight = mapsize.Attributes["height"].Value;
			if (int.TryParse(mapWidth, out _))
				_mapWidth = int.Parse(mapWidth);
			if (int.TryParse(mapHeight, out _))
				_mapHeight = int.Parse(mapHeight);

			var xmlPoints = map.GetElementsByTagName("points")[0].ChildNodes;

			List<AstarTile> points = new List<AstarTile>();
			for (int i = 0; i < xmlPoints.Count; i++)
			{
				points.Add(new AstarTile(int.Parse(xmlPoints[i].Attributes["x"].Value), int.Parse(xmlPoints[i].Attributes["y"].Value)));
			}
			var tiles = new short[_mapWidth, _mapHeight];
			for (int i = 0; i < _mapWidth; i++)
			{
				for (int j = 0; j < _mapHeight; j++)
				{
					tiles[i, j] = 1;
				}
			}

			var navigator = new TileNavigator(
				new DefaultBlockedProvider(tiles),  // Instance of: IBlockedProvider
				new StraightNeighborProvider(),     // Instance of: INeighborProvider
				new PythagorasAlgorithm(),          // Instance of: IDistanceAlgorithm
				new ManhattanHeuristicAlgorithm()   // Instance of: IDistanceAlgorithm
			);

			List<AstarTile> _path = new List<AstarTile>();

			for (int i = 0; i < points.Count - 1; i++)
			{
				_path = _path.Concat(navigator.Navigate(points[i], points[i + 1])).ToList();
			}
			points.RemoveRange(1, points.Count - 1);
			_path = points.Concat(_path).ToList();
			GameTile[,] mapTiles = new GameTile[_mapWidth, _mapHeight];


			for (int i = 0; i < _mapWidth; i++)
			{
				for (int j = 0; j < _mapHeight; j++)
				{

					if (i == _path.Last().X && j == _path.Last().Y)
						mapTiles[i, j] = new Base();
					else if (_path.Any(tile => tile.X == i && tile.Y == j))
						mapTiles[i, j] = new Sand();
					else
						mapTiles[i, j] = new Grass();
				}
			}
			_map = new TileMap(new Microsoft.Xna.Framework.Point(_mapWidth, _mapHeight), mapTiles);
			Globals.Map = _map;
			Globals.EnemyPath = _path;

			_currentWave = new Wave(0, new Vector2(_path.First().X * Globals.TILE_SIZE, _path.First().Y * Globals.TILE_SIZE));

			_towerMenu = new TowerMenu();
			_towers = new List<Tower>();

			ChooseTower();
		}

		/// <summary>
		/// Calls the Update methods of ...
		/// </summary>
		public override void Update()
        {
			if (!_paused)
			{
				_currentWave.Update();
				if (!_currentWave.WaveActive)
				{
					_currentWave = new Wave(_currentWave.WaveNumber + 1, new Vector2(Globals.EnemyPath.First().X * Globals.TILE_SIZE, Globals.EnemyPath.First().Y * Globals.TILE_SIZE));
				}
			}
			if (_paused)
			{
				bool result = _towerMenu.Update(_towers);

				if (result)
				{
					_paused = false;
				}
			}
		}
		/// <summary>
		/// Calls the Draw methods of ...
		/// </summary>
		public override void Draw()
		{
			_map.Draw();
			if (!_paused)
				_currentWave.Draw();

			if (_paused)
			{
				_towerMenu.Draw();
			}

			_towers.ForEach(tower => tower.Draw());
		}

		private void ChooseTower()
		{
			_paused = true;
		}

    }
}
