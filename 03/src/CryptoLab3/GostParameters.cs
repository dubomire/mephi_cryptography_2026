using System.Numerics;

namespace CryptoLab3;

/// <summary>
/// Несекретные параметры системы ЭП ГОСТ Р34.10-94: p, q, a.
/// По ГОСТ: p - простое, 2⁵⁰⁹ &lt; p &lt; 2⁵¹²; q - простое, делитель p−1, 2²⁵⁴ &lt; q &lt; 2²⁵⁶;
/// a - целое, 1 &lt; a &lt; p−1, a^q mod p = 1.
/// </summary>
public sealed record GostParameters(BigInteger P, BigInteger Q, BigInteger A)
{
    /// <summary>
    /// Генерация параметров: q - простое 256 бит; p = k·q + 1 - простое ~512 бит
    /// (тогда q | p−1); a - элемент порядка q (a^q mod p = 1).
    /// Возможен перебор k, пока p не окажется простым.
    /// </summary>
    public static GostParameters Generate()
    {
        var q = PrimeMath.GeneratePrime(256);

        BigInteger p;
        do
        {
            var k = PrimeMath.RandomBits(256);
            k |= BigInteger.One << 255; // k ∈ [2²⁵⁵, 2²⁵⁶) → p ≈ [2⁵¹⁰, 2⁵¹²)
            k &= ~BigInteger.One;       // чётное: p = k·q + 1 тогда нечётно
            p = k * q + 1;
        } while (!PrimeMath.IsProbablyPrime(p));

        // a = g^((p−1)/q) mod p: по малой теореме Ферма a^q mod p = g^(p−1) mod p = 1.
        // Если a = 1 - берём другое случайное g.
        BigInteger a;
        do
        {
            var g = PrimeMath.RandomInRange(2, p - 2);
            a = BigInteger.ModPow(g, (p - 1) / q, p);
        } while (a == 1);

        return new GostParameters(p, q, a);
    }
}
