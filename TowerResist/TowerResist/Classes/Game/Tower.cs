using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TowerResist.Classes.Game.Map;
using TowerResist.Classes.Game.Map.Tiles;
using TowerResist.Managers;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: Tower.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class is an abstract class for other towers to inherit
	/// </summary>
	public abstract class Tower : Sprite
	{
		protected int _range;
		protected float _firerate;
		protected float _timer;
		protected Tile _tile;
		protected float _damage;
		protected int _numberOfProjectiles;

		public int Level;
		public int UpgradeCost { get; protected set; }
		public int PurchaseCost { get; protected set; }
		protected AnimatedSprite _animatedSprite;


		/// <summary>
		/// Sets the position of the tower to the exact tile
		/// </summary>
		/// <param name="position">The approximate position</param>
		/// <returns>true if placed, false if not placed</returns>
		public bool SetToTile(Vector2 position)
		{
			Point tilePosition = new Point((int)MathF.Round(position.X / Globals.TILE_SIZE), (int)MathF.Round(position.Y / Globals.TILE_SIZE));
			if (tilePosition.X < 0 || tilePosition.X >= Globals.Map.Tiles.GetLength(0) || tilePosition.Y < 0 || tilePosition.Y >= Globals.Map.Tiles.GetLength(1))
				return false;
			_tile = Globals.Map.Tiles[tilePosition.X, tilePosition.Y];
			if (_tile is not Grass)
			{
				return false;
			} else
			{
				if (((Grass)_tile).Tower != null)
					return false;

				if (PurchaseManager.Money < this.PurchaseCost)
					return false;

				((Grass)_tile).Tower = this;
			}
			Position = tilePosition.ToVector2() * Globals.TILE_SIZE;
			Position = new Vector2(Position.X + Globals.TILE_SIZE / 2, Position.Y + Globals.TILE_SIZE / 2);	
			return true;
		}

		public void Update(List<Projectile> projectiles, List<Enemy> enemies)
		{
			if (_animatedSprite != null)
			{
				_animatedSprite.Start();
				_animatedSprite.Update();
			}
			_timer += Globals.TotalSecondsElapsed;
			if (_timer >= _firerate)
			{
				foreach (var enemy in enemies)
				{
					if (MathF.Abs(enemy.Position.X - Position.X) <= _range && MathF.Abs(enemy.Position.Y - Position.Y) <= _range)
					{
						Shoot(projectiles);
						_timer = 0;
					}
				}

			}
		}

		protected abstract void Shoot(List<Projectile> projectiles);

		public abstract void Upgrade();

		public void Draw()
		{


			if (_animatedSprite != null)
			{
				_animatedSprite.Draw(Position, Vector2.One, SpriteEffects.None, 0, Size.ToVector2() / 2);
			} else
			{
				Globals.SpriteBatch.Draw(_texture, new Rectangle(Position.ToPoint(), Size), null, Color.White, 0, Size.ToVector2() / 2, SpriteEffects.None, 0);
			}

		}
	}
}
