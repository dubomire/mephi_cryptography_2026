using System.Numerics;

namespace CryptoLab3;

/// <summary>
/// Пара ключей ЭП ГОСТ Р34.10-94:
/// X — секретный ключ (1 &lt; X &lt; q), Y = a^X mod p — открытый ключ.
/// </summary>
public sealed record GostKeys(BigInteger X, BigInteger Y)
{
    public static GostKeys Generate(GostParameters p)
    {
        var x = PrimeMath.RandomInRange(2, p.Q - 2); // 1 < x < q
        var y = BigInteger.ModPow(p.A, x, p.P);
        return new GostKeys(x, y);
    }
}
