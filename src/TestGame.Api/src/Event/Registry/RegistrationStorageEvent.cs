using TestGame.Api.Registry;

namespace TestGame.Api.Event.Registry;

public abstract class RegistrationStorageEvent: Event {
    public abstract void Register<T>(RegistryType<T> type);
}