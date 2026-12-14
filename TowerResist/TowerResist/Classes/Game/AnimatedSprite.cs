using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace TowerResist.Classes.Game
{
	/// <summary>
	/// File name: AnimatedSprite.cs <br/>
	/// Author: Théo Neusser <br/>
	/// Date: Theo Neusser <br/>
	/// Version: 2 <br/>
	/// Description: <br/><br/>
	/// Manages a range of sprite to draw an animated texture.<br/>
	/// </summary>
	public class AnimatedSprite
	{
		public List<Rectangle> SourceRectangles { get; } = new List<Rectangle>();

		public List<Texture2D> Textures { get; } = new List<Texture2D>();

		private readonly int _frames;

		private int _frame;

		private int _temporaryFrame;

		private bool _temporaryAnimation = false;

		private readonly float _frameTime;

		private float _frameTimeLeft;

		private bool _active = false;

		private bool _playedOnce = false;

		public int Frame { get => _frame; set => _frame = value; }
		public bool Active { get => _active; set => _active = value; }
		public int TemporaryFrame { get => _temporaryFrame; set => _temporaryFrame = value; }
		public bool TemporaryAnimation { get => _temporaryAnimation; set => _temporaryAnimation = value; }
		public bool PlayedOnce { get => _playedOnce; set => _playedOnce = value; }

		public AnimatedSprite(List<Texture2D> textures, float frameTime)
		{
			Textures = textures;
			_frames = textures.Count;
			_frameTime = frameTime;
			_frameTimeLeft = _frameTime;
			_temporaryFrame = 0;
			for (int i = 0; i < textures.Count; i++)
			{
				Color[] pixelArray = new Color[textures[i].Width * textures[i].Height];
				textures[i].GetData(pixelArray);
				Rectangle rectangle = new(0, 0, textures[i].Width, textures[i].Height);
				Rectangle fixedRect = FindPreciseRectangle(pixelArray, rectangle, textures[i].Width);
				SourceRectangles.Add(fixedRect);
			}


		}

		public void Stop()
		{
			_active = false;
		}

		public Point GetSize()
		{
			Point size = SourceRectangles[Frame].Size;
			return size;
		}

		public void Start()
		{
			_active = true;
		}

		public void Reset()
		{
			Frame = 0;
			_frameTimeLeft = _frameTime;
		}

		public void AnimateFrame(float frameTime, int frame)
		{
			_temporaryAnimation = true;
			_temporaryFrame = Frame;
			_frameTimeLeft = frameTime;
			Frame = frame;
		}

		public void StopAnimatingFrame()
		{
			_temporaryAnimation = false;
			int frame = Frame;
			Frame = _temporaryFrame;
			_temporaryFrame = frame;
		}

		public void Update()
		{
			if (_temporaryAnimation)
			{
				_frameTimeLeft -= Globals.TotalSecondsElapsed;
				if (_frameTimeLeft <= 0) StopAnimatingFrame();
				return;

			}
			if (!_active) return;

			_frameTimeLeft -= Globals.TotalSecondsElapsed;
			if (_frameTimeLeft <= 0)
			{

				_frameTimeLeft += _frameTime;
				// resets _frame back to 0 if over _frames
				PlayedOnce = Frame + 1 >= _frames;
				Frame = (Frame + 1) % _frames;
			}
		}

		public void Draw(Vector2 pos, Vector2 scale, SpriteEffects spriteEffects, float rotation, Vector2 origin)
		{
			Globals.SpriteBatch.Draw(Textures[Frame], pos, SourceRectangles[Frame], Color.White, rotation, origin, scale, spriteEffects, 1);
		}

		private Rectangle FindPreciseRectangle(Color[] textureData, Rectangle frame, int textureWidth)
		{
			int maxLeft = frame.Right;
			int maxRight = frame.Left;
			int maxTop = frame.Bottom;
			int maxBottom = frame.Top;

			for (int y = frame.Top; y < frame.Bottom - 1; y++)
			{
				for (int x = frame.Left; x < frame.Right - 1; x++)
				{
					Color pixelColor = textureData[x + y * textureWidth];

					// If pixel is non-transparent
					if (pixelColor.A != 0) 
					{
						// if the pixel is more to the left than the previous one, etc.
						if (x < maxLeft) maxLeft = x;
						if (x > maxRight) maxRight = x;
						if (y < maxTop) maxTop = y;
						if (y > maxBottom) maxBottom = y;
					}
				}
			}

			return new Rectangle(maxLeft, maxTop, (maxRight - maxLeft) + 1, (maxBottom - maxTop) + 1);
		}
	}
}
