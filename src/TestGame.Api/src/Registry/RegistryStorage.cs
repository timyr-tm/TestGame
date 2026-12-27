using System.Collections.Frozen;

namespace TestGame.Api.Registry;

public sealed class RegistryStorage<T>(RegistryType<T> type, string @namespace) where T: class {
    public readonly RegistryType<T> Type = type;

    private IDictionary<RegistryPath, Func<T>> _factories = new Dictionary<RegistryPath, Func<T>>();

    private IReadOnlyDictionary<RegistryPath, T>? _register = null;

    public bool IsRegistered
        => _register is not null;

    public Registration<TK> Register<TK>(string name, Func<RegistryPath, TK> factory) where TK: class, T {
        RegistryPath path = new(@namespace, Type.ToString(), name);
        _factories[path] = () => factory(path);
        return new(path, () => (TK?) _register?.GetValueOrDefault(path));
    }

    public Registration<TK> Register<TK>(string name, Func<TK> factory) where TK: class, T
        => Register(name, _ => factory());

    internal IReadOnlyDictionary<RegistryPath, Func<T>> Register(IReadOnlyDictionary<RegistryPath, T> register) {
        _register = register;
        _factories = _factories.ToFrozenDictionary();
        return (IReadOnlyDictionary<RegistryPath, Func<T>>) _factories;
    }
}