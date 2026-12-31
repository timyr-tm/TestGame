using Godot;
using TestGame.Api.Math.Vectors;
using TestGame.Api.Client.Render.Canvas;
using TestGame.Game.Math;
using Color = TestGame.Api.Math.Color;

namespace TestGame.Game.Client.Render;

using CanvasLayer = Api.Client.Render.Canvas.CanvasLayer;

public sealed partial class CanvasLayerNode(Rid canvas, CanvasLayer layer): Node {
    public readonly CanvasLayer Layer = layer;
    
    [Export]
    public Rid CanvasItem { get; private set; }

    public override void _Ready() {
        CanvasItem = RenderingServer.CanvasItemCreate();
        RenderingServer.CanvasItemSetTransform(
            CanvasItem,
            Transform2D.Identity
        );
        RenderingServer.CanvasItemSetZIndex(CanvasItem, Layer.ZIndex);
        RenderingServer.CanvasItemSetParent(CanvasItem, canvas);
    }

    public override void _Process(double delta) {
        RenderingServer.CanvasItemClear(CanvasItem);
        ThemeDB.FallbackFont.DrawString(CanvasItem, new(0, ThemeDB.FallbackFont.GetAscent()), "test", fontSize: 16);
    }

    public override void _ExitTree() {
        RenderingServer.FreeRid(CanvasItem);
    }
    
    public sealed class CanvasLayerRenderContext(Rid item): CanvasRenderContext {
        public override void DrawLine(Vector2F from, Vector2F to, Color color, float width = -1)
            => RenderingServer.CanvasItemAddLine(item, from.ToVector(), to.ToVector(), color.ToColor(), width);
    }
}
