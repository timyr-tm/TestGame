using TestGame.Api.Event;
using TestGame.Api.Event.Registry;
using TestGame.Api.Client.Render.Canvas;

namespace TestGame.Api.Registry;

public static class RegistryTypes {
	public static readonly RegistryType<CanvasLayer> RenderLayer = new("layer");

    [EventHandler]
    public static async Task OnRegistrationStorages(RegistrationStorageEvent @event) {
        @event.Register(RenderLayer);
    }
}
