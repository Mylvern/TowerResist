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
using AStarNavigator.Providers;


namespace TowerResist.Scenes
{
	/// <summary>
	/// File name: GameScene.cs <br/>
	/// Author: Theo Neusser <br/>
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
		private TowerMenu _towerMenu;
		private List<Tower> _towers;
		private List<Projectile> _projectiles;
		private Base _base;

		private bool _menuActive;
		private Button _menuButton;
		private float _gameDuration;
		private SpriteFont _font;
		private SoundEffect _levelUpSound;

		private bool _paused;

		private const int UNBLOCKED_CASE = 1;

		protected override void LoadContent()
        {

        }
		
        public override void Activate()
        {

			NeedsToSwitch = false;
			XmlDocument map = new XmlDocument();

			var xmlPoints = LoadXMLPoints(map);

			List<AstarTile> points = new List<AstarTile>();
			SetUpPoints(points, xmlPoints);

			var path = CreatePath(points);
			_map = InitializeMap(path);

			var xmlBase = map.GetElementsByTagName("base")[0];
			string baseHP = xmlBase.Attributes["hp"].Value;
			if (int.TryParse(baseHP, out _))
				_base.HP = int.Parse(baseHP);

			_base.MaxHP = _base.HP;

			Globals.Map = _map;
			Globals.EnemyPath = path;

			_currentWave = new Wave(0, new Vector2(path.First().X * Globals.TILE_SIZE, path.First().Y * Globals.TILE_SIZE));

			_towerMenu = new TowerMenu();
			_towers = new List<Tower>();
			_projectiles = new List<Projectile>();

			_font = Globals.Content.Load<SpriteFont>("font");
			_levelUpSound = Globals.Content.Load<SoundEffect>("level_up");
			_gameDuration = 0;

			ExperienceManager.Init();
			_paused = true;
			PurchaseManager.Init();
			var texture = Globals.Content.Load<Texture2D>("button");
			Point size = new Point(texture.Width * 3, texture.Height * 2);
			_menuButton = new Button(texture, new Rectangle(new Point(Globals.WindowBounds.Width - size.X, Globals.WindowBounds.Height - size.Y), size), "Menu");
			_menuActive = false;
		}

		private List<AstarTile> CreatePath(List<AstarTile> points)
		{
			var tiles = new short[_mapWidth, _mapHeight];
			for (int i = 0; i < _mapWidth; i++)
			{
				for (int j = 0; j < _mapHeight; j++)
				{
					tiles[i, j] = UNBLOCKED_CASE;
				}
			}
			
			var navigator = new TileNavigator(
				new DefaultBlockedProvider(tiles),
				new StraightNeighborProvider(),
				new PythagorasAlgorithm(), // Computes distance between 2 neighbor tiles using Pythagoras' theorem.
				new ManhattanHeuristicAlgorithm() // Computes distance between the first tile and the last tile
			);


			List<AstarTile> path = new List<AstarTile>();
			for (int i = 0; i < points.Count - 1; i++)
			{
				path = path.Concat(navigator.Navigate(points[i], points[i + 1])).ToList();
			}
			points.RemoveRange(1, points.Count - 1);
			path = points.Concat(path).ToList();

			return path;
		}
	

		private TileMap InitializeMap(List<AstarTile> path)
		{
			GameTile[,] mapTiles = new GameTile[_mapWidth, _mapHeight];


			for (int i = 0; i < _mapWidth; i++)
			{
				for (int j = 0; j < _mapHeight; j++)
				{

					if (i == path.Last().X && j == path.Last().Y)
					{
						_base = new Base();
						mapTiles[i, j] = _base;

					}
					else if (path.Any(tile => tile.X == i && tile.Y == j))
						mapTiles[i, j] = new Sand();
					else
						mapTiles[i, j] = new Grass();
				}
			}

			return new TileMap(new Point(_mapWidth, _mapHeight), mapTiles);
		}

		private XmlNodeList LoadXMLPoints(XmlDocument map)
		{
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

			return map.GetElementsByTagName("points")[0].ChildNodes;
		}

		/// <summary>
		/// Updates the wave, the towers, the projectiles and the tower menu when the game is paused.
		/// </summary>
		public override void Update()
        {
			if (_base.HP <= 0)
			{
				NeedsToSwitch = true;
				SceneToSwitch = ScenesEnum.GameOverScene;
				Globals.Score = ExperienceManager.TotalScore;
				Globals.GameDurationSeconds = _gameDuration;
				return;
			}
			if (Keyboard.GetState().IsKeyDown(Keys.Escape))
			{
				NeedsToSwitch = true;
				SceneToSwitch = ScenesEnum.MenuScene;
				return;
			}
			if (!_paused)
			{
				var result = _menuButton.Update();
				if (result)
				{
					_menuActive = !_menuActive;
					return;
				}
				_gameDuration += Globals.TotalSecondsElapsed;
				PurchaseManager.Update();
				int enemiesBefore = _currentWave.Enemies.Count;
				_currentWave.Update(_base);
				int enemiesRemoved = enemiesBefore - _currentWave.Enemies.Count;
				if (enemiesRemoved > 0)
				{
					ExperienceManager.AddExperience(enemiesRemoved);
					PurchaseManager.AddMoney(enemiesRemoved * PurchaseManager.MONEY_PER_KILL);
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
			if (_menuActive || _paused)
			{
				bool result = _towerMenu.Update(_towers);

				if (result)
				{
					_menuActive = false;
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
			_menuButton.Draw(Color.White);
			_currentWave.Draw();

			if (_menuActive || _paused)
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
			ExperienceManager.Draw();
			PurchaseManager.Draw();
			_projectiles.ForEach(_projectile => _projectile.Draw());
			Globals.SpriteBatch.DrawString(_font, $"Base HP: {_base.HP}/{_base.MaxHP}", new Vector2(20, 80), Color.White);

		}

		private void SetUpPoints(List<AstarTile> points, XmlNodeList xmlPoints)
		{
			for (int i = 0; i < xmlPoints.Count; i++)
			{
				points.Add(new AstarTile(int.Parse(xmlPoints[i].Attributes["x"].Value), int.Parse(xmlPoints[i].Attributes["y"].Value)));
			}

		}

	}
}
