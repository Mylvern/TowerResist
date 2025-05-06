using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace TowerResist.Classes.Game
{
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
			_enemiesSpawned++;
			WaveNumber = waveNumber;
			_delay = (float)SPAWNING_TIME / (float)enemiesPerWave;
			_position = position;
			_enemiesPerWave = enemiesPerWave;
		}

		public void Update()
		{
			_secondsElapsed += Globals.TotalSecondsElapsed;
			if (_secondsElapsed >= _delay && _enemiesSpawned < _enemiesPerWave)
			{
				_enemies.Add(new Enemy(_position));
				_enemiesSpawned++;
				_secondsElapsed = 0;
			}

			_enemies.ForEach(enemy => enemy.Update());
			_enemies.RemoveAll(enemy => enemy.HP == 0);

			if (_enemies.Count == 0)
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
