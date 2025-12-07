using Raylib_cs;

public abstract class Asset
{
    protected int _posX;
    protected int _posY;

    public Asset(int posX, int posY)
    {
        _posX = posX;
        _posY = posY;
    }

    public virtual void Update() { /*empty by default for static assets*/ }
    public abstract void Render();
    public virtual void UnLoad() { /*empty by default for assets without textures*/ }
}