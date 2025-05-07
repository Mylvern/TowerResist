using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using System;
using System.Xml;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: TeslaCoil.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class is a tower that shoots projectiles in a circle when detecting an enemy
	/// </summary>
	public class TeslaCoil : Tower
	{
		public TeslaCoil()
		{
			Texture = Globals.Content.Load<Texture2D>("prototype_tower");
			Size = new Point(Globals.TILE_SIZE);
			var tower = new XmlDocument();
			string path = Globals.GetFullPath("teslaCoil.xml");
			if (path == null)
				throw new FileNotFoundException();
			tower.Load(path);

			var data = tower.GetElementsByTagName("tower")[0];
			string range = data.ChildNodes[0].InnerText;
			string firerate = data.ChildNodes[1].InnerText;
			if (int.TryParse(range, out _))
				_range = int.Parse(range);
			if (float.TryParse(firerate, out _))
				_firerate = float.Parse(firerate);
		}

		public void Update()
		{

		}


	}
}
