namespace CryptoLab4;

/// <summary>
/// Точка эллиптической кривой Ep(a, b). Нуль кривой — бесконечно удалённая
/// точка O (IsInfinity = true), в которой сходятся все вертикальные прямые.
/// </summary>
public sealed record EllipticCurvePoint(long X, long Y, bool IsInfinity)
{
    public static readonly EllipticCurvePoint Infinity = new(0, 0, true);

    public override string ToString() => IsInfinity ? "O" : $"({X}, {Y})";
}
