using TestGame.Api.Registry;

namespace TestGame.Api.Event.Registry;

public sealed class RegistrationEvent(IDictionary<object, IDictionary<RegistryPath, object>> storage): Event {
	public TK Register<T, TK>(RegistryType<T> type, RegistryPath path, TK value) where TK: notnull, T {
		if (!storage.ContainsKey(type))
			storage[type] = new Dictionary<RegistryPath, object>();
		if (storage[type].ContainsKey(path))
			throw new();
		storage[type][path] = value;
		return (TK) storage[type][path];
	}
}