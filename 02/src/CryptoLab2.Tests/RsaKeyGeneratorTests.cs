namespace CryptoLab2.Tests;

/// <summary>
/// Тесты генерации ключей RSA (вариант № 11: p = 241, q = 307).
/// Ожидаемые значения: n = 73987, φ(n) = 73440, e = 7, d = 20983.
/// </summary>
public class RsaKeyGeneratorTests
{
    [Fact]
    public void Generate_ForVariant11_ReturnsExpectedValues()
    {
        var keys = RsaKeyGenerator.Generate(241, 307);

        Assert.Equal(241, keys.P);
        Assert.Equal(307, keys.Q);
        Assert.Equal(73987, keys.N);
        Assert.Equal(73440, keys.Phi);
        Assert.Equal(7, keys.E);
        Assert.Equal(20983, keys.D);
    }

    [Fact]
    public void Generate_EDIsCongruentToOneModPhi()
    {
        var keys = RsaKeyGenerator.Generate(241, 307);

        // e·d ≡ 1 (mod φ(n)): 7·20983 = 146881 = 2·73440 + 1
        Assert.Equal(1, (keys.E * keys.D) % keys.Phi);
    }

    [Fact]
    public void Generate_EIsMinimalCoprimeNumber()
    {
        var keys = RsaKeyGenerator.Generate(241, 307);

        // Все e' < e не взаимно просты с φ(n), а само e — взаимно просто.
        Assert.Equal(1, RsaKeyGenerator.Gcd(keys.E, keys.Phi));
        for (var x = 2L; x < keys.E; x++)
            Assert.NotEqual(1, RsaKeyGenerator.Gcd(x, keys.Phi));
    }

    [Theory]
    [InlineData(54, 24, 6)]
    [InlineData(7, 73440, 1)]
    [InlineData(48, 18, 6)]
    [InlineData(100, 10, 10)]
    public void Gcd_ReturnsGreatestCommonDivisor(long a, long b, long expected)
    {
        Assert.Equal(expected, RsaKeyGenerator.Gcd(a, b));
    }

    [Theory]
    [InlineData(7, 73440, true)]
    [InlineData(12, 18, false)]
    [InlineData(35, 18, true)]
    [InlineData(21, 14, false)]
    public void AreCoprime_ReturnsExpected(long a, long b, bool expected)
    {
        Assert.Equal(expected, RsaKeyGenerator.AreCoprime(a, b));
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(241, true)]
    [InlineData(307, true)]
    [InlineData(1, false)]
    [InlineData(0, false)]
    [InlineData(9, false)]
    [InlineData(437, false)] // 19·23 — составное
    [InlineData(73987, false)] // 241·307 — составное (n = p·q)
    public void IsPrime_WorksAsExpected(long n, bool expected)
    {
        Assert.Equal(expected, RsaKeyGenerator.IsPrime(n));
    }

    [Fact]
    public void IsPrime_ModulusOfVariant_IsComposite()
    {
        // n = p·q составное — на этом основана стойкость RSA.
        Assert.False(RsaKeyGenerator.IsPrime(241L * 307L));
    }

    [Fact]
    public void ModularInverse_ReturnsValidInverse()
    {
        var d = RsaKeyGenerator.ModularInverse(7, 73440);

        Assert.Equal(20983, d);
        Assert.Equal(1, (7 * d) % 73440);
    }

    [Fact]
    public void Generate_NonPrimeP_Throws()
    {
        Assert.Throws<ArgumentException>(() => RsaKeyGenerator.Generate(437, 307));
    }

    [Fact]
    public void Generate_EqualPrimes_Throws()
    {
        Assert.Throws<ArgumentException>(() => RsaKeyGenerator.Generate(241, 241));
    }
}
