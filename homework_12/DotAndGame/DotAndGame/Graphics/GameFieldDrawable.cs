using DotAndGame.Shared;
using Microsoft.Maui.Graphics;

public class GameFieldDrawable : IDrawable
{
    public List<GamePoint> Points { get; } = new();

    public void Draw(
        ICanvas canvas,
        RectF dirtyRect)
    {
        canvas.FillColor = Colors.White;

        canvas.FillRectangle(dirtyRect);


        foreach (GamePoint point in Points)
        {
            float x = point.X * dirtyRect.Width;
            float y = point.Y * dirtyRect.Height;

            canvas.FillColor = ParsePointColor(point.Color);
            canvas.FillCircle(x, y, 5);
        }
    }

    private static Color ParsePointColor(string? hexColor)
    {
        if (string.IsNullOrWhiteSpace(hexColor))
        {
            return Colors.Black;
        }

        try
        {
            return Color.FromArgb(hexColor);
        }
        catch
        {
            return Colors.Black;
        }
    }
}