namespace TestGame.Api.Client.Render.Canvas;

public class CanvasLayer(int zIndex) {
	public readonly int ZIndex = zIndex;

    public virtual bool IsDraw => true;

    public virtual void OnDraw() { }
}
