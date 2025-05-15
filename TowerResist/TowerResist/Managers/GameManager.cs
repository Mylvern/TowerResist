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

        public bool IsQuitting { get; private set; } = false;

        public GameManager()
        {
            _sceneManager = new();
        }

        public void Update()
        {
            _sceneManager.Update();
            IsQuitting = _sceneManager.IsQuitting;
        }

        public void Draw()
        {
            _sceneManager.Draw();
        }
    }
}
