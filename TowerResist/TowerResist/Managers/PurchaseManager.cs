using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TowerResist.Classes.Game;
using TowerResist.Classes.Game.Map.Tiles;
using TowerResist.Classes.Menu;

namespace TowerResist.Managers
{
	public static class PurchaseManager
	{
		public const int MONEY_PER_KILL = 5;
		public static int Money { get; private set; }
		private static SpriteFont _font;
		private static Vector2 _position;

		private static bool _upgrading;
		private static Texture2D _texture;
		private static Rectangle _upgradeRectangle;
		private static Color _menuColor;
		private static Label _costLabel;
		private static Button _upgradeButton;

		private static Tower _tower;
		private static MouseState _lastState;

		public static void Init()
		{
			Money = 0;
			_position = new Vector2(20, 50);
			_font = Globals.Content.Load<SpriteFont>("font");
			_upgrading = false;
			_upgradeRectangle = new Rectangle(0, 0, 200, 200);
			_texture = new Texture2D(Globals.GraphicsDevice, 1, 1);
			_menuColor = Color.Red;
			_texture.SetData(new Color[] { _menuColor });

			Texture2D buttonTexture = Globals.Content.Load<Texture2D>("button");
			Point size = new Vector2(buttonTexture.Width * 1.5f, buttonTexture.Height * 1.5f).ToPoint();
			Rectangle rectangle = new Rectangle(Vector2.Zero.ToPoint(), size);
			_costLabel = new Label("", _font);
			_upgradeButton = new Button(buttonTexture, rectangle, "Upgrade");
		}

		public static void Update()
		{
			var mouseState = Mouse.GetState();
			if (_upgrading)
			{
				bool result = _upgradeButton.Update();
				if (result)
				{
					if (Money >= _tower.UpgradeCost)
					{
						Money -= _tower.UpgradeCost;
						_tower.Upgrade();
						_costLabel.Text = $"Cost: {_tower.UpgradeCost}";
						_upgrading = false;
					}
				}
			}

			Point tilePos = new Point((int)Math.Floor(mouseState.X / (float)Globals.TILE_SIZE), (int)Math.Floor(mouseState.Y / (float)Globals.TILE_SIZE));
			if (tilePos.X < 0 || tilePos.Y < 0 || tilePos.X >= Globals.Map.Size.X || tilePos.Y >= Globals.Map.Size.Y)
				return;
			var tile = Globals.Map.Tiles[tilePos.X, tilePos.Y];
			if (tile is Grass)
			{
				if (((Grass)tile).Tower != null && mouseState.LeftButton == ButtonState.Released && _lastState.LeftButton == ButtonState.Pressed)
				{
					_tower = ((Grass)tile).Tower;
					_costLabel.Text = $"Cost: {_tower.UpgradeCost}";
					if (_upgrading)
					{
						_upgrading = false;
					}
					else
					{
						_upgrading = true;
						_upgradeRectangle.Location = _tower.Position.ToPoint();
						_upgradeButton.Rectangle = new Rectangle(new Point(_upgradeRectangle.X + _upgradeRectangle.Width / 4, _upgradeRectangle.Y), _upgradeButton.Rectangle.Size);

					}

				}
			}

			_lastState = mouseState;
		}

		public static void AddMoney(int money)
		{
			Money += money;
		}

		public static void Draw()
		{
			Globals.SpriteBatch.DrawString(_font, $"Money: {Money}", _position, Color.White);
			if (_upgrading)
			{
				Globals.SpriteBatch.Draw(_texture, _upgradeRectangle, null, Color.White * 0.5f, 0, new Vector2(0, 0.5f), SpriteEffects.None, 0);
				_upgradeButton.Draw(Color.White);
				_costLabel.Draw(new Vector2(_upgradeButton.Rectangle.X + _costLabel.MeasureString().X, _upgradeButton.Rectangle.Y - _upgradeButton.Rectangle.Height - 5), Color.White);
			}
		}
	}
}
