using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System.IO;
using System.Xml;
using TowerResist.Classes.Menu;
using TowerResist.Managers;

namespace TowerResist.Scenes
{
    /// <summary>
    /// File name: MenuScene.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Called by SceneManager.cs <br></br>
    /// First scene that appears when the game is started. <br/>
    /// Allows the user to switch to different scenes
    /// </summary>
    public class MenuScene : Scene
    {
        private Button _playButton;
        private Button _quitButton;
        private Song _song;
        private SpriteFont _font;
        private Label _bestScoreLabel;
		private Texture2D _background;

		private Texture2D _buttonTexture;
        private Point _size = new Point();

        public MenuScene() : base() 
        {
            _song = Globals.Content.Load<Song>("bgm");
        }

		/// <summary>
		/// Loads the textures, the positions and the sizes of the buttons.
		/// </summary>
		protected override void LoadContent()
        {
			_font = Globals.Content.Load<SpriteFont>("buttonFont");
			_buttonTexture = Globals.Content.Load<Texture2D>("button");
			_background = Globals.Content.Load<Texture2D>("background");

			_size = new Point(_buttonTexture.Width * 3, _buttonTexture.Height * 2);

            var position = new Vector2(_size.X / 2, Globals.WindowBounds.Height / 4);
            var rectangle = new Rectangle(position.ToPoint(), _size);
            _playButton = new Button(_buttonTexture, rectangle, "Play");

            position = new Vector2(_size.X / 2, Globals.WindowBounds.Height / 2);
            rectangle = new Rectangle(position.ToPoint(), _size);
            _quitButton = new Button(_buttonTexture, rectangle, "Quit");
        }

        public override void Activate()
        {
            NeedsToSwitch = false;

            MediaPlayer.Play(_song);

			_bestScoreLabel = new Label($"Best score: {GetBestScore()}", _font);
		}

        private string GetBestScore()
        {
			var score = new XmlDocument();
			string path = Globals.GetFullPath("bestScore.xml");
			if (path == null)
				throw new FileNotFoundException();
			score.Load(path);

			var data = score.GetElementsByTagName("score")[0];
			return data.InnerText;
		}

        /// <summary>
        /// Checks if a button is clicked
        /// </summary>
        public override void Update()
        {
            bool buttonClicked = _playButton.Update();
            if (buttonClicked)
            {
				NeedsToSwitch = true;
                SceneToSwitch = ScenesEnum.GameScene;
                MediaPlayer.Stop();
                return;
            }

            buttonClicked = _quitButton.Update();
            if (buttonClicked)
            {
                IsQuitting = true;
                return;
            }

        }

        /// <summary>
        /// Calls the Draw Method for every button
        /// </summary>
        public override void Draw()
        {
            Globals.SpriteBatch.Draw(_background, new Rectangle(0, 0, Globals.WindowBounds.Width, Globals.WindowBounds.Height), Color.White);
            _bestScoreLabel.Draw(new Vector2(_playButton.Rectangle.X + _bestScoreLabel.MeasureString().X, Globals.WindowBounds.Height / 6 - _bestScoreLabel.MeasureString().Y), Color.White);
            _playButton.Draw(Color.White);
            _quitButton.Draw(Color.White);
        }

    }
}
