using System.Numerics;

namespace CryptoLab2.Tests;

/// <summary>
/// Тесты шифрования/расшифрования RSA (вариант № 11: n = 73987, e = 7, d = 20983).
/// Контрольные числа рассчитаны по формулам c = m^7 mod 73987 и проверены обратным
/// преобразованием: m = c^20983 mod 73987.
/// </summary>
public class RsaCipherTests
{
    private const long N = 73987;
    private const long E = 7;
    private const long D = 20983;

    // Контрольные примеры: символ → m (Unicode) → c = m^e mod n
    [Theory]
    [InlineData('А', 71948)]
    [InlineData('Б', 9161)]
    [InlineData('z', 70037)]
    [InlineData('1', 3080)]
    [InlineData(' ', 27594)]
    public void Encrypt_MatchesManualComputation(char ch, long expectedCipher)
    {
        var cipher = RsaCipher.Encrypt(ch.ToString(), E, N);

        Assert.Single(cipher);
        Assert.Equal(expectedCipher, cipher[0]);
    }

    [Theory]
    [InlineData("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ")]
    [InlineData("Привет, мир! 123")]
    [InlineData("Hello, World!")]
    [InlineData("СЪЕШЬ ЖЕ ЕЩЁ ЭТИХ МЯГКИХ ФРАНЦУЗСКИХ БУЛОК")]
    [InlineData("А")]
    [InlineData("abcXYZ0123 .,;:-")]
    public void RoundTrip_ReturnsOriginalText(string text)
    {
        var cipher = RsaCipher.Encrypt(text, E, N);
        var decrypted = RsaCipher.Decrypt(cipher, D, N);

        Assert.Equal(text, decrypted);
    }

    [Theory]
    [InlineData("ТЕКСТ")]
    [InlineData("А Б В")]
    [InlineData("")]
    public void Encrypt_PreservesLength(string text)
    {
        var cipher = RsaCipher.Encrypt(text, E, N);

        Assert.Equal(text.Length, cipher.Length);
    }

    // Сверка бинарного возведения в степень с BigInteger.ModPow
    [Theory]
    [InlineData(2, 10, 1000, 24)]     // 2^10 = 1024, 1024 mod 1000 = 24
    [InlineData(3, 0, 7, 1)]          // x^0 = 1 (mod 7)
    [InlineData(0, 5, 7, 0)]
    [InlineData(1, 100, 5, 1)]
    [InlineData(1040, 7, 73987, 71948)]
    [InlineData(122, 7, 73987, 70037)]
    public void ModPow_MatchesExpectedValues(long b, long e, long m, long expected)
    {
        Assert.Equal(expected, RsaCipher.ModPow(b, e, m));
    }

    [Fact]
    public void ModPow_MatchesBigIntegerModPow()
    {
        var pairs = new (long B, long E, long M)[]
        {
            (123, 61, 437),           // пример из задания: p=19, q=23, e=13 → смешанные значения
            (386, 61, 437),
            (7, 20983, 73987),
            (99991, 12345, 73987),
            (12345, 54321, 73987),
            (2024, 777, 10007)
        };

        foreach (var (b, e, m) in pairs)
        {
            var expected = (long)BigInteger.ModPow(b, e, m);
            Assert.Equal(expected, RsaCipher.ModPow(b, e, m));
        }
    }

    // Проверка примера из теории: p = 19, q = 23, n = 437, φ(n) = 396, e = 13, d = 61
    [Fact]
    public void EncryptDecrypt_MatchesTextbookExample()
    {
        const long n = 437, e = 13, d = 61;
        const int m = 123;

        var c = RsaCipher.ModPow(m, e, n);
        var m2 = RsaCipher.ModPow(c, d, n);

        Assert.Equal(386, c); // 123^13 mod 437 = 386 (пример из задания)
        Assert.Equal(123, m2);
    }

    [Fact]
    public void Encrypt_SymbolAboveN_Throws()
    {
        // 'А' имеет Unicode-код 1040 ≥ n = 1000 - символ не помещается в блок.
        Assert.Throws<ArgumentException>(() => RsaCipher.Encrypt("А", E, 1000));
    }
}
