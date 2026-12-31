using TestGame.Api.Event;
using TestGame.Api.Event.Registry;
using TestGame.Api.Registry;

namespace TestGame.Api.Client.Render.Canvas;

public static class CanvasLayers {
    public static readonly RegistryStorage<CanvasLayer> CanvasLayersStorage = new(RegistryTypes.RenderLayer, "main");
    
    public static Registration<CanvasLayer> DebugLayer = CanvasLayersStorage.Register("debug", () => new CanvasLayer( 1));
    
    [EventHandler]
    public static async Task OnCanvasLayerRegistrations(RegistrationEvent @event) {
        @event.Register(CanvasLayersStorage);
    }
}
