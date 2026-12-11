using Xunit;

namespace CryptoLab4.Tests;

public class EllipticCurveMultiplyTests
{
    private static readonly EllipticCurve Curve = new(2, 3, 97);   // вариант № 9
    private static readonly EllipticCurvePoint G = new(3, 6, false);

    /// <summary>Наивное умножение повторным сложением — независимая проверка.</summary>
    private static EllipticCurvePoint NaiveMultiply(EllipticCurve curve, EllipticCurvePoint p, long m)
    {
        var q = EllipticCurvePoint.Infinity;
        for (var i = 0; i < m; i++)
            q = curve.Add(q, p);
        return q;
    }

    [Fact]
    public void Multiply_ByZero_IsInfinity()
    {
        Assert.Equal(EllipticCurvePoint.Infinity, Curve.Multiply(G, 0));
    }

    [Fact]
    public void Multiply_ByOne_IsPoint()
    {
        Assert.Equal(G, Curve.Multiply(G, 1));
    }

    [Fact]
    public void Multiply_ByTwo_MatchesDouble()
    {
        Assert.Equal(Curve.Double(G), Curve.Multiply(G, 2));
    }

    [Fact]
    public void Multiply_ByThree_MatchesDoublePlusPoint()
    {
        Assert.Equal(Curve.Add(Curve.Double(G), G), Curve.Multiply(G, 3));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(17)]
    [InlineData(29)] // 29 = (11101)₂ — контрольный пример алгоритма из задания
    public void Multiply_AgreesWithNaiveAddition(long scalar)
    {
        Assert.Equal(NaiveMultiply(Curve, G, scalar), Curve.Multiply(G, scalar));
    }

    [Fact]
    public void Multiply_ResultLiesOnCurve()
    {
        foreach (var scalar in new[] { 2L, 6L, 12L, 29L })
            Assert.True(Curve.ContainsPoint(Curve.Multiply(G, scalar)));
    }

    [Fact]
    public void Multiply_NegativeScalar_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Curve.Multiply(G, -1));
    }
}

public class DiffieHellmanTests
{
    [Fact]
    public void Variant9_BothPartiesGetSameSharedKey()
    {
        // вариант № 9: E97(2, 3), G(3, 6), k₁ = 12, k₂ = 6
        var curve = new EllipticCurve(2, 3, 97);
        var g = new EllipticCurvePoint(3, 6, false);
        const long k1 = 12, k2 = 6;

        var ka = DiffieHellman.PublicValue(curve, g, k1); // k₁·G
        var kb = DiffieHellman.PublicValue(curve, g, k2); // k₂·G

        var sharedA = DiffieHellman.SharedSecret(curve, k1, kb); // k₁·(k₂·G)
        var sharedB = DiffieHellman.SharedSecret(curve, k2, ka); // k₂·(k₁·G)

        Assert.True(curve.ContainsPoint(ka));
        Assert.True(curve.ContainsPoint(kb));
        Assert.True(curve.ContainsPoint(sharedA));
        Assert.NotEqual(EllipticCurvePoint.Infinity, sharedA);
        Assert.Equal(sharedA, sharedB);
    }

    [Fact]
    public void Variant2_BothPartiesGetSameSharedKey()
    {
        // вариант № 2: E23(1, 1), G(7, 11), k₁ = 5, k₂ = 16
        var curve = new EllipticCurve(1, 1, 23);
        var g = new EllipticCurvePoint(7, 11, false);
        const long k1 = 5, k2 = 16;

        var ka = DiffieHellman.PublicValue(curve, g, k1);
        var kb = DiffieHellman.PublicValue(curve, g, k2);
        var sharedA = DiffieHellman.SharedSecret(curve, k1, kb);
        var sharedB = DiffieHellman.SharedSecret(curve, k2, ka);

        Assert.True(curve.ContainsPoint(g));
        Assert.True(curve.ContainsPoint(sharedA));
        Assert.Equal(sharedA, sharedB);
    }

    [Fact]
    public void Variant11_BothPartiesGetSameSharedKey()
    {
        // вариант № 11: E17(3, 5), G(1, 3), k₁ = 3, k₂ = 13
        var curve = new EllipticCurve(3, 5, 17);
        var g = new EllipticCurvePoint(1, 3, false);
        const long k1 = 3, k2 = 13;

        var ka = DiffieHellman.PublicValue(curve, g, k1);
        var kb = DiffieHellman.PublicValue(curve, g, k2);
        var sharedA = DiffieHellman.SharedSecret(curve, k1, kb);
        var sharedB = DiffieHellman.SharedSecret(curve, k2, ka);

        Assert.True(curve.ContainsPoint(g));
        Assert.True(curve.ContainsPoint(sharedA));
        Assert.Equal(sharedA, sharedB);
    }
}
