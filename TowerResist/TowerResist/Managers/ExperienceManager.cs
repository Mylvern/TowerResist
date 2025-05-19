using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TowerResist.Classes.Game.Map.Tiles;

namespace TowerResist.Managers
{
	public static class ExperienceManager
	{
		private static SpriteFont _font;
		private static int _currentLevel;
		private static int _currentExp;
		private static Vector2 _textPosition;
		private static float _expNeeded;

		public static bool LeveledUp { get; set; }

		public static int TotalScore { get; private set; }

		public static void Init()
		{
			_currentLevel = 1;
			_currentExp = 0;
			TotalScore = 0;
			_expNeeded = 5;
			_textPosition = new(20, 20);
			LeveledUp = true;
			_font = Globals.Content.Load<SpriteFont>("font");
		}

		private static void LevelUp()
		{
			LeveledUp = true;
		}

		public static void AddExperience(int amount)
		{
			_currentExp += amount;
			TotalScore += amount;
			if (_currentExp >= _expNeeded)
			{
				LevelUp();
				_currentLevel++;
				_currentExp = Convert.ToInt32(_currentExp - _expNeeded);
				_expNeeded = (int)((float)_expNeeded * 1.5f);
			}
		}

		public static void Draw()
		{
			Globals.SpriteBatch.DrawString(_font, $"Level {_currentLevel}: {_currentExp}/{_expNeeded}", _textPosition, Color.White);
		}
	}
}
