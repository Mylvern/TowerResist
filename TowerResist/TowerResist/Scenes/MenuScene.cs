using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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

        private SpriteFont _buttonMessage;
        private Texture2D _buttonTexture;
        private Point _size = new Point();

        /// <summary>
        /// Calls the parent constructor
        /// </summary>
        /// <param name="game">Game Manager</param>
        public MenuScene(GameManager game) : base(game) { }

        /// <summary>
        /// Loads the textures, the positions and the sizes of the buttons.
        /// </summary>
        protected override void LoadContent()
        {
            _buttonMessage = Globals.Content.Load<SpriteFont>("buttonFont");
            _buttonTexture = Globals.Content.Load<Texture2D>("button");

            _size = new Point(_buttonTexture.Width * 3, _buttonTexture.Height * 2);
            var position = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, 100);
            var rectangle = new Rectangle((int)position.X, (int)position.Y, _size.X, _size.Y);
            _playButton = new Button(_buttonTexture, position, rectangle, "Play");
            position = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, 300);
            rectangle = new Rectangle((int)position.X, (int)position.Y, _size.X, _size.Y);
            _quitButton = new Button(_buttonTexture, position, rectangle, "Quit");
        }

        /// <summary>
        /// Called when the scene is activated
        /// </summary>
        public override void Activate()
        {
            _switching = false;
            ResetButtons();
            // Equivalent to Initialize
        }

        /// <summary>
        /// Checks if a button is clicked
        /// </summary>
        public override void Update()
        {
            bool buttonClicked = _playButton.Update();
            if (buttonClicked)
            {
                _switching = true;
                SwitchingScene = ScenesEnum.GameScene;
                return;
            }

            buttonClicked = _quitButton.Update();
            if (buttonClicked)
            {
                Quitting = true;
                return;
            }

        }

        /// <summary>
        /// Calls the Draw Method for every button
        /// </summary>
        public override void Draw()
        {
            _playButton.Draw();
            _quitButton.Draw();
        }

        private void ResetButtons()
        {
            var position = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, 100);
            var rectangle = new Rectangle((int)position.X, (int)position.Y, _size.X, _size.Y);
            _playButton = new Button(_buttonTexture, position, rectangle, "Play");
            position = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, 200);
            rectangle = new Rectangle((int)position.X, (int)position.Y, _size.X, _size.Y);
            position = new Vector2(Globals.WindowBounds.Width / 2 - _size.X / 2, 300);
            rectangle = new Rectangle((int)position.X, (int)position.Y, _size.X, _size.Y);
            _quitButton = new Button(_buttonTexture, position, rectangle, "Quit");
        }

    }
}
