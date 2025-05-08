using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TowerResist;
using TowerResist.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TowerResist.Scenes
{
    /// <summary>
    /// File name: Scene.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Abstract class, inherited by all the different scenes.
    /// Contains all the necessary methods like Update, Draw, etc.
    /// </summary>
    public abstract class Scene
    {
		/// <summary>
		/// Defines if the game needs to switch scenes
		/// </summary>
		private bool _switching;
		private bool _quitting;
        protected ScenesEnum _switchingScene;
        public ScenesEnum SwitchingScene { get => _switchingScene; set => _switchingScene = value; }
        public bool Quitting { get => _quitting; protected set => _quitting = value; }
		public bool Switching { get => _switching; set => _switching = value; }


		/// <summary>
		/// Calls LoadContent
		/// </summary>
		public Scene()
        {
            LoadContent();
        }

        protected abstract void LoadContent();
        public abstract void Draw();

        public abstract void Update();

        public abstract void Activate();

    }
}
