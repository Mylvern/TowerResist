using AStarNavigator;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml;
using TowerResist.Classes.Game.Map.Tiles;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: Enemy.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-06 <br/>
	/// Description: <br/><br/>
	/// This class is an enemy that follows a path given until it reaches the base. It disappears on contact with the base or when its HP reaches 0
	/// </summary>
	public class Enemy : Sprite
	{
		
		private Texture2D _hpBarTexture;
		private SoundEffect _deathSoundEffect;
		private const int ENEMY_SIZE = 48;
		private float _speed;
		private float _hp;
		private float _maxHP;
		private int _damage;
		public int CurrentIndex = 0;
		private AnimatedSprite _runningSprite;
		private const int NUMBER_OF_TEXTURES_RUNNING = 25;
		private AnimatedSprite _dyingSprite;
		private const int NUMBER_OF_TEXTURES_DYING = 13;

		public bool Running;

		private bool _soundPlayed;

		public bool Destroyed;

		private const int FOLLOWING_MARGIN = 5;

		public const float MAX_SPEED = 20f * Globals.TILE_SIZE;
		private const int DEFAULT_HP = 2;
		private const int DEFAULT_SPEED = 1;
		private const int DEFAULT_DAMAGE = 1;

		public float HP { get => _hp; set => _hp = value; }

		public float MaxHP { get => _maxHP; set => _maxHP = value; }
		public float Speed { get => _speed; set => _speed = value; }
		public Enemy(Vector2 position)
		{
			Texture = Globals.Content.Load<Texture2D>("enemy_1");
			Position = position;
			Size = new Point(ENEMY_SIZE, ENEMY_SIZE);

			SetXMLStats();
			if (_hp <= 0.5f)
			{
				_hp = DEFAULT_HP;
			}
			if (_speed <= 0.5f)
			{
				_speed = DEFAULT_SPEED;
			}
			if (_damage <= 0.5f)
			{
				_damage = DEFAULT_DAMAGE;
			}

			_maxHP = _hp;
			_speed *= Globals.TILE_SIZE; // (If speed is 3, that would mean 3px a second, instead of 3 tiles. We would want it to be 3 * 32 or 96px a second)
			_hpBarTexture = Globals.Content.Load<Texture2D>("hp_bars/full_bar");

			List<Texture2D> runningTextures = new List<Texture2D>();
			for (int i = 0; i < NUMBER_OF_TEXTURES_RUNNING; i++)
			{
				runningTextures.Add(Globals.Content.Load<Texture2D>($"enemy/Run/Version1_Run_{i}"));
			}
			_runningSprite = new AnimatedSprite(runningTextures, 0.1f);

			List<Texture2D> dyingTextures = new List<Texture2D>();
			for (int i = 0; i < NUMBER_OF_TEXTURES_DYING; i++)
			{
				dyingTextures.Add(Globals.Content.Load<Texture2D>($"enemy/Death/Version1_Death1_{i}"));
			}

			_dyingSprite = new AnimatedSprite(dyingTextures, 0.1f);
			Running = true;
			Destroyed = false;
			_deathSoundEffect = Globals.Content.Load<SoundEffect>("death_sound");
			_soundPlayed = false;
		}

		private void SetXMLStats()
		{
			var enemy = new XmlDocument();
			string path = Globals.GetFullPath("baseEnemy.xml");
			if (path == null)
				throw new FileNotFoundException();
			enemy.Load(path);

			var data = enemy.GetElementsByTagName("enemy")[0];
			string speed = data.ChildNodes[0].InnerText;
			string hp = data.ChildNodes[1].InnerText;
			string damage = data.ChildNodes[2].InnerText;
			if (float.TryParse(speed, out _))
				_speed = float.Parse(speed);
			if (float.TryParse(hp, out _))
				_hp = float.Parse(hp);
			if (int.TryParse(damage, out _))
				_damage = int.Parse(damage);


		}

		public void Update(Base @base)
		{
			if (Globals.EnemyPath == null) return;
			if (HP <= 0)
			{
				if (!_soundPlayed)
				{
					_soundPlayed = true;
					_deathSoundEffect.Play();
				}
				if (!_dyingSprite.PlayedOnce)
				{
					Running = false;
					_runningSprite.Stop();
					_dyingSprite.Start();
					_dyingSprite.Update();
				}
				else
				{
					Destroyed = true;
				}

				return;
			}
			if (!_runningSprite.Active && Running)
				_runningSprite.Start();
			_runningSprite.Update();
			Tile tile = Globals.EnemyPath[CurrentIndex];
			FollowPath(tile);
			int x = tile.X * Globals.TILE_SIZE;
			int y = tile.Y * Globals.TILE_SIZE;
			if (Position.X < x + FOLLOWING_MARGIN &&  Position.X > x - FOLLOWING_MARGIN && Position.Y < y + FOLLOWING_MARGIN && Position.Y > y - FOLLOWING_MARGIN)
			{
				CurrentIndex++;
				if (CurrentIndex >= Globals.EnemyPath.Count)
				{
					CurrentIndex = Globals.EnemyPath.Count - 1;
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
			//Globals.SpriteBatch.Draw(Texture, new Rectangle(Position.ToPoint(), Size), Color.White);
			if (Running)
			{
				float scaleX = (float)Globals.TILE_SIZE / _runningSprite.SourceRectangles[_runningSprite.Frame].Width;
				Globals.SpriteBatch.Draw(_hpBarTexture, new Vector2(Position.X, Position.Y - _hpBarTexture.Height), Color.White);


				_runningSprite.Draw(Position, new Vector2(scaleX, scaleX), SpriteEffects.None, 0, new Vector2(0.5f, 0.5f));
			}
			else
			{
				float scaleX = (float)Globals.TILE_SIZE / _dyingSprite.SourceRectangles[_dyingSprite.Frame].Width;

				_dyingSprite.Draw(Position, new Vector2(scaleX, scaleX), SpriteEffects.None, 0, new Vector2(0.5f, 0.5f));
			}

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
