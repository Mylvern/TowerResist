using TowerResist.Managers;
using System.Xml;
using System.IO;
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
using TowerResist.Classes.Menu;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using System;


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
		private List<Projectile> _projectiles;
		private int _score;
		private Base _base;

		private float _gameDuration;
		private SpriteFont _font;
		private SoundEffect _levelUpSound;
        protected override void LoadContent()
        {

        }
        /// <summary>
        /// Called when the scene is activated. <br/>
        /// </summary>
        public override void Activate()
        {
			// Game doesn't need to switch (just got activated)
			Switching = false;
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
					{
						_base = new Base();
						mapTiles[i, j] = _base;

					}
					else if (_path.Any(tile => tile.X == i && tile.Y == j))
						mapTiles[i, j] = new Sand();
					else
						mapTiles[i, j] = new Grass();
				}
			}

			var xmlBase = map.GetElementsByTagName("base")[0];
			string baseHP = xmlBase.Attributes["hp"].Value;
			if (int.TryParse(baseHP, out _))
				_base.HP = int.Parse(baseHP);

			_base.MaxHP = _base.HP;
			_map = new TileMap(new Point(_mapWidth, _mapHeight), mapTiles);
			Globals.Map = _map;
			Globals.EnemyPath = _path;

			_currentWave = new Wave(0, new Vector2(_path.First().X * Globals.TILE_SIZE, _path.First().Y * Globals.TILE_SIZE));

			_towerMenu = new TowerMenu();
			_towers = new List<Tower>();
			_projectiles = new List<Projectile>();
			_score = 0;

			_font = Globals.Content.Load<SpriteFont>("buttonFont");
			_levelUpSound = Globals.Content.Load<SoundEffect>("level_up");
			_gameDuration = 0;
			ChooseTower();
		}

		/// <summary>
		/// Updates the wave, the towers, the projectiles and the tower menu when the game is paused.
		/// </summary>
		public override void Update()
        {
			if (_base.HP <= 0)
			{
				Switching = true;
				SwitchingScene = ScenesEnum.GameOverScene;
				Globals.Score = _score;
				Globals.GameDuration = _gameDuration;
				return;
			}
			if (Keyboard.GetState().IsKeyDown(Keys.Escape))
			{
				Switching = true;
				SwitchingScene = ScenesEnum.MenuScene;
				return;
			}
			if (!_paused)
			{
				_gameDuration += Globals.TotalSecondsElapsed;

				int enemiesBefore = _currentWave.Enemies.Count;
				_currentWave.Update(_base);
				int enemiesRemoved = enemiesBefore - _currentWave.Enemies.Count;
				if (enemiesRemoved > 0)
				{
					_score += enemiesRemoved;
					if (_score % 5 == 0)
					{
						_levelUpSound.Play();
						ChooseTower();
					}
				}
				if (!_currentWave.WaveActive)
				{
					_currentWave = new Wave(_currentWave.WaveNumber + 1, new Vector2(Globals.EnemyPath.First().X * Globals.TILE_SIZE, Globals.EnemyPath.First().Y * Globals.TILE_SIZE));
					_base.MaxHP += 1;
					_base.HP += 1;
				}

				foreach (var tower in _towers)
				{
					if (tower is Sniper)
					{
						((Sniper)tower).Update(_projectiles, _currentWave.Enemies);
						continue;
					}
					tower.Update(_projectiles, _currentWave.Enemies);
				}
				foreach (var projectile in _projectiles)
				{
					projectile.Update();

					foreach (var enemy in _currentWave.Enemies)
					{
						if (enemy.CollidesWith(new Rectangle(projectile.Position.ToPoint(), projectile.Size)))
						{
							enemy.HP -= projectile.Damage;
							projectile.Destroyed = true;
						}
					}
				}
				_projectiles.RemoveAll(projectile => projectile.Destroyed);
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
			_currentWave.Draw();

			if (_paused)
			{
				_towerMenu.Draw();
			}
			foreach (var tower in _towers)
			{
				if (tower is Sniper)
				{
					((Sniper)tower).Draw();
					continue;
				}
				tower.Draw();
			}
			_projectiles.ForEach(_projectile => _projectile.Draw());
			Globals.SpriteBatch.DrawString(_font, $"Points: {_score % 5}/5", new Vector2(20, 20), Color.White);
			Globals.SpriteBatch.DrawString(_font, $"Base HP: {_base.HP}/{_base.MaxHP}", new Vector2(20, 50), Color.White);

		}
		/// <summary>
		/// Pauses the game
		/// </summary>
		private void ChooseTower()
		{
			_paused = true;
		}

    }
}
