using System.Numerics;
using Xunit;

namespace CryptoLab3.Tests;

public class GostParametersTests
{
    [Fact]
    public void Generate_ProducesValidParameters()
    {
        var p = GostParameters.Generate();

        // p, q - простые
        Assert.True(PrimeMath.IsProbablyPrime(p.P));
        Assert.True(PrimeMath.IsProbablyPrime(p.Q));

        // q - делитель p−1
        Assert.True((p.P - 1) % p.Q == 0);

        // q ∈ [2²⁵⁴, 2²⁵⁶)
        Assert.True(p.Q >= BigInteger.One << 254);
        Assert.True(p.Q < BigInteger.One << 256);
        Assert.Equal(256, (int)p.Q.GetBitLength());

        // p ∈ (2⁵⁰⁹, 2⁵¹²)
        Assert.True(p.P > BigInteger.One << 509);
        Assert.True(p.P < BigInteger.One << 512);
        Assert.True((int)p.P.GetBitLength() is 511 or 512);

        // 1 < a < p−1 и a^q mod p = 1
        Assert.True(p.A > 1 && p.A < p.P - 1);
        Assert.Equal(BigInteger.One, BigInteger.ModPow(p.A, p.Q, p.P));
    }

    [Fact]
    public void Generate_ProducesDifferentParameters()
    {
        var p1 = GostParameters.Generate();
        var p2 = GostParameters.Generate();
        Assert.NotEqual(p1, p2);
    }
}

public class GostKeysTests
{
    [Fact]
    public void Generate_ProducesValidKeys()
    {
        var parameters = GostParameters.Generate();
        var keys = GostKeys.Generate(parameters);

        // 1 < x < q
        Assert.True(keys.X > 1 && keys.X < parameters.Q);

        // y = a^x mod p
        Assert.Equal(BigInteger.ModPow(parameters.A, keys.X, parameters.P), keys.Y);
    }
}
