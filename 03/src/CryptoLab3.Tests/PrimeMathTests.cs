using System.Numerics;
using Xunit;

namespace CryptoLab3.Tests;

public class PrimeMathTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(11)]
    [InlineData(241)]
    [InlineData(307)]
    [InlineData(997)]
    public void IsProbablyPrime_RecognizesPrimes(long value)
    {
        Assert.True(PrimeMath.IsProbablyPrime(value, 40), $"{value} - простое");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(9)]
    [InlineData(100)]
    [InlineData(437)] // 19 · 23
    [InlineData(561)] // число Кармайкла
    public void IsProbablyPrime_RejectsComposites(long value)
    {
        Assert.False(PrimeMath.IsProbablyPrime(value, 40), $"{value} - составное");
    }

    [Fact]
    public void RandomBits_RespectsBitLength()
    {
        for (var bits = 1; bits <= 64; bits++)
        {
            var value = PrimeMath.RandomBits(bits);
            Assert.True(value >= 0 && value < BigInteger.One << bits);
        }
    }

    [Fact]
    public void RandomInRange_StaysWithinRange()
    {
        for (var i = 0; i < 100; i++)
        {
            var v = PrimeMath.RandomInRange(5, 100);
            Assert.InRange(v, 5, 100);
        }
        Assert.Equal(7, PrimeMath.RandomInRange(7, 7));
    }

    [Fact]
    public void GeneratePrime_ReturnsPrimeOfRequestedBits()
    {
        var p = PrimeMath.GeneratePrime(64);
        Assert.True(PrimeMath.IsProbablyPrime(p));
        Assert.True(p >= BigInteger.One << 63 && p < BigInteger.One << 64);
    }

    [Fact]
    public void GeneratePrime_256Bit()
    {
        var p = PrimeMath.GeneratePrime(256);
        Assert.True(PrimeMath.IsProbablyPrime(p));
        Assert.Equal(256, (int)p.GetBitLength());
    }
}
