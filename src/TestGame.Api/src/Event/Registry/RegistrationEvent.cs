using TestGame.Api.Registry;

namespace TestGame.Api.Event.Registry;

public abstract class RegistrationEvent: Event {
    protected abstract IDictionary<string, object> Registers { get; }

    public void Register<T>(RegistryStorage<T> storage) where T: class => Register(
        storage.Type,
        storage.Register(
            (IReadOnlyDictionary<RegistryPath, T>) Registers[storage.Type.ToString()]
        )
    );

    protected abstract void Register<T>(RegistryType<T> type, IReadOnlyDictionary<RegistryPath, Func<T>> factories);
}