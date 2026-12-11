namespace CryptoLab4;

/// <summary>
/// Эллиптическая кривая Ep(a, b): y² = x³ + a·x + b (mod p).
/// Реализованы проверка корректности кривой (формула 8.2), принадлежность
/// точки кривой, обратный элемент по модулю (расширенный алгоритм Евклида),
/// сложение точек и удвоение точки (формулы 8.4, 8.5).
///
/// Арифметика рассчитана на учебные параметры (p из таблицы 8.1, малые значения);
/// все промежуточные величины помещаются в long.
/// </summary>
public sealed class EllipticCurve
{
    public EllipticCurve(long a, long b, long p)
    {
        if (p <= 1)
            throw new ArgumentOutOfRangeException(nameof(p), "Модуль p должен быть больше 1.");

        A = Mod(a, p);
        B = Mod(b, p);
        P = p;

        if (!IsValid())
            throw new ArgumentException(
                $"Кривая E{p}({A}, {B}) некорректна: 4·A³ + 27·B² ≡ 0 (mod p).");
    }

    public long A { get; }
    public long B { get; }
    public long P { get; }

    /// <summary>Наименьший неотрицательный остаток x mod m.</summary>
    public static long Mod(long x, long m)
    {
        var r = x % m;
        return r < 0 ? r + m : r;
    }

    /// <summary>
    /// Проверка корректности кривой по формуле (8.2): 4·a³ + 27·b² ≠ 0 (mod p).
    /// </summary>
    public bool IsValid()
        => Mod(4 * A * A * A + 27 * B * B, P) != 0;

    /// <summary>Принадлежит ли точка данной кривой (или является точкой O).</summary>
    public bool ContainsPoint(EllipticCurvePoint point)
    {
        if (point.IsInfinity)
            return true;

        var left = Mod(point.Y * point.Y, P);
        var right = Mod(point.X * point.X * point.X + A * point.X + B, P);
        return left == right;
    }

    /// <summary>Обратный элемент к x по модулю P (расширенный алгоритм Евклида).</summary>
    /// <exception cref="InvalidOperationException">x и P не взаимно просты.</exception>
    public long Inverse(long x)
        => ModInverse(x, P);

    /// <summary>Обратный элемент к x по произвольному модулю modulus (расширенный алгоритм Евклида).</summary>
    public static long ModInverse(long x, long modulus)
    {
        var r = Mod(x, modulus);
        long t = 0, newT = 1;
        var r0 = modulus;
        var newR = r;

        while (newR != 0)
        {
            var quotient = r0 / newR;
            (t, newT) = (newT, t - quotient * newT);
            (r0, newR) = (newR, r0 - quotient * newR);
        }

        if (r0 != 1)
            throw new InvalidOperationException($"Обратный элемент к {x} по модулю {modulus} не существует (не взаимно просты).");

        return Mod(t, modulus);
    }

    /// <summary>Сложение точек P + Q по формулам (8.4), включая особые случаи.</summary>
    public EllipticCurvePoint Add(EllipticCurvePoint p1, EllipticCurvePoint p2)
    {
        if (p1.IsInfinity)
            return p2;
        if (p2.IsInfinity)
            return p1;
        if (p1 == p2)
            return Double(p1);                 // P + P = [2]P

        if (p1.X == p2.X)
            return EllipticCurvePoint.Infinity; // P + (−P) = O (на кривой x₁ = x₂ ⇒ y₂ = −y₁)

        var lambda = ModLambda(p2.Y - p1.Y, p2.X - p1.X);
        var x3 = Mod(lambda * lambda - p1.X - p2.X, P);
        var y3 = Mod(lambda * (p1.X - x3) - p1.Y, P);
        return new EllipticCurvePoint(x3, y3, false);
    }

    /// <summary>Удвоение точки [2]P = P + P по формулам (8.5).</summary>
    public EllipticCurvePoint Double(EllipticCurvePoint point)
    {
        if (point.IsInfinity)
            return point;

        var den = Mod(2 * point.Y, P);
        if (den == 0)
            return EllipticCurvePoint.Infinity; // y₁ = 0 ⇒ [2]P = O

        var lambda = ModLambda(3 * point.X * point.X + A, den);
        var x3 = Mod(lambda * lambda - 2 * point.X, P);
        var y3 = Mod(lambda * (point.X - x3) - point.Y, P);
        return new EllipticCurvePoint(x3, y3, false);
    }

    /// <summary>λ = числитель · знаменатель⁻¹ (mod p) — деление заменяется умножением на обратный элемент.</summary>
    private long ModLambda(long numerator, long denominator)
        => Mod(numerator * Inverse(denominator), P);

    /// <summary>
    /// Умножение точки на число [m]P — последовательность сложений и удвоений
    /// (алгоритм «двоичная лестница», MSB-first, из задания): при m = (m_t … m₁)₂:
    /// Q = O; для i = t … 1: Q = [2]Q; если mᵢ = 1, то Q = Q + P.
    /// Требуется не более t удвоений и t сложений.
    /// </summary>
    public EllipticCurvePoint Multiply(EllipticCurvePoint point, long scalar)
    {
        if (scalar < 0)
            throw new ArgumentOutOfRangeException(nameof(scalar), "Скаляр должен быть неотрицательным.");

        if (scalar == 0)
            return EllipticCurvePoint.Infinity;

        var bits = Convert.ToString(scalar, 2); // m = (m_t … m₁)₂, старшие биты первыми
        var result = EllipticCurvePoint.Infinity;

        foreach (var bit in bits)
        {
            result = Double(result);            // Q = [2]Q
            if (bit == '1')
                result = Add(result, point);    // если mᵢ = 1: Q = Q + P
        }

        return result;
    }
}
