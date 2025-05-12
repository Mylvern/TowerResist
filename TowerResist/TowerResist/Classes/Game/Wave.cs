using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TowerResist.Classes.Game.Map.Tiles;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: Wave.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Description: <br/><br/>
	/// This class spawns a number of enemy over a 5 second period. Each enemy's HP and Speed are increased based on the wave number
	/// </summary>
	public class Wave
	{
		public int WaveNumber { get; private set; }
		/// <summary>
		/// Time in seconds during which enemies spawn
		/// </summary>
		private const int SPAWNING_TIME = 5;
		private int _enemiesSpawned = 0;
		private float _delay;
		private float _secondsElapsed = 0;
		private List<Enemy> _enemies;

		public List<Enemy> Enemies { get => _enemies; private set => _enemies = value; }
		private Vector2 _position;
		private int _enemiesPerWave;

		public bool WaveActive = true;

		public Wave(int waveNumber, Vector2 position)
		{
			var wave = new XmlDocument();
			string path = Globals.GetFullPath("initialWave.xml");
			if (path == null)
				throw new FileNotFoundException();
			wave.Load(path);
			var data = wave.GetElementsByTagName("wave")[0];

			int enemiesPerWave = 0;
			string enemies = data.Attributes["enemies"].Value;
			if (int.TryParse(enemies, out _))
				enemiesPerWave = int.Parse(enemies);

			enemiesPerWave += waveNumber;

			_enemies = new List<Enemy>();
			_enemies.Add(new Enemy(position));
			_enemies.Last().HP += WaveNumber;
			_enemies.Last().MaxHP += WaveNumber;
			_enemiesSpawned++;
			WaveNumber = waveNumber;
			_delay = (float)SPAWNING_TIME / (float)enemiesPerWave;
			_position = position;
			_enemiesPerWave = enemiesPerWave;
		}

		public void Update(Base @base)
		{
			_secondsElapsed += Globals.TotalSecondsElapsed;
			if (_secondsElapsed >= _delay && _enemiesSpawned < _enemiesPerWave)
			{
				Debug.WriteLine(WaveNumber);
				_enemies.Add(new Enemy(_position));
				_enemies.Last().HP += WaveNumber;
				_enemies.Last().MaxHP += WaveNumber;
				for (int i = 0; i < WaveNumber; i++)
				{
					_enemies.Last().Speed *= 1.1f;
				}
				_enemiesSpawned++;
				_secondsElapsed = 0;
			}

			_enemies.ForEach(enemy => enemy.Update(@base));
			_enemies.RemoveAll(enemy => enemy.Destroyed);

			if (_enemies.Count == 0 && _enemiesSpawned >= _enemiesPerWave)
			{
				WaveActive = false;
			}
		}

		public void Draw()
		{
			_enemies.ForEach(enemy => enemy.Draw());
		}
	}
}
