using System;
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
	private IReadOnlyDictionary<string, object> _registries = null!;

	public override void _Ready() {
		Instance = this;
        
        Dictionary<string, object> registries = new();
        
        Logger.Information("Registration storages...");
        EventBus.Instance.Publish(
            new RegistrationStorageEventImpl(registries)
        );
        
        Logger.Information("Registration...");
        EventBus.Instance.Publish(
            new RegistrationEventImp(registries)
        );

        _registries = registries.ToFrozenDictionary();
    }

    public IReadOnlyDictionary<RegistryPath, T>? GetRegistrations<T>(RegistryType<T> type) {
        if (!_registries.TryGetValue(type.ToString(), out object? value))
            return null;
        return (IReadOnlyDictionary<RegistryPath, T>?) value;
    }
    
    private class RegistrationStorageEventImpl(Dictionary<string, object> dictionary): RegistrationStorageEvent {
        public override void Register<T>(RegistryType<T> type) {
            dictionary[type.ToString()] = new Dictionary<RegistryPath, T>();
            Logger.Debug("Registered storage: {Storage}", type.ToString());
        }
    }
    
    private class RegistrationEventImp(IDictionary<string, object> registries): RegistrationEvent {
        protected override IDictionary<string, object> Registers => registries;
        
        protected override void Register<T>(RegistryType<T> type, IReadOnlyDictionary<RegistryPath, Func<T>> factories) {
            IDictionary<RegistryPath, T> r = (IDictionary<RegistryPath, T>) Registers[type.ToString()];
            foreach ((RegistryPath path, Func<T> factory) in factories) {
                r[path] = factory();
                Logger.Debug("Registration: {Path}", path);
            }
        }
    }
}