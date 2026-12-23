using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace TestGame.Api.Math;

/// <summary>Represents a color in the RGBA color model.</summary>
/// <param name="r">The red component of the color.</param>
/// <param name="g">The green component of the color.</param>
/// <param name="b">The blue component of the color.</param>
/// <param name="a">The alpha component of the color.</param>
/// <remarks>The <paramref name="a"/> parameter defaults to <see cref="byte.MaxValue"/>.</remarks>
public readonly struct Color(byte r, byte g, byte b, byte a = byte.MaxValue): IEquatable<Color>, IEqualityOperators<Color, Color, bool> {
    /// <summary>The red component of the color.</summary>
    public readonly byte R = r;
    
    /// <summary>The green component of the color.</summary>
    public readonly byte G = g;
    
    /// <summary>The blue component of the color.</summary>
    public readonly byte B = b;
    
    /// <summary>The alpha component of the color.</summary>
    public readonly byte A = a;
    
    public bool Equals(Color other)
        => R == other.R
        && G == other.G
        && B == other.B
        && A == other.A;

    public override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Color color && Equals(color);

    public override int GetHashCode() 
        => HashCode.Combine(R, G, B, A);

    /// <summary>Returns a string representation of this color.</summary>
    /// <returns>A string in the format <c>Color(R, G, B, A)</c>.</returns>
    public override string ToString()
        => $"Color({R}, {G}, {B}, {A})";

    public static bool operator == (Color left, Color right)
        => left.Equals(right);

    public static bool operator != (Color left, Color right)
        => !left.Equals(right);

    /// <summary>
    ///     Implicitly converts a <see cref="Color"/> to a <see cref="uint"/>.
    /// </summary>
    /// <param name="color">The <see cref="Color"/> to convert.</param>
    /// <returns>
    ///     A <see cref="uint"/> consisting of color components in RGBA order (<c>0xRRGGBBAA</c>).
    /// </returns>
    public static implicit operator uint(Color color)
        => (uint) color.R << 24
         | (uint) color.G << 16
         | (uint) color.B << 8
         | color.A;

    /// <summary>
    ///     Implicitly converts a <see cref="uint"/> to a <see cref="Color"/>.
    /// </summary>
    /// <param name="num">The <see cref="uint"/> to convert.</param>
    /// <returns>
    ///     <see cref="Color"/>, consisting of components obtained by splitting a <see cref="uint"/> value into 4 <see cref="byte"/>'s.
    /// </returns>
    public static implicit operator Color(uint num) => new(
        (byte) (num >> 24),
        (byte) (num >> 16),
        (byte) (num >> 8),
        (byte) num
    );
    
    /// <summary>
    ///     Explicitly converts a <see cref="Color"/> to a <see cref="ValueTuple{byte, byte, byte}"/>.
    /// </summary>
    /// <param name="color">The <see cref="Color"/> to convert. </param>
    /// <returns>
    ///     <see cref="ValueTuple{byte, byte, byte}"/>, consisting of components in RGB order (<c>(R, G, B)</c>).
    /// </returns>
    /// <remarks>The alpha component is discarded.</remarks>
    public static explicit operator ValueTuple<byte, byte, byte>(Color color)
        => (color.R, color.G, color.B);
    
    /// <summary>
    ///     Explicitly converts a <see cref="ValueTuple{byte, byte, byte}"/> to a <see cref="Color"/>.
    /// </summary>
    /// <param name="tuple">The <see cref="ValueTuple{byte, byte, byte}"/> to convert.</param>
    /// <returns>
    ///     <see cref="Color"/>, consisting of <see cref="ValueTuple{byte, byte, byte}"/> components. 
    /// </returns>
    /// <remarks>The alpha component defaults to <see cref="byte.MaxValue"/>.</remarks>
    public static explicit operator Color(ValueTuple<byte, byte, byte> tuple)
        => new(tuple.Item1, tuple.Item2, tuple.Item3);

    /// <summary>
    ///     Explicitly converts a <see cref="Color"/> to a <see cref="ValueTuple{byte, byte, byte, byte}"/>.
    /// </summary>
    /// <param name="color">
    ///     The <see cref="Color"/> to convert.
    /// </param>
    /// <returns>
    ///     <see cref="ValueTuple{byte, byte, byte, byte}"/>, consisting of components in RGBA order (<c>(R, G, B, A)</c>).
    /// </returns>
    public static explicit operator ValueTuple<byte, byte, byte, byte>(Color color)
        => (color.R, color.G, color.B, color.A);
    
    /// <summary>
    ///     Explicitly converts a <see cref="ValueTuple{byte, byte, byte, byte}"/> to a <see cref="Color"/>.
    /// </summary>
    /// <param name="tuple">
    ///     The <see cref="ValueTuple{byte, byte, byte, byte}"/> to convert.
    /// </param>
    /// <returns>
    ///     <see cref="Color"/>, consisting of <see cref="ValueTuple{byte, byte, byte, byte}"/> components.
    /// </returns>
    public static explicit operator Color(ValueTuple<byte, byte, byte, byte> tuple)
        => new(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
}