using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.IO;
using System.Collections.Generic;
using TowerResist.Classes.Game.Map;

namespace TowerResist
{
	/// <summary>
	/// File name: Globals.cs <br/>
	/// Author: Theo Neusser <br/>
	/// Date: 2024-09-17 <br/>
	/// Description: <br/><br/>
	/// Used everywhere in the program when top-level constants, methods and properties are needed
	/// </summary>
	public static class Globals
	{
		public static float TotalSecondsElapsed { get; set; }

		/// <summary>
		/// True when the window is focused. <br/>
		/// Makes sure certain actions don't happen when the window isn't active.
		/// </summary>
		public static bool IsActive { get; set; }
		public static int TILE_SIZE { get; set; } = 48;

		public static int Score { get; set; } = 0;
		/// <summary>
		/// Game duration in seconds
		/// </summary>
		public static float GameDuration { get; set; } = 0;

		public static TileMap Map { get; set; } = null;
		public static ContentManager Content { get; set; }
		public static SpriteBatch SpriteBatch { get; set; }
		public static GraphicsDevice GraphicsDevice { get; set; }
		public static GraphicsDeviceManager GraphicsDeviceManager { get; set; }
		public static GraphicsAdapter GraphicsAdapter { get; set; }
		public static Rectangle WindowBounds { get; set; } = new(0, 0, 1440, 960);

		/// <summary>
		/// Keeps track of the GameTime
		/// </summary>
		/// <param name="gt"></param>
		public static void Update(GameTime gt)
		{
			TotalSecondsElapsed = (float)gt.ElapsedGameTime.TotalSeconds;
		}

		/// <summary>
		/// The path is stored statically so that every enemy doesn't have to instantiate it.
		/// </summary>
		public static List<AStarNavigator.Tile> EnemyPath = null;

		public static string GetFullPath(string fileName)
		{
			string path = Directory.GetCurrentDirectory();
			var parent = Directory.GetParent(path).Parent.Parent;
			path = Path.Join(parent.FullName, @"data");
			if (Directory.Exists(path))
			{
				return path + @"\" + fileName;
			}
			return null;
		}
	}
}
