public class Scene
{
    private List<Asset> _assets;
    private string _clickedButtonId;

    public Scene(List<Asset> assets)
    {
        _assets = assets;
        _clickedButtonId = null;
    }

    public void Update()
    {
        foreach (Asset asset in _assets)
        {
            asset.Update();
        }
    }

    public void HandleInput()
    {
        _clickedButtonId = null;

        foreach (Asset asset in _assets)
        {
            if (asset is Button button && button.IsClicked())
            {
                _clickedButtonId = button.GetId();
                break;
            }
        }
    }

    public void RenderScene()
    {
        foreach (Asset asset in _assets)
        {
            asset.Render();
        }
    }

    public void UnloadAssets()
    {
        foreach (Asset asset in _assets)
        {
            asset.UnLoad();
        }
    }

    public string GetClickedButtonId()
    {
        return _clickedButtonId;
    }

    public bool WasButtonClicked(string buttonId)
    {
        return _clickedButtonId == buttonId;
    }
}