namespace TowerResist.Managers
{
    /// <summary>
    /// File name: GameManager.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Called from Game1.cs <br></br>
    /// Calls SceneManager
    /// </summary>
    public class GameManager
    {
        private readonly SceneManager _sceneManager;

        public bool Quitting { get; private set; } = false;

        public GameManager()
        {
            _sceneManager = new(this);
        }
        /// <summary>
        /// Tracks the quitting state. <br></br>
        /// Calls the child method Update.
        /// </summary>
        public void Update()
        {
            _sceneManager.Update();
            Quitting = _sceneManager.Quitting;
        }

        /// <summary>
        /// Calls the child method Draw
        /// </summary>
        public void Draw()
        {
            _sceneManager.Draw();
        }
    }
}
