namespace TestGame.Api.Registry;

public sealed class Registration<TK>(RegistryPath path, Func<TK?> getter): IEquatable<Registration<TK>> where TK: class {
    public readonly RegistryPath Path = path;

    public TK? Value => getter();

    public bool Equals(Registration<TK>? other)
        => ReferenceEquals(this, other)
        || Path.Equals(other?.Path);

    public override bool Equals(object? obj)
        => Equals((Registration<TK>?) obj);

    public override int GetHashCode() => HashCode.Combine(
        Path.GetHashCode(),
        typeof(TK).GetHashCode()
    );

    public override string ToString()
        => $"Registration<{typeof(TK).Name}>(\"{Path}\")";
}