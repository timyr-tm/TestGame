using System.Numerics;

namespace TestGame.Api.Math.Vectors;

public readonly record struct Vector3I(int X, int Y, int Z):
	IVector<Vector3I, int>,
	IAdditionOperators<Vector3I, int, Vector3I>,
	ISubtractionOperators<Vector3I, int, Vector3I>,
	IMultiplyOperators<Vector3I, int, Vector3I>,
	IDivisionOperators<Vector3I, int, Vector3I>
{
	public static Vector3I MaxValue => new(int.MaxValue, int.MaxValue, int.MaxValue);
	public static Vector3I MinValue => new(int.MinValue, int.MinValue, int.MinValue);

    public float LengthSquared
        => (float) X * X + (float) Y * Y + (float) Z * Z;

    public float Length => float.Sqrt(LengthSquared);

	public int this[int index] => index switch {
		0 => X,
		1 => Y,
		2 => Z,
        var _ => throw new ArgumentOutOfRangeException(
            nameof(index), index,
            $"Invalid vector component index. Expected range: [0, 2], but got {index}."
        )
	};

	public int this[char name] => name switch {
		'x' => X,
		'y' => Y,
		'z' => Z,
        var _ => throw new ArgumentException(
            $"Invalid vector component name. Expected 'x', 'y' or 'z', but got '{name}'.",
            nameof(name)
        )
	};

	public int CompareTo(Vector3I other) {
		int xCompare = X.CompareTo(other.X);
		if (xCompare != 0)
			return xCompare;
	
		int yCompare = Y.CompareTo(other.Y);
		return yCompare != 0
			? yCompare
			: Z.CompareTo(other.Z);
	}

	public static Vector3I Abs(Vector3I value) => new(
		int.Abs(value.X),
		int.Abs(value.Y),
		int.Abs(value.Z)
	);

	public static Vector3I Min(Vector3I first, Vector3I second) => new(
        int.Min(first.X, second.X),
        int.Min(first.Y, second.Y),
        int.Min(first.Z, second.Z)
    );

	public static Vector3I Max(Vector3I first, Vector3I second)  => new(
        int.Max(first.X, second.X),
        int.Max(first.Y, second.Y),
        int.Max(first.Z, second.Z)
    );

	public static Vector3I Clamp(Vector3I value, Vector3I min, Vector3I max) => new(
		int.Clamp(value.X, min.X, max.X),
		int.Clamp(value.Y, min.Y, max.Y),
		int.Clamp(value.Z, min.Z, max.Z)
	);

	public static Vector3I Clamp(Vector3I value, int min, int max) => new(
		int.Clamp(value.X, min, max),
		int.Clamp(value.Y, min, max),
		int.Clamp(value.Z, min, max)
	);

	public bool Equals(Vector3I other)
		=> X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);

	public override int GetHashCode() => HashCode.Combine(X, Y, Z);

	public override string ToString() => $"Vector3I({X}, {Y}, {Z})";
	
	public string ToString(string? format, IFormatProvider? provider)
		=> $"Vector3I({X.ToString(format, provider)}, {Y.ToString(format, provider)}, {Z.ToString(format, provider)})";

	public static Vector3I operator +(Vector3I self) => self;

	public static Vector3I operator -(Vector3I self) => new(
		-self.X, -self.Y, -self.Z
	);

	public static Vector3I operator ++(Vector3I self) => new(
		self.X + 1, self.Y + 1, self.Z + 1
	);

	public static Vector3I operator --(Vector3I self) => new(
		self.X - 1, self.Y - 1, self.Z - 1
	);
	
	public static Vector3I operator +(Vector3I self, Vector3I other) => new(
		self.X + other.X,
		self.Y + other.Y,
		self.Z + other.Z
	);

	public static Vector3I operator +(Vector3I self, int other) => new(
		self.X + other,
		self.Y + other,
		self.Z + other
	);

	public static Vector3I operator -(Vector3I self, Vector3I other) => new(
		self.X - other.X,
		self.Y - other.Y,
		self.Z - other.Z
	);

	public static Vector3I operator -(Vector3I self, int right) => new(
		self.X - right,
		self.Y - right,
		self.Z - right
	);

	public static Vector3I operator *(Vector3I self, Vector3I other) => new(
		self.X * other.X,
		self.Y * other.Y,
		self.Z * other.Z
	);

	public static Vector3I operator *(Vector3I self, int other) => new(
		self.X * other,
		self.Y * other,
		self.Z * other
	);

	public static Vector3I operator /(Vector3I self, Vector3I other) => new(
		self.X / other.X,
		self.Y / other.Y,
		self.Z / other.Z
	);

	public static Vector3I operator /(Vector3I self, int other) => new(
		self.X / other,
		self.Y / other,
		self.Z / other
	);

	public static Vector3I operator %(Vector3I self, Vector3I other) => new(
		self.X % other.X, self.Y % other.Y, self.Z % other.Z
	);

	public static bool operator >(Vector3I self, Vector3I other)
        => self.X > other.X && self.Y > other.Y && self.Z > other.Z;

	public static bool operator >=(Vector3I self, Vector3I other)
        => self.X >= other.X && self.Y >= other.Y && self.Z >= other.Z;

	public static bool operator <(Vector3I self, Vector3I other)
        => self.X < other.X && self.Y < other.Y && self.Z < other.Z;

	public static bool operator <=(Vector3I self, Vector3I other)
        => self.X <= other.X && self.Y <= other.Y && self.Z <= other.Z;
	
	public static implicit operator Vector3I((int X, int Y, int Z) other)
		=> new(other.X, other.Y, other.Z);

	public static explicit operator ValueTuple<int, int, int>(Vector3I self)
		=> new(self.X, self.Y, self.Z);
}
