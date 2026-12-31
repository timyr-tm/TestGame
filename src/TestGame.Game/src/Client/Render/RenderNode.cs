using System.Collections.Generic;
using Godot;
using Serilog;
using TestGame.Api.Registry;
using TestGame.Game.Registry;
using CanvasLayer = TestGame.Api.Client.Render.Canvas.CanvasLayer;

namespace TestGame.Game.Client.Render;

public sealed partial class RenderNode: Node {
    // ReSharper disable once NullableWarningSuppressionIsUsed
    public static RenderNode Instance { get; private set; } = null!;
    
    private static readonly ILogger Logger = Log.ForContext<RenderNode>();

    private Rid Canvas
        => GetTree().Root.World2D.Canvas;

    // ReSharper disable once NullableWarningSuppressionIsUsed
    private IReadOnlyDictionary<RegistryPath, CanvasLayerNode> _layers = null!;
    
    public override void _Ready() {
        Instance = this;
        Logger
            .ForContext(nameof(Canvas), Canvas.Id.ToString("X"))
            .Debug("RenderNode ready");

        IReadOnlyDictionary<RegistryPath, CanvasLayer>? registries = Registrations.Instance.GetRegistrations(RegistryTypes.RenderLayer);
        if (registries is null)
            return;

        Dictionary<RegistryPath, CanvasLayerNode> layers = new();
        foreach ((RegistryPath path, CanvasLayer layer) in registries) {
            CanvasLayerNode node = new(Canvas, layer) {
                Name = $"{nameof(CanvasLayerNode)}({path})"
            };
            layers[path] = node;
            AddChild(node);
        }
        _layers = layers.AsReadOnly();
    }
}
