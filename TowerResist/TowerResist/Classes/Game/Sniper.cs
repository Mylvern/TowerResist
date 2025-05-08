using Microsoft.Xna.Framework;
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
		public Sniper()
		{
			Texture = Globals.Content.Load<Texture2D>("prototype_tower");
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
		}

		public new void Update(List<Projectile> projectiles, List<Enemy> enemies)
		{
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

		public void Draw()
		{
			Globals.SpriteBatch.Draw(_texture, new Rectangle(Position.ToPoint(), Size), null, Color.White, MathHelper.ToRadians(_rotation), Size.ToVector2() / 2, SpriteEffects.None, 0);
		}

		protected override void Shoot(List<Projectile> projectiles)
		{
			for (int i = 0; i < _numberOfProjectiles; i++)
			{
				projectiles.Add(new Projectile(MathHelper.ToRadians(_rotation - 90), this.Position, _damage));
			}
		}


	}
}
