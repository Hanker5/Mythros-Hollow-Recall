using Raylib_cs;
public class Text : Asset
{
    private string _text;
    private int _fontSize;
    private Rectangle _bounds;

    public Text (int posX, int posY, int width, int height, string text, int fontSize) : base(posX,posY)
    {
        _text = text;
        _fontSize = fontSize;
        _bounds = new Rectangle(posX, posY, width, height);
    }
    public override void Render()
    {
        Raylib.DrawText(_text, (int)_bounds.X + 10, (int)_bounds.Y + 10, _fontSize, Color.White);
    }
    public void SetText(string newText)
    {
        _text = newText;
    }
}