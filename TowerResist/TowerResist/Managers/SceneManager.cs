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
        private readonly GameManager _gameManager;
        public bool Quitting { get; private set; } = false;

        /// <summary>
        /// Initializes the scenes and activates the Menu scene
        /// </summary>
        /// <param name="gameManager"></param>
        public SceneManager(GameManager gameManager)
        {
            _scenes.Add(ScenesEnum.MenuScene, new MenuScene(gameManager));
            _scenes.Add(ScenesEnum.GameScene, new GameScene(gameManager));
            _gameManager = gameManager;
            ActiveScene = ScenesEnum.MenuScene;
            _scenes[ActiveScene].Activate();
        }

        /// <summary>
        /// Switches scene with the scene given
        /// </summary>
        /// <param name="scene">Scene to switch to</param>
        public void SwitchScene(ScenesEnum scene)
        {
            ScenesEnum lastScene = ActiveScene;
            ActiveScene = scene;
            _scenes[ActiveScene].Activate();
        }

        /// <summary>
        /// Updates the current scene and verifies if the scene needs to be switched
        /// </summary>
        public void Update()
        {
            _scenes[ActiveScene].Update();
            if (_scenes[ActiveScene].SwitchingScenes())
            {
                SwitchScene(_scenes[ActiveScene].SwitchingScene);
            }

            Quitting = _scenes[ActiveScene].Quitting;
        }
        /// <summary>
        /// Draws the current scene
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
