using AStarNavigator;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using System.IO;
using System.Xml;
using TowerResist.Classes.Game.Map.Tiles;

namespace TowerResist.Classes.Game
{
	public class Enemy : Sprite
	{
		private Texture2D _hpBarTexture;
		private const int ENEMY_SIZE = 48;
		private float _speed;
		private float _hp;
		private float _maxHP;
		private int _damage;
		private int _currentIndex = 0;

		private const int FOLLOWING_MARGIN = 5; 

		public float HP { get => _hp; set => _hp = value; }

		public float MaxHP { get => _maxHP; set => _maxHP = value; }
		public float Speed { get => _speed; set => _speed = value; }
		public Enemy(Vector2 position)
		{
			Texture = Globals.Content.Load<Texture2D>("enemy_1");
			Position = position;
			Size = new Point(ENEMY_SIZE, ENEMY_SIZE);

			var enemy = new XmlDocument();
			string path = Globals.GetFullPath("baseEnemy.xml");
			if (path == null)
				throw new FileNotFoundException();
			enemy.Load(path);

			var data = enemy.GetElementsByTagName("enemy")[0];
			string speed = data.ChildNodes[0].InnerText;
			string hp = data.ChildNodes[1].InnerText;
			string damage = data.ChildNodes[2].InnerText;
			if (int.TryParse(speed, out _))
				_speed = int.Parse(speed);
			if (float.TryParse(hp, out _))
				_hp = float.Parse(hp);
			if (int .TryParse(damage, out _))
				_damage = int.Parse(damage);
			_maxHP = _hp;
			_speed *= Globals.TILE_SIZE; // (If speed is 3, that would mean 3px a second, instead of 3 tiles. We would want it to be 3 * 32 or 96px a second)
			_hpBarTexture = Globals.Content.Load<Texture2D>("hp_bars/full_bar");
		}

		public void Update(Base @base)
		{
			if (Globals.EnemyPath == null) return;
			Tile tile = Globals.EnemyPath[_currentIndex];
			FollowPath(tile);
			int x = tile.X * Globals.TILE_SIZE;
			int y = tile.Y * Globals.TILE_SIZE;
			if (Position.X < x + FOLLOWING_MARGIN &&  Position.X > x - FOLLOWING_MARGIN && Position.Y < y + FOLLOWING_MARGIN && Position.Y > y - FOLLOWING_MARGIN)
			{
				_currentIndex++;
				if (_currentIndex >= Globals.EnemyPath.Count)
				{
					_currentIndex = Globals.EnemyPath.Count - 1;
					HP = 0;
					@base.HP -= _damage;
				}
			}

			float hpPercent = (float)_hp / _maxHP;
			hpPercent = MathF.Round(hpPercent, 1);
			if (hpPercent == 1)
			{
				_hpBarTexture = Globals.Content.Load<Texture2D>("hp_bars/full_bar");
				return;
			}
			if (hpPercent <= 0)
			{
				hpPercent = 0.1f;
			}
			_hpBarTexture = Globals.Content.Load<Texture2D>($"hp_bars/{MathF.Floor(hpPercent * 100)}_bar");
		}

		public void Draw()
		{
			Globals.SpriteBatch.Draw(_hpBarTexture, new Vector2(Position.X, Position.Y - _hpBarTexture.Height), Color.White);
			Globals.SpriteBatch.Draw(Texture, new Rectangle(Position.ToPoint(), Size), Color.White);
		}

		private void FollowPath(Tile tile)
		{
			int directionX = 1;
			int directionY = 1;
			int enemyX = tile.X * Globals.TILE_SIZE;
			int enemyY = tile.Y * Globals.TILE_SIZE;

			if (this.Position.X < enemyX + FOLLOWING_MARGIN && this.Position.X > enemyX - FOLLOWING_MARGIN)
			{
				directionX = 0;
			}
			else if (this.Position.X > enemyX)
			{
				directionX = -1;
			}

			if (this.Position.Y < enemyY + FOLLOWING_MARGIN && this.Position.Y > enemyY - FOLLOWING_MARGIN)
			{
				directionY = 0;
			}
			else if (this.Position.Y > enemyY)
			{
				directionY = -1;
			}

			float movementX = _speed * directionX;
			float movementY = _speed * directionY;

			Position = new Vector2(Position.X + movementX * Globals.TotalSecondsElapsed, Position.Y + movementY * Globals.TotalSecondsElapsed);
		}
	}
}
