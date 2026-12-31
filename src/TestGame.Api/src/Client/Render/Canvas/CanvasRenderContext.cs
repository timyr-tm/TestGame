using TestGame.Api.Math;
using TestGame.Api.Math.Vectors;

namespace TestGame.Api.Client.Render.Canvas;

public abstract class CanvasRenderContext {
    public void DrawItem(ICanvasItem item) => item.Draw(this);
    
    public abstract void DrawLine(Vector2F from, Vector2F to, Color color, float width = -1);
}
