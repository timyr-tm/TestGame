using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Godot;
using Serilog;

namespace TestGame.Game.Event;
using TestGame.Api.Event;

public sealed partial class EventBus: Node, IEventBus {
    // ReSharper disable once NullableWarningSuppressionIsUsed
    public static EventBus Instance { get; private set; } = null!;

	private static readonly ILogger Logger = Log.ForContext<EventBus>();
    
    private IReadOnlyDictionary<Type, IReadOnlyCollection<Func<Event, Task>>> ApiSubs
        => (IReadOnlyDictionary<Type, IReadOnlyCollection<Func<Event, Task>>>?) Assembly.Load("TestGame.Api")
            .GetType("TestGame.Api.Generated.EventSubs")
            ?.GetField("Subs")
            ?.GetValue(null)
            ?? ImmutableDictionary<Type, IReadOnlyCollection<Func<Event, Task>>>.Empty;

    private IReadOnlyDictionary<Type, IReadOnlyCollection<Func<Event, Task>>> GameSubs
        => (IReadOnlyDictionary<Type, IReadOnlyCollection<Func<Event, Task>>>?) Assembly.GetExecutingAssembly()
            .GetType("TestGame.Api.Generated.EventSubs")
            ?.GetField("Subs")
            ?.GetValue(null)
            ?? ImmutableDictionary<Type, IReadOnlyCollection<Func<Event, Task>>>.Empty;

    // ReSharper disable once NullableWarningSuppressionIsUsed
    private IReadOnlyDictionary<Type, IReadOnlyCollection<Func<Event, Task>>> _subs = null!;

    public override void _Ready() {
        Instance = this;
        Logger
            .ForContext(nameof(Instance), Instance)
            .Debug("Create instance");

        Dictionary<Type, Collection<Func<Event, Task>>> registries = new();
        foreach (KeyValuePair<Type, IReadOnlyCollection<Func<Event, Task>>> pair in ApiSubs.Concat(GameSubs)) {
            if (!registries.ContainsKey(pair.Key))
                registries[pair.Key] = new();
            foreach (Func<Event, Task> func in pair.Value)
                registries[pair.Key].Add(func);
        }

        _subs = registries.ToFrozenDictionary(
            pair => pair.Key,
            pair => (IReadOnlyCollection<Func<Event, Task>>) pair.Value.AsReadOnly()
        );
    }

    public Task Publish<T>(T @event) where T : Event {
        Collection<Task> tasks = new();
        for (Type? type = @event.GetType(); type != null && type.IsSubclassOf(typeof(Event)); type = type.BaseType) {
            if (!_subs.TryGetValue(type, out IReadOnlyCollection<Func<Event, Task>>? actions))
                continue;
            foreach (Func<Event, Task> action in actions)
                tasks.Add(action(@event));
        }
        return Task.WhenAll(tasks);
    }
}
