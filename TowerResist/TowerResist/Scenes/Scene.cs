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
		private bool _needsToSwitch;
		private bool _isQuitting;
        protected ScenesEnum _sceneToSwitch;
        public ScenesEnum SceneToSwitch { get => _sceneToSwitch; set => _sceneToSwitch = value; }
        public bool IsQuitting { get => _isQuitting; protected set => _isQuitting = value; }
		public bool NeedsToSwitch { get => _needsToSwitch; set => _needsToSwitch = value; }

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
