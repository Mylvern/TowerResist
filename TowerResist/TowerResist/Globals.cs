using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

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
		public static int TILE_SIZE { get; set; } = 32;
		public static ContentManager Content { get; set; }
		public static SpriteBatch SpriteBatch { get; set; }
		public static GraphicsDevice GraphicsDevice { get; set; }
		public static GraphicsDeviceManager GraphicsDeviceManager { get; set; }
		public static GraphicsAdapter GraphicsAdapter { get; set; }
		public static Rectangle WindowBounds { get; set; } = new(0, 0, 960, 640);

		/// <summary>
		/// Keeps track of the GameTime
		/// </summary>
		/// <param name="gt"></param>
		public static void Update(GameTime gt)
		{
			TotalSecondsElapsed = (float)gt.ElapsedGameTime.TotalSeconds;
		}
	}
}
