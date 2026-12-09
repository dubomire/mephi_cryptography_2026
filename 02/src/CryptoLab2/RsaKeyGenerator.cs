namespace CryptoLab2;

/// <summary>
/// Генерация ключей RSA по заданным простым числам p и q:
/// n = p·q; φ(n) = (p−1)·(q−1); e - минимальное число, взаимно простое с φ(n);
/// d - обратный к e по модулю φ(n) (расширенный алгоритм Евклида).
/// </summary>
public static class RsaKeyGenerator
{
    /// <summary>Наибольший общий делитель (алгоритм Евклида).</summary>
    public static long Gcd(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            var t = b;
            b = a % b;
            a = t;
        }

        return a;
    }

    /// <summary>Проверка взаимной простоты двух чисел (задание п. 4).</summary>
    public static bool AreCoprime(long a, long b) => Gcd(a, b) == 1;

    /// <summary>Проверка простоты числа перебором делителей до √n.</summary>
    public static bool IsPrime(long n)
    {
        if (n < 2)
            return false;

        for (var d = 2L; d * d <= n; d++)
            if (n % d == 0)
                return false;

        return true;
    }

    /// <summary>Минимальное e &gt; 1, взаимно простое с phi (задание п. 1).</summary>
    public static long FindMinimalE(long phi)
    {
        for (var e = 2L; ; e++)
            if (AreCoprime(e, phi))
                return e;
    }

    /// <summary>
    /// Обратный элемент e по модулю m: находит d такое, что e·d ≡ 1 (mod m).
    /// Используется расширенный алгоритм Евклида (обобщённый алгоритм Евклида).
    /// </summary>
    /// <exception cref="ArgumentException">e и m не взаимно просты.</exception>
    public static long ModularInverse(long e, long m)
    {
        if (!AreCoprime(e, m))
            throw new ArgumentException($"e = {e} и m = {m} не взаимно просты: обратный элемент не существует.");

        var m0 = m;
        long y = 0, x = 1;

        if (m == 1)
            return 0;

        while (e > 1)
        {
            var q = e / m;

            var t = m;
            m = e % m;
            e = t;

            t = y;
            y = x - q * y;
            x = t;
        }

        return x < 0 ? x + m0 : x;
    }

    /// <summary>Генерация ключей RSA на основе двух различных простых чисел p и q.</summary>
    /// <exception cref="ArgumentException">p или q не простые, либо p = q.</exception>
    public static RsaKeys Generate(long p, long q)
    {
        if (!IsPrime(p))
            throw new ArgumentException($"p = {p} не является простым числом.");
        if (!IsPrime(q))
            throw new ArgumentException($"q = {q} не является простым числом.");
        if (p == q)
            throw new ArgumentException("p и q должны быть различными простыми числами.");

        var n = p * q;
        var phi = (p - 1) * (q - 1);
        var e = FindMinimalE(phi);      // e взаимно просто с φ(n)
        var d = ModularInverse(e, phi); // e·d ≡ 1 (mod φ(n))

        return new RsaKeys(p, q, n, phi, e, d);
    }
}
