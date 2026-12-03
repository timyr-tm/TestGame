using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.RegularExpressions;

namespace TestGame.Api.Registry;

public sealed partial class RegistryPath:
    IEquatable<RegistryPath>,
    IParsable<RegistryPath>,
    IEqualityOperators<RegistryPath, RegistryPath, bool>,
    IDivisionOperators<RegistryPath, string, RegistryPath>,
    IDivisionOperators<RegistryPath, IEnumerable<string>, RegistryPath>
{
    [GeneratedRegex(@"^(?:/?([\S-[/:]]+)/?)+$", RegexOptions.Singleline)]
    private static partial Regex PathItemsMatch { get; }
	
	[GeneratedRegex(@"^[\S-[/:]]+$", RegexOptions.Singleline)]
	private static partial Regex PathNamespaceMatch { get; }

	[GeneratedRegex(@"^(?'Namespace'\S+):(?'Items'\S+)$", RegexOptions.Singleline)]
	private static partial Regex FullPathMatch { get; }
	
	public readonly string Namespace;
	public readonly IImmutableList<string> Items;

    private RegistryPath(string @namespace, IImmutableList<string> items) {
		Namespace = @namespace;
		Items = items;
	}

	public RegistryPath(string @namespace, params IEnumerable<string> items) {
		if (!PathNamespaceMatch.IsMatch(@namespace))
			throw new ArgumentException("Namespace has an invalid format.", nameof(@namespace));

		Namespace = @namespace;
		Items = ParseItems(items)
			?? throw new ArgumentException("One or more path elements have an invalid format.", nameof(items));
	}

	private static ImmutableList<string>? ParseItems(IEnumerable<string> items) {
		ImmutableList<string>.Builder builder = ImmutableList.CreateBuilder<string>();
		foreach (string item in items) {
			Match match = PathItemsMatch.Match(item);
			if (!match.Success)
				return null;
			builder.AddRange(
				match.Groups[1].Captures
					.Select(capture => capture.Value)
			);
		}
		return builder.Count != 0
			? builder.ToImmutable()
			: null;
	}

	private static ImmutableList<string>? ParseItems(string items) {
		Match match = PathItemsMatch.Match(items);
		if (!match.Success)
			return null;
		return match.Groups[1].Captures
			.Select(capture => capture.Value)
			.ToImmutableList();
	}

	public static RegistryPath Parse(string str, IFormatProvider? provider) {
		Match match = FullPathMatch.Match(str);
		if (!match.Success)
			throw new FormatException("String has an invalid structure.");
		
		string @namespace = match.Groups["Namespace"].Value;
		if (!PathNamespaceMatch.IsMatch(@namespace))
			throw new FormatException("Namespace has an invalid format.");

		IImmutableList<string> items = ParseItems(match.Groups["Items"].Value)
			?? throw new FormatException("One or more path elements have an invalid format.");
		
		return new(@namespace, items);
	}

    public static bool TryParse([NotNullWhen(true)] string? str, IFormatProvider? provider, [MaybeNullWhen(false)] out RegistryPath result) {
		result = null;
		
		if (str is null)
			return false;
		
		Match match = FullPathMatch.Match(str);
		if (!match.Success)
			return false;
		
		string @namespace = match.Groups["Namespace"].Value;
		if (!PathNamespaceMatch.IsMatch(@namespace))
			return false;
		
		IImmutableList<string>? items = ParseItems(match.Groups["Items"].Value);
		if (items is null)
			return false;
		
		result = new(@namespace, items);
		return true;
	}

    public override string ToString()
        => string.Concat(Namespace, ':', string.Join('/', Items));

    public bool Equals(RegistryPath? other)
        => other is not null
            && StringComparer.Ordinal.Equals(Namespace, other.Namespace)
            && Items.SequenceEqual(other.Items, StringComparer.Ordinal);

    public override bool Equals(object? obj)
        =>obj is RegistryPath other && Equals(other);

    public override int GetHashCode() {
        HashCode hashCode = new();
        hashCode.Add(Namespace, StringComparer.Ordinal);
        foreach (string item in Items)
            hashCode.Add(item, StringComparer.Ordinal);
        return hashCode.ToHashCode();
    }

    public static bool operator ==(RegistryPath? self, RegistryPath? other)
        => ReferenceEquals(self, other) || self is not null && self.Equals(other);

    public static bool operator !=(RegistryPath? self, RegistryPath? other)
        => !(self == other);

    public static RegistryPath operator /(RegistryPath self, string items) => new(
		self.Namespace, self.Items.AddRange(
			ParseItems(items) ?? throw new ArgumentException("One or more path elements have an invalid format.", nameof(items))
		)
	);

    public static RegistryPath operator /(RegistryPath self, IEnumerable<string> items) => new(
		self.Namespace, self.Items.AddRange(
			ParseItems(items) ?? throw new ArgumentException("One or more path elements have an invalid format.", nameof(items))
		)
	);

	public static implicit operator string(RegistryPath self) => self.ToString();
}
