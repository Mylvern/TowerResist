using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.IO;
using System.Xml;
using TowerResist.Classes.Game;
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
		private Label _gameOverLabel;
		private Label _scoreLabel;
		private Label _durationLabel;
		private SpriteFont _titleFont;
		private SpriteFont _font;
		private Texture2D _buttonTexture;

		private Point _size;
		private Button _backButton;

		public GameOverScene() : base() { }

		protected override void LoadContent()
		{
		}

		/// <summary>
		/// Called when the scene is activated
		/// </summary>
		public override void Activate()
		{
			NeedsToSwitch = false;
			_titleFont = Globals.Content.Load<SpriteFont>("titleFont");
			_font = Globals.Content.Load<SpriteFont>("buttonFont");
			_gameOverLabel = new Label("Game Over!", _titleFont);
			_scoreLabel = new Label($"Score: {Globals.Score}", _font);
			_durationLabel = new Label($"Game duration: {new TimeSpan(hours: 0, minutes: 0, seconds: (int)MathF.Floor(Globals.GameDuration)).ToString()}", _font);
			_buttonTexture = Globals.Content.Load<Texture2D>("button");

			_size = new Point(_buttonTexture.Width * 3, _buttonTexture.Height * 2);
			var pos = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, Globals.WindowBounds.Height - Globals.WindowBounds.Height / 4 - _size.Y / 2);
			var rectangle = new Rectangle(pos.ToPoint(), _size);
			_backButton = new Button(_buttonTexture, rectangle, "Back");

			SetBestScore();


		}

		private void SetBestScore()
		{
			var score = new XmlDocument();
			string path = Globals.GetFullPath("bestScore.xml");
			if (path == null)
				throw new FileNotFoundException();
			score.Load(path);

			var data = score.GetElementsByTagName("score")[0];
			string bestScoreStr = data.InnerText;
			int bestScore = 0;
			if (int.TryParse(bestScoreStr, out _))
				bestScore = int.Parse(bestScoreStr);

			if (bestScore < Globals.Score)
			{
				data.InnerText = Globals.Score.ToString();
			}
			score.Save(path);
		}

		public override void Update()
		{
			bool buttonClicked = _backButton.Update();
			if (buttonClicked)
			{
				NeedsToSwitch = true;
				SceneToSwitch = ScenesEnum.MenuScene;
				return;
			}
		}

		public override void Draw()
		{
			_gameOverLabel.Draw(new Vector2(Globals.WindowBounds.Width / 2 + _gameOverLabel.MeasureString().X / 2, Globals.WindowBounds.Height / 3 - _scoreLabel.MeasureString().Y), Color.White);
			_scoreLabel.Draw(new Vector2(Globals.WindowBounds.Width / 2 + _scoreLabel.MeasureString().X / 2, Globals.WindowBounds.Height / 9 - _scoreLabel.MeasureString().Y), Color.White);
			_durationLabel.Draw(new Vector2(Globals.WindowBounds.Width / 2 + _durationLabel.MeasureString().X / 2, Globals.WindowBounds.Height / 6 - _durationLabel.MeasureString().Y), Color.White);
			_backButton.Draw(Color.White);
		}
	}
}
