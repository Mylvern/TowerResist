using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using System;
using System.Xml;
using System.Collections.Generic;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: TeslaCoil.cs <br/>
	/// Author: Theo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class is a tower that shoots projectiles in a circle when detecting an enemy
	/// </summary>
	public class TeslaCoil : Tower
	{
		private const int NUMBER_OF_TEXTURES = 5;
		
		public TeslaCoil()
		{
			Texture = Globals.Content.Load<Texture2D>("towers/tesla/tesla");
			Size = new Point(Globals.TILE_SIZE);
			Level = 1;
			UpgradeCost = 3;
			PurchaseCost = 8;

			SetXMLStats();

			_range *= Globals.TILE_SIZE;
			List<Texture2D> textures = new List<Texture2D>();
			for (int i = 0; i < NUMBER_OF_TEXTURES; i++)
			{
				textures.Add(Globals.Content.Load<Texture2D>($"towers/tesla/tesla{i}"));
			}
			_animatedSprite = new AnimatedSprite(textures, 0.1f);
		}

		private void SetXMLStats()
		{
			var tower = new XmlDocument();
			string path = Globals.GetFullPath("teslaCoil.xml");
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
		}

		protected override void Shoot(List<Projectile> projectiles)
		{
			float angle = 0;
			for (int i = 0; i < _numberOfProjectiles; i++)
			{
				projectiles.Add(new Projectile(MathHelper.ToRadians(angle), this.Position, _damage));
				angle += 360 / _numberOfProjectiles;
				if (angle > 360)
				{
					angle -= 360;
				}
			}
		}

		public override void Upgrade()
		{
			Level += 1;
			UpgradeCost = (int)MathF.Round(UpgradeCost * 2.5f);
			_damage += 0.05f;
			if (Level % 3 == 0)
			{
				_numberOfProjectiles += 1;
			}
		}
	}
}
