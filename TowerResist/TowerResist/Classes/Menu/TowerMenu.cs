using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.DXGI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using TowerResist.Classes.Game;
using TowerResist.Managers;

namespace TowerResist.Classes.Menu
{
	/// <summary>
	/// File name: TowerMenu.cs <br/>
	/// Author: Theo Neusser <br/>
	/// Date: 2025-05-07 <br/>
	/// Description: <br/><br/>
	/// This class contains all the components used for a menu to choose towers.
	/// </summary>
	public class TowerMenu
	{
		/// <summary>
		/// Description: <br/><br/>
		/// This class manages the drag and drop of towers, as well as showing them in the menu.
		/// </summary>
		private class MenuElement
		{
			private Label _label;
			private Texture2D _texture;
			private Rectangle _rect;
			private MouseState _lastState;
			private bool _dragging;

			public Vector2 InitialPosition { get; }

			public Tower Tower { get; private set; }
			public Vector2 Position {
				get => _rect.Location.ToVector2(); 
				set 
				{
					_rect.Location = value.ToPoint();
				}
			}

			public Texture2D Texture { get { return _texture; } }
			public MenuElement(Label label, Tower tower, Vector2 position) 
			{
				_label = label;
				_texture = tower.Texture;
				Tower = tower;
				_dragging = false;
				_rect = new Rectangle(position.ToPoint(), new Point(_texture.Width + (int)_label.MeasureString().X, _texture.Height));
				_rect.Location = new Point((int)(_rect.X + _label.MeasureString().X), _rect.Y);
				InitialPosition = _rect.Location.ToVector2();
			}


			/// <summary>
			/// Checks if the cursor is hovering over the element. <br/>
			/// Also checks if the button is pressed to drag or not.
			/// </summary>
			/// <returns>true if the element was placed, false otherwise</returns>
			public bool Update(Vector2 menuPosition)
			{
				MouseState mouseState = Mouse.GetState();
				Rectangle cursor = new Rectangle(mouseState.Position.X, mouseState.Position.Y, 1, 1);

				if (cursor.Intersects(this._rect) && Globals.IsActive)
				{
					if (mouseState.LeftButton == ButtonState.Pressed && _lastState.LeftButton == ButtonState.Released)
					{
						_lastState = mouseState;
						_dragging = true;
					}
				}
				
				if (_dragging && Globals.IsActive)
				{
					if (mouseState.LeftButton != ButtonState.Pressed)
					{
						_dragging = false;
						if (_rect.X <= menuPosition.X && _rect.Y >= menuPosition.Y)
						{
							_rect.Location = InitialPosition.ToPoint();
							return false;
						}

						return true;
					}

					_rect.Location = new Vector2(mouseState.Position.X - _texture.Width / 2, mouseState.Position.Y - _texture.Height / 2).ToPoint();
				}


				_lastState = mouseState;
				return false;
			}

			public void Draw()
			{
				Globals.SpriteBatch.Draw(_texture, new Vector2(_rect.X, _rect.Y), Color.White);
				if (!_dragging)
				{
					_label.Draw(new Vector2(_rect.X - _label.MeasureString().X, _rect.Y), Color.Black);
				}
				else
				{
					int x = (int)MathF.Round((float)_rect.X / Globals.TILE_SIZE);
					int y = (int)MathF.Round((float)_rect.Y / Globals.TILE_SIZE);
					x *= Globals.TILE_SIZE;
					y *= Globals.TILE_SIZE;
					Texture2D texture = new Texture2D(Globals.GraphicsDevice, 1, 1);
					Color color = Color.Green;
					if (PurchaseManager.Money < this.Tower.PurchaseCost)
					{
						color = Color.Red;
					}
					texture.SetData(new Color[] { color });
					Globals.SpriteBatch.Draw(texture, new Rectangle(x, y, Globals.TILE_SIZE, Globals.TILE_SIZE), Color.White * 0.5f);
				}
			}
		}
		private Rectangle _rectangle;
		private Texture2D _texture;
		private Color _color;
		private float _opacity;

		private List<MenuElement> _elements;

		public TowerMenu() 
		{
			_rectangle = new Rectangle(0, Globals.WindowBounds.Height - 200, 400, 200);
			_texture = new Texture2D(Globals.GraphicsDevice, 1, 1);
			_color = Color.Yellow;
			_opacity = 0.8f;
			_texture.SetData<Color>(new Color[] { _color });

			int startX = _rectangle.X + 20;
			int startY = _rectangle.Y + 20;

			_elements = new List<MenuElement>();
			_elements.Add(new MenuElement(new Label("Sniper (5g):", Globals.Content.Load<SpriteFont>("font")), new Sniper(), new Vector2(startX, startY)));
			startY += _elements[0].Texture.Height * 2;
			_elements.Add(new MenuElement(new Label("Tesla Coil (8g):", Globals.Content.Load<SpriteFont>("font")), new TeslaCoil(), new Vector2(startX, startY)));


		}

		/// <summary>
		/// Updates every element
		/// </summary>
		/// <returns>true if a tower was placed, false otherwise</returns>
		public bool Update(List<Tower> towers)
		{
			foreach (var element in _elements)
			{
				bool result = element.Update(new Vector2(_rectangle.X + _rectangle.Width, _rectangle.Y));
				if (result)
				{
					if (element.Tower is TeslaCoil)
					{
						towers.Add(new TeslaCoil());
					}
					else if (element.Tower is Sniper)
					{
						towers.Add(new Sniper());
					}
					result = towers.Last().SetToTile(element.Position);
					element.Position = element.InitialPosition;
					if (!result)
					{
						towers.RemoveAt(towers.Count - 1);
						return false;
					}
					PurchaseManager.AddMoney(-element.Tower.PurchaseCost);

					return true;
				}
			}
			return false;
		}

		public void Draw()
		{
			Globals.SpriteBatch.Draw(_texture, _rectangle, Color.White * _opacity);
			foreach (var element in _elements)
			{
				element.Draw();
			}
		}
	}
}
