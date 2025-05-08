using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;
using TowerResist.Managers;

namespace TowerResist
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
		private GameManager _gameManager;
		float _time = 0;
		int calls = 0;

		public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

		}

		protected override void Initialize()
        {
			Globals.Content = Content;
			Globals.GraphicsDevice = GraphicsDevice;
			Globals.SpriteBatch = new SpriteBatch(GraphicsDevice);
			Globals.GraphicsDeviceManager = _graphics;
			Globals.GraphicsAdapter = Globals.GraphicsDevice.Adapter;
			_gameManager = new();
			base.Initialize();


		}

        protected override void LoadContent()
        {
			_graphics.PreferredBackBufferWidth = Globals.WindowBounds.Width;
			_graphics.PreferredBackBufferHeight = Globals.WindowBounds.Height;
			_graphics.ApplyChanges();

		}

        protected override void Update(GameTime gameTime)
        {

			Globals.Update(gameTime);
			Globals.IsActive = IsActive;
			_gameManager.Update();
			if (_gameManager.Quitting)
			{
				this.Exit();
			}
			base.Update(gameTime);
		}

        protected override void Draw(GameTime gameTime)
        {
			_gameManager.Draw();
			base.Draw(gameTime);
		}
    }
}
