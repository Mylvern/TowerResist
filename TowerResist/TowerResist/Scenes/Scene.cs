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
        protected readonly GameManager _game;
        /// <summary>
        /// Defines if the game needs to switch scenes
        /// </summary>
        protected bool _switching;
        private bool quitting;
        protected ScenesEnum _switchingScene;
        public ScenesEnum SwitchingScene { get => _switchingScene; set => _switchingScene = value; }
        public bool Quitting { get => quitting; protected set => quitting = value; }

        public bool SwitchedScreenState = false;

        /// <summary>
        /// Initializing the GameManager variable
        /// </summary>
        /// <param name="game"></param>
        public Scene(GameManager game)
        {
            _game = game;
            LoadContent();
        }

        protected abstract void LoadContent();
        public abstract void Draw();

        public abstract void Update();

        public abstract void Activate();

        public bool SwitchingScenes() => _switching;
    }
}
