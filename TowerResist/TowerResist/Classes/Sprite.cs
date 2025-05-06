using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Classes
{
	public abstract class Sprite
	{
		protected Texture2D _texture;
		protected Vector2 _position;
		protected Point _size;

		public Texture2D Texture { get => _texture; protected set => _texture = value; }
		public Vector2 Position { get => _position; set => _position = value; }
		public Point Size { get => _size; protected set => _size = value; }

		public Sprite()
		{

		}

		public bool CollidesWith(Rectangle other)
		{
			return Position.X < other.X + other.Width && other.X < Position.X + Size.X &&
				Position.Y < other.Y + other.Height && other.Y < Position.Y + Size.Y;
		}
	}
}

