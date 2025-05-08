using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TowerResist.Classes.Menu;
using TowerResist.Managers;

namespace TowerResist.Scenes
{
	/// <summary>
	/// File name: GameOverScene.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: 2025-05-08 <br/>
	/// Description: <br/><br/>
	/// Called by SceneManager.cs <br></br>
	/// This scene plays when the Game is lost.
	/// </summary>
	public class GameOverScene : Scene
	{
		Label gameOverLabel;

		public GameOverScene() : base() { }

		protected override void LoadContent()
		{
		}

		/// <summary>
		/// Called when the scene is activated
		/// </summary>
		public override void Activate()
		{
			Switching = false;
			gameOverLabel = new Label("Game Over!", Globals.Content.Load<SpriteFont>("titleFont"));

		}

		public override void Update()
		{
		}

		public override void Draw()
		{
			gameOverLabel.Draw(new Vector2(Globals.WindowBounds.Width / 2 + gameOverLabel.MeasureString().X / 2, 50), Color.White);
		}
	}
}
