using System.Collections.Frozen;
using System.Collections.Generic;

using Godot;

using Serilog;

using TestGame.Api.Event.Registry;
using TestGame.Api.Registry;
using TestGame.Game.Event;

namespace TestGame.Game.Registry;

public sealed partial class Registrations: Node {
	// ReSharper disable once NullableWarningSuppressionIsUsed
	public static Registrations Instance { get; private set; } = null!;

	private static readonly ILogger Logger = Log.ForContext<Registrations>();

	// ReSharper disable once NullableWarningSuppressionIsUsed
	private IReadOnlyDictionary<object, IReadOnlyDictionary<RegistryPath, object>> _registries = null!;

	public override void _Ready() {
		Logger.Debug("Ready");
		Instance = this;
		
		Logger.Information("Start registries...");
		
		IDictionary<object, IDictionary<RegistryPath, object>> storage = new Dictionary<object, IDictionary<RegistryPath, object>>();
		EventBus.Instance.Publish(new RegistrationEvent(storage));
		
		Logger.Information("Freeze registries");
		_registries = storage.ToFrozenDictionary(
			pair => pair.Key,
			pair => (IReadOnlyDictionary<RegistryPath, object>) pair.Value.ToFrozenDictionary()
		);

		#if DEBUG
		foreach ((object type, IReadOnlyDictionary<RegistryPath, object> registries) in _registries) {
			foreach ((RegistryPath path, object value) in registries)
				Logger.Debug("{Type} / {Path} = {Value}", type,  path, value);
		}
		#endif
	}

	public IReadOnlyDictionary<RegistryPath, T>? GetRegistry<T>(RegistryType<T> type)
		=> (IReadOnlyDictionary<RegistryPath, T>?) _registries.GetValueOrDefault(type);

	public TK? GetRegistry<T, TK>(RegistryType<T> type, RegistryPath path) where TK: class, T {
		if (!_registries.TryGetValue(type, out IReadOnlyDictionary<RegistryPath, object>? value))
			return null;
		return (TK?) value.GetValueOrDefault(path);
	}
}