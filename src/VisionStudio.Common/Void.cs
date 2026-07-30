namespace VisionStudio.Common;

/// <summary>
/// Unkown 值，表示无任何意义。
/// </summary>
[Serializable]
public readonly struct Void : IEquatable<Void>
{
    public bool Equals(Void other) => true;

    public override bool Equals(object? obj) => obj is Void;

    public override int GetHashCode() => 0;

    public override string ToString() => "()";

#pragma warning disable IDE0060
    public static bool operator ==(Void first, Void second) => true;

    public static bool operator !=(Void first, Void second) => false;
#pragma warning restore IDE0060

    public static Void Default => default;
}
