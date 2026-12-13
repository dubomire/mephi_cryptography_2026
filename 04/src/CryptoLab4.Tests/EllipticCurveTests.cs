using Xunit;

namespace CryptoLab4.Tests;

public class EllipticCurveTests
{
    // ---------- Обратный элемент по модулю -------------

    [Theory]
    [InlineData(6, 7, 6)]    // 6·6 = 36 ≡ 1 (mod 7) - пример из задания
    [InlineData(5, 7, 3)]    // 5·3 = 15 ≡ 1 (mod 7)
    [InlineData(7, 20, 3)]   // 7·3 = 21 ≡ 1 (mod 20) - пример из задания
    [InlineData(12, 97, 89)] // 12·89 = 1068 ≡ 1 (mod 97)
    public void ModInverse_ProducesInverse(long x, long modulus, long expected)
    {
        var inv = EllipticCurve.ModInverse(x, modulus);
        Assert.Equal(expected, inv);
        Assert.Equal(1, EllipticCurve.Mod(x * inv, modulus));
    }

    [Fact]
    public void ModInverse_NotCoprime_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => EllipticCurve.ModInverse(7, 21));
    }

    // ---------- Проверка корректности кривой (8.2) -------------

    [Fact]
    public void IsValid_Variant9Curve_IsValid()
    {
        // вариант № 9: E97(2, 3); 4·2³ + 27·3² = 275 ≡ 81 (mod 97) ≠ 0
        var curve = new EllipticCurve(2, 3, 97);
        Assert.True(curve.IsValid());
        Assert.Equal(81, EllipticCurve.Mod(4 * 8 + 27 * 9, 97));
    }

    [Fact]
    public void IsValid_ExampleE7_2_6_IsValid()
    {
        // пример из задания: E7(2, 6); 4·2³ + 27·6² ≡ 3 (mod 7)
        var curve = new EllipticCurve(2, 6, 7);
        Assert.True(curve.IsValid());
        Assert.Equal(3, EllipticCurve.Mod(4 * 8 + 27 * 36, 7));
    }

    [Fact]
    public void Constructor_BadCurve_Throws()
    {
        // 4·a³ + 27·b² ≡ 0 (mod p) → 4·0 + 27·0 = 0 → кривая некорректна
        Assert.Throws<ArgumentException>(() => new EllipticCurve(0, 0, 13));
    }

    // ---------- Принадлежность точки кривой -------------

    [Theory]
    [InlineData(2, 3, 97, 3, 6)]   // вариант № 9: G(3, 6) - на кривой
    [InlineData(2, 6, 7, 5, 1)]    // пример задания: (5, 1) - на кривой
    [InlineData(2, 6, 7, 4, 6)]    // (4, 6) - на кривой
    [InlineData(2, 6, 7, 2, 5)]    // (2, 5) - результат сложения из примера
    public void ContainsPoint_PointsOnCurve(long a, long b, long p, long x, long y)
    {
        var curve = new EllipticCurve(a, b, p);
        Assert.True(curve.ContainsPoint(new EllipticCurvePoint(x, y, false)));
    }

    [Fact]
    public void ContainsPoint_PointNotOnCurve_IsFalse()
    {
        var curve = new EllipticCurve(2, 3, 97);
        Assert.False(curve.ContainsPoint(new EllipticCurvePoint(1, 1, false)));
    }

    // ---------- Сложение точек (формулы 8.4) -------------

    [Fact]
    public void Add_Example_5_1_Plus_4_6_Is_2_5()
    {
        // контрольный пример задания: на E7(2, 6): (5,1) + (4,6) = (2,5)
        var curve = new EllipticCurve(2, 6, 7);
        var sum = curve.Add(new EllipticCurvePoint(5, 1, false), new EllipticCurvePoint(4, 6, false));
        Assert.Equal(new EllipticCurvePoint(2, 5, false), sum);
    }

    [Fact]
    public void Add_WithInfinity_ReturnsThePoint()
    {
        var curve = new EllipticCurve(2, 6, 7);
        var p = new EllipticCurvePoint(5, 1, false);

        Assert.Equal(p, curve.Add(p, EllipticCurvePoint.Infinity));
        Assert.Equal(p, curve.Add(EllipticCurvePoint.Infinity, p));
        Assert.Equal(EllipticCurvePoint.Infinity, curve.Add(EllipticCurvePoint.Infinity, EllipticCurvePoint.Infinity));
    }

    [Fact]
    public void Add_InversePoints_ReturnsInfinity()
    {
        // (5,1) + (5,6) = O на E7(2,6), т.к. (5,6) = −(5,1)
        var curve = new EllipticCurve(2, 6, 7);
        var sum = curve.Add(new EllipticCurvePoint(5, 1, false), new EllipticCurvePoint(5, 6, false));
        Assert.Equal(EllipticCurvePoint.Infinity, sum);
    }

    // ---------- Удвоение точки (формулы 8.5) -------------

    [Fact]
    public void Double_MatchesAddPP()
    {
        var curve = new EllipticCurve(2, 6, 7);
        var p = new EllipticCurvePoint(5, 1, false);
        Assert.Equal(curve.Add(p, p), curve.Double(p));
    }

    [Fact]
    public void Double_G_OnVariant9()
    {
        // E97(2,3): [2](3,6) = (80, 10) - вычислено вручную
        var curve = new EllipticCurve(2, 3, 97);
        var p = new EllipticCurvePoint(3, 6, false);
        var twice = curve.Double(p);

        Assert.Equal(new EllipticCurvePoint(80, 10, false), twice);
        Assert.True(curve.ContainsPoint(twice));
    }
}
