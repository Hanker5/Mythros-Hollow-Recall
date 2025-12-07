public class SceneManager
{
    private Dictionary<string, Scene> _scenes;
    private Scene _currentScene;
    private string _currentSceneName;

    public SceneManager()
    {
        _scenes = new Dictionary<string, Scene>();
        _currentScene = null;
        _currentSceneName = null;
    }

    public void AddScene(string name, Scene scene)
    {
        _scenes[name] = scene;
    }

    public void ChangeScene(string name)
    {
        if (!_scenes.ContainsKey(name))
        {
            Console.WriteLine($"Warning: Scene '{name}' not found!");
            return;
        }

        // Unload the current scene if one is active
        if (_currentScene != null)
        {
            _currentScene.UnloadAssets();
        }

        _currentScene = _scenes[name];
        _currentSceneName = name;
    }

    public void Update()
    {
        if (_currentScene != null)
        {
            _currentScene.Update();
        }
    }

    public void HandleInput()
    {
        if (_currentScene != null)
        {
            _currentScene.HandleInput();
        }
    }

    public void Render()
    {
        if (_currentScene != null)
        {
            _currentScene.RenderScene();
        }
    }

    public Scene GetCurrentScene()
    {
        return _currentScene;
    }

    public string GetCurrentSceneName()
    {
        return _currentSceneName;
    }
}
