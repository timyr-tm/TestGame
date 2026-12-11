namespace TestGame.Api.Registry;

public sealed class RegistryType<T>(string name): IEquatable<RegistryType<T>> {
	private readonly string _name = name;

	public bool Equals(RegistryType<T>? other)
		=> ReferenceEquals(this, other)
		|| StringComparer.Ordinal.Equals(_name, other?._name);

	public override bool Equals(object? obj)
		=> Equals((RegistryType<T>?) obj);

	public override string ToString() => _name;

	public override int GetHashCode()
		=> _name.GetHashCode();

	public static implicit operator string(RegistryType<T> type)
		=> type.ToString();
}