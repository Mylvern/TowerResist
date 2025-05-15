using TowerResist.Scenes;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
namespace TowerResist.Managers
{
    /// <summary>
    /// File name: SceneManager.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Called by GameManager.cs <br></br>
    /// Manages the different scenes
    /// </summary>
    public class SceneManager
    {
        public ScenesEnum ActiveScene { get; private set; }
        private readonly Dictionary<ScenesEnum, Scene> _scenes = new() { };
        public bool IsQuitting { get; private set; } = false;

        /// <summary>
        /// Initializes the scenes and activates the Menu scene
        /// </summary>
        public SceneManager()
        {
            _scenes.Add(ScenesEnum.MenuScene, new MenuScene());
            _scenes.Add(ScenesEnum.GameScene, new GameScene());
			_scenes.Add(ScenesEnum.GameOverScene, new GameOverScene());
            ActiveScene = ScenesEnum.MenuScene;
            _scenes[ActiveScene].Activate();
        }

        public void SwitchScene(ScenesEnum scene)
        {
            ActiveScene = scene;
            _scenes[ActiveScene].Activate();
        }

        public void Update()
        {
            _scenes[ActiveScene].Update();
            if (_scenes[ActiveScene].NeedsToSwitch)
            {
                SwitchScene(_scenes[ActiveScene].SceneToSwitch);
            }

            IsQuitting = _scenes[ActiveScene].IsQuitting;
        }
        /// <summary>
        /// Clears the screen and draws the current scene
        /// </summary>
        public void Draw()
        {
            Globals.GraphicsDevice.Clear(Color.Black);

            Globals.SpriteBatch.Begin();
            _scenes[ActiveScene].Draw();
            Globals.SpriteBatch.End();
        }
        
    }
}
