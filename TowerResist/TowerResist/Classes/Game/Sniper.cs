using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: TeslaCoil.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class is a tower that shoots a projectile at a higher range
	/// </summary>
	public class Sniper : Tower
	{
		private int _numberOfProjectiles;
		private float _rotation;
		private Enemy _enemyToAim;
		private const int NUMBER_OF_TEXTURES = 3;
		private Texture2D _sniperTop;
		private Point TOP_CENTERING_POINT = new Point(13, 54);

		private SoundEffect _shootingSound;

		public Sniper()
		{
			Texture = Globals.Content.Load<Texture2D>("towers/sniper/sniper");
			_animatedSprite = null;
			Size = new Point(Globals.TILE_SIZE);

			var tower = new XmlDocument();
			string path = Globals.GetFullPath("sniper.xml");
			if (path == null)
				throw new FileNotFoundException();
			tower.Load(path);

			var data = tower.GetElementsByTagName("tower")[0];
			string range = data.ChildNodes[0].InnerText;
			string firerate = data.ChildNodes[1].InnerText;
			string amount = data.ChildNodes[2].InnerText;
			string damage = data.ChildNodes[3].InnerText;
			if (int.TryParse(range, out _))
				_range = int.Parse(range);
			if (float.TryParse(firerate, out _))
				_firerate = float.Parse(firerate);
			if (int.TryParse(amount, out _))
				_numberOfProjectiles = int.Parse(amount);
			if (float.TryParse(damage, out _))
				_damage = float.Parse(damage);

			_range *= Globals.TILE_SIZE;
			_enemyToAim = null;

			_sniperTop = Globals.Content.Load<Texture2D>("towers/sniper/top/sniperTop");
			List<Texture2D> textures = new List<Texture2D>();
			for (int i = 0; i < NUMBER_OF_TEXTURES; i++)
			{
				textures.Add(Globals.Content.Load<Texture2D>($"towers/sniper/base/base{i}"));
			}
			_animatedSprite = new AnimatedSprite(textures, 0.5f);

			_shootingSound = Globals.Content.Load<SoundEffect>("sniper_sound");
		}

		public new void Update(List<Projectile> projectiles, List<Enemy> enemies)
		{
			_animatedSprite.Start();
			_animatedSprite.Update();
			_timer += Globals.TotalSecondsElapsed;
			if (_enemyToAim == null)
			{
				foreach (var enemy in enemies)
				{
					if (MathF.Abs(enemy.Position.X - Position.X) <= _range && MathF.Abs(enemy.Position.Y - Position.Y) <= _range)
					{
						_enemyToAim = enemy;
					}
				}
			}

			if (_enemyToAim != null)
			{
				if (_enemyToAim.HP <= 0)
				{
					_enemyToAim = null;
					return;
				}
				float dotProduct = _enemyToAim.Position.X * Position.X + _enemyToAim.Position.Y * Position.Y;
				float lengths = _enemyToAim.Position.Length() * Position.Length();
				float radians = MathF.Atan2(_enemyToAim.Position.X - Position.X, Position.Y - _enemyToAim.Position.Y);
				// "Acos" => Arc cosine or cos^-1
				//_rotation = MathHelper.ToDegrees(MathF.Acos(dotProduct / lengths));

				_rotation = MathHelper.ToDegrees(radians);

				if (_rotation < 0)
				{
					_rotation += 360;
				}
				if (_timer >= _firerate)
				{
					Shoot(projectiles);
					_timer = 0;

				}
			}

		}

		public new void Draw()
		{
			_animatedSprite.Draw(Position, Vector2.One, SpriteEffects.None, 0, Size.ToVector2() / 2);
			Globals.SpriteBatch.Draw(_sniperTop, new Rectangle(Position.ToPoint(), new Point(_sniperTop.Width, _sniperTop.Height)), null, Color.White, MathHelper.ToRadians(_rotation), TOP_CENTERING_POINT.ToVector2(), SpriteEffects.None, 0);
		}

		protected override void Shoot(List<Projectile> projectiles)
		{
			for (int i = 0; i < _numberOfProjectiles; i++)
			{
				projectiles.Add(new Projectile(MathHelper.ToRadians(_rotation - 90), this.Position, _damage));
			}

			_shootingSound.Play();
		}


	}
}
