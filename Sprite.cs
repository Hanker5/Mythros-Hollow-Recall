using System.Numerics;
using Raylib_cs;
public class Sprite : Asset
{
    private Texture2D _texture;
    private float _scale;
    public Sprite(int posX, int posY, float scale, string image) : base(posX, posY)
    {
        _texture = Raylib.LoadTexture(image);
        _scale = scale;
    }
    public override void Render()
    {
        Raylib.DrawTextureEx(_texture, new Vector2(_posX,_posY), 0f, _scale, Color.White);
    }
    public override void UnLoad()
    {
        Raylib.UnloadTexture(_texture);
    }
}