using System.Numerics;
using System.Security.Cryptography;

namespace CryptoLab3;

/// <summary>
/// Вспомогательная арифметика больших чисел: проверка простоты (Миллер–Рабин),
/// генерация простых чисел, псевдослучайных BigInteger.
/// </summary>
public static class PrimeMath
{
    private static readonly int[] SmallPrimes =
    {
        2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71,
        73, 79, 83, 89, 97, 101, 103, 107, 109, 113, 127, 131, 137, 139, 149, 151,
        157, 163, 167, 173, 179, 181, 191, 193, 197, 199, 211, 223, 227, 229, 233,
        239, 241, 251, 257, 263, 269, 271, 277, 281, 283, 293, 307, 311, 313, 317,
        331, 337, 347, 349, 353, 359, 367, 373, 379, 383, 389, 397, 401, 409, 419,
        421, 431, 433, 439, 443, 449, 457, 461, 463, 467, 479, 487, 491, 499, 503,
        509, 521, 523, 541, 547, 557, 563, 569, 571, 577, 587, 593, 599, 601, 607,
        613, 617, 619, 631, 641, 643, 647, 653, 659, 661, 673, 677, 683, 691, 701,
        709, 719, 727, 733, 739, 743, 751, 757, 761, 769, 773, 787, 797, 809, 811,
        821, 823, 827, 829, 839, 853, 857, 859, 863, 877, 881, 883, 887, 907, 911,
        919, 929, 937, 941, 947, 953, 967, 971, 977, 983, 991, 997
    };

    /// <summary>
    /// Вероятностный тест простоты Миллера–Рабина (после отсева делением на малые простые).
    /// </summary>
    public static bool IsProbablyPrime(BigInteger n, int rounds = 24)
    {
        if (n < 2)
            return false;

        foreach (var p in SmallPrimes)
        {
            if (n == p)
                return true;
            if (n % p == 0)
                return false;
        }

        // n − 1 = d · 2^s
        var d = n - 1;
        var s = 0;
        while ((d & 1) == 0)
        {
            d >>= 1;
            s++;
        }

        for (var i = 0; i < rounds; i++)
        {
            var a = RandomInRange(2, n - 2);
            var x = BigInteger.ModPow(a, d, n);
            if (x == 1 || x == n - 1)
                continue;

            var composite = true;
            for (var r = 0; r < s - 1; r++)
            {
                x = BigInteger.ModPow(x, 2, n);
                if (x == n - 1)
                {
                    composite = false;
                    break;
                }
            }

            if (composite)
                return false;
        }

        return true;
    }

    /// <summary>Равномерно случайное BigInteger с заданной битностью (0 ≤ x &lt; 2^bitLength).</summary>
    public static BigInteger RandomBits(int bitLength)
    {
        if (bitLength <= 0)
            throw new ArgumentOutOfRangeException(nameof(bitLength));

        var byteCount = (bitLength + 7) / 8;
        var bytes = new byte[byteCount];
        RandomNumberGenerator.Fill(bytes);

        var excess = byteCount * 8 - bitLength;
        if (excess > 0)
            bytes[0] &= (byte)(0xFF >> excess); // старший байт (isBigEndian: true)

        return new BigInteger(bytes, isUnsigned: true, isBigEndian: true);
    }

    /// <summary>Равномерно случайное BigInteger из отрезка [min, max].</summary>
    public static BigInteger RandomInRange(BigInteger min, BigInteger max)
    {
        if (min > max)
            throw new ArgumentOutOfRangeException(nameof(max));

        var range = max - min + 1;
        var bitLength = (int)range.GetBitLength();

        BigInteger result;
        do
        {
            result = RandomBits(bitLength);
        } while (result >= range);

        return min + result;
    }

    /// <summary>Генерация случайного простого числа заданной битности (старший бит гарантированно установлен).</summary>
    public static BigInteger GeneratePrime(int bitLength)
    {
        BigInteger candidate;
        do
        {
            candidate = RandomBits(bitLength);
            candidate |= 1;                                 // нечётное
            candidate |= BigInteger.One << (bitLength - 1); // точная битность
        } while (!IsProbablyPrime(candidate));

        return candidate;
    }
}
