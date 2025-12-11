using System.Numerics;
using Raylib_cs;
public class Button : Asset
{
    private Rectangle _bounds;
    private string _id;
    private string _text;

    public Button(int posX, int posY, int width, int height, string text, string id) : base (posX,posY)
    {
        _bounds = new Rectangle(posX, posY, width, height);
        _text = text;
        _id = id;
    }
    public override void Render()
    {
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHover = Raylib.CheckCollisionPointRec(mousePos, _bounds);

        Color baseColor = isHover ? Color.DarkGreen : Color.Green;
        Raylib.DrawRectangleRec(_bounds, baseColor);
        Raylib.DrawText(_text, (int)_bounds.X + 10, (int)_bounds.Y + 10, 20, Color.White);
    }
    public bool IsClicked()
    {
        Vector2 mousePos = Raylib.GetMousePosition();
        bool isHover = Raylib.CheckCollisionPointRec(mousePos, _bounds);
        return isHover && Raylib.IsMouseButtonPressed(MouseButton.Left);
    }
    public void SetText(string newText)
    {
        _text = newText;
    }
    public string GetId()
    {
        return _id;
    }
}
