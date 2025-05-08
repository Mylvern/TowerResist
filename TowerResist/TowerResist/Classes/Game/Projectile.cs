using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace TowerResist.Classes.Game
{
	public class Projectile : Sprite
	{
		public Vector2 Direction { get; set; }

		public float Speed { get; private set; }

		public float Damage { get; private set; }

		public bool Destroyed { get; set;}

		public Projectile(float rotation, Vector2 position, float damage)
		{
			Direction = new((float)Math.Cos(rotation), (float)Math.Sin(rotation));
			Position = position;
			Texture = Globals.Content.Load<Texture2D>("bullet");
			Size = new Point(Texture.Width, Texture.Height);

			XmlDocument bullet = new XmlDocument();
			string path = Globals.GetFullPath("projectile.xml");
			if (path == null)
				throw new FileNotFoundException();
			bullet.Load(path);

			var data = bullet.GetElementsByTagName("projectile")[0];
			string speed = data.ChildNodes[0].InnerText;
			if (int.TryParse(speed, out _))
				Speed = int.Parse(speed);

			Speed *= Globals.TILE_SIZE;
			Damage = damage;
		}

		public void Update()
		{
			Position += Direction * Speed * Globals.TotalSecondsElapsed;
			if (Position.X <= 0 || Position.X >= Globals.WindowBounds.Width || Position.Y >= Globals.WindowBounds.Height || Position.Y <= 0)
			{
				Destroyed = true;
			}
		}

		public void Draw()
		{
			Globals.SpriteBatch.Draw(Texture, new Rectangle((int)Position.X, (int)Position.Y, Texture.Width, Texture.Height), null, Color.White, 0, new Vector2(Texture.Width / 2, Texture.Height / 2), SpriteEffects.None, 0);

		}
	}
}
