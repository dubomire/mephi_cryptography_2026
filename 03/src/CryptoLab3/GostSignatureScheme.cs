using System.Numerics;

namespace CryptoLab3;

/// <summary>Результат проверки ЭП: признак подлинности и причина отказа.</summary>
public sealed record VerifyResult(bool IsValid, string Reason)
{
    public static readonly VerifyResult Valid = new(true, "подпись действительна");
}

/// <summary>
/// Выработка и проверка электронной подписи по ГОСТ Р34.10-94.
///
/// Выработка подписи (r₁, s) для сообщения m:
///   1) h = H(m); если h mod q = 0, то h = 1;
///   2) случайный сеансовый ключ k: 1 &lt; k &lt; q;
///   3) r = a^k mod p;  r₁ = r mod q;  если r₁ = 0 — новое k;
///   4) s = (x·r₁ + k·h) mod q;  если s = 0 — новое k.
///
/// Проверка подписи (r₁, s) для сообщения m₁:
///   1) если не (0 &lt; r₁ &lt; q) или не (0 &lt; s &lt; q) — подпись неверна;
///   2) h = H(m₁); если h mod q = 0, то h = 1;
///   3) v = h^(q−2) mod q  (обратный к h по модулю q, q простое);
///   4) z₁ = s·v mod q;  z₂ = (q − r₁)·v mod q;
///   5) u = (a^z₁ · y^z₂ mod p) mod q;
///   6) подпись принимается, если u = r₁.
/// </summary>
public static class GostSignatureScheme
{
    /// <summary>Выработка ЭП для текстового сообщения.</summary>
    public static GostSignature Sign(string message, GostParameters p, GostKeys keys)
    {
        var h = Checksum.Hash(message);
        if (h % p.Q == 0)
            h = 1;

        BigInteger r1 = 0;
        BigInteger s = 0;
        do
        {
            var k = PrimeMath.RandomInRange(2, p.Q - 2); // 1 < k < q

            var r = BigInteger.ModPow(p.A, k, p.P);
            r1 = r % p.Q;                                // r₁ = r mod q
            if (r1 == 0)
                continue;

            s = (keys.X * r1 + k * h) % p.Q;             // s = (x·r₁ + k·h) mod q
        } while (r1 == 0 || s == 0);

        return new GostSignature(r1, s);
    }

    /// <summary>Проверка ЭП для текстового сообщения по открытому ключу y.</summary>
    public static VerifyResult Verify(string message, GostSignature signature, GostParameters p, BigInteger publicY)
    {
        if (signature.R1 <= 0 || signature.R1 >= p.Q)
            return new VerifyResult(false, "r₁ не удовлетворяет 0 < r₁ < q");
        if (signature.S <= 0 || signature.S >= p.Q)
            return new VerifyResult(false, "s не удовлетворяет 0 < s < q");

        BigInteger h = Checksum.Hash(message);
        if (h % p.Q == 0)
            h = 1;

        var v = BigInteger.ModPow(h, p.Q - 2, p.Q);          // v = h^(q−2) mod q
        var z1 = (signature.S * v) % p.Q;                    // z₁ = s·v mod q
        var z2 = ((p.Q - signature.R1) * v) % p.Q;           // z₂ = (q − r₁)·v mod q

        var u = (BigInteger.ModPow(p.A, z1, p.P) *
                 BigInteger.ModPow(publicY, z2, p.P)) % p.P % p.Q; // u = (a^z₁ · y^z₂ mod p) mod q

        return u == signature.R1
            ? VerifyResult.Valid
            : new VerifyResult(false, "u ≠ r₁");
    }
}
