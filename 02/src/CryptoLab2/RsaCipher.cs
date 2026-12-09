using System.Text;

namespace CryptoLab2;

/// <summary>
/// Шифрование и расшифрование сообщений алгоритмом RSA.
/// Текст разбивается на блоки по одному символу: m = Unicode-код символа (0..65535),
/// каждый блок шифруется как c = m^e mod n. При n &gt; 65535 любой символ удовлетворяет
/// условию 0 ≤ m &lt; n.
/// </summary>
public static class RsaCipher
{
    /// <summary>
    /// Быстрое модульное возведение в степень (бинарный алгоритм «квадрат и умножение»):
    /// baseValue^exp mod modulus за O(log exp) шагов.
    /// Ограничение: для варианта должно выполняться modulus² &lt; long.MaxValue
    /// (для варианта № 11: 73987² ≈ 5,5·10⁹).
    /// </summary>
    public static long ModPow(long baseValue, long exp, long modulus)
    {
        if (modulus == 1)
            return 0;

        long result = 1;
        baseValue %= modulus;

        while (exp > 0)
        {
            if ((exp & 1) == 1)                       // текущий бит показателя = 1
                result = (result * baseValue) % modulus;

            baseValue = (baseValue * baseValue) % modulus; // возводим основание в квадрат
            exp >>= 1;                                     // переходим к следующему биту
        }

        return result;
    }

    /// <summary>
    /// Шифрование открытым ключом (e, n): каждый символ текста заменяется числом c = m^e mod n.
    /// </summary>
    /// <returns>Числовая последовательность шифртекста.</returns>
    /// <exception cref="ArgumentException">Код символа не помещается в блок Zn (m ≥ n).</exception>
    public static long[] Encrypt(string plaintext, long e, long n)
    {
        var result = new long[plaintext.Length];

        for (var i = 0; i < plaintext.Length; i++)
        {
            var m = (long)plaintext[i];
            if (m >= n)
                throw new ArgumentException(
                    $"Символ «{plaintext[i]}» (позиция {i}) имеет код {m} ≥ n = {n} и не помещается в блок Zn.");

            result[i] = ModPow(m, e, n);
        }

        return result;
    }

    /// <summary>
    /// Расшифрование секретным ключом (d, n): каждый блок шифртекста преобразуется
    /// в символ m = c^d mod n.
    /// </summary>
    public static string Decrypt(long[] ciphertext, long d, long n)
    {
        var result = new StringBuilder(ciphertext.Length);

        foreach (var c in ciphertext)
        {
            var m = ModPow(c, d, n);
            result.Append((char)m);
        }

        return result.ToString();
    }
}
