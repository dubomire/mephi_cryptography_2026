using System.Numerics;
using Xunit;

namespace CryptoLab3.Tests;

public class GostSignatureSchemeTests
{
    private readonly GostParameters _p;
    private readonly GostKeys _keys;

    public GostSignatureSchemeTests()
    {
        // Однократная дорогостоящая генерация параметров и ключей на все тесты класса.
        _p = GostParameters.Generate();
        _keys = GostKeys.Generate(_p);
    }

    [Theory]
    [InlineData("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ")]
    [InlineData("Hello, МИФИ-2026!")]
    [InlineData("A")]
    [InlineData("")]
    public void SignThenVerify_IsValid(string message)
    {
        var signature = GostSignatureScheme.Sign(message, _p, _keys);
        var result = GostSignatureScheme.Verify(message, signature, _p, _keys.Y);

        Assert.True(result.IsValid, result.Reason);
    }

    [Fact]
    public void RandomK_ProducesDifferentSignaturesForSameMessage()
    {
        const string message = "Test message";
        var s1 = GostSignatureScheme.Sign(message, _p, _keys);
        var s2 = GostSignatureScheme.Sign(message, _p, _keys);

        // сеансовый ключ k случаен, поэтому подписи различаются (при этом обе верны)
        Assert.NotEqual(s1, s2);
        Assert.True(GostSignatureScheme.Verify(message, s1, _p, _keys.Y).IsValid);
        Assert.True(GostSignatureScheme.Verify(message, s2, _p, _keys.Y).IsValid);
    }

    [Fact]
    public void AlteredMessage_IsInvalid()
    {
        const string message = "ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ";
        var signature = GostSignatureScheme.Sign(message, _p, _keys);

        var altered = message + "!";
        var result = GostSignatureScheme.Verify(altered, signature, _p, _keys.Y);

        Assert.False(result.IsValid);
        Assert.Contains(result.Reason, new[] { "u ≠ r₁" });
    }

    [Fact]
    public void AlteredR1_IsInvalid()
    {
        const string message = "Подпись должна стать недействительной";
        var signature = GostSignatureScheme.Sign(message, _p, _keys);

        var forged = signature with { R1 = signature.R1 + 1 };
        var result = GostSignatureScheme.Verify(message, forged, _p, _keys.Y);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void AlteredS_IsInvalid()
    {
        const string message = "Подпись должна стать недействительной";
        var signature = GostSignatureScheme.Sign(message, _p, _keys);

        var forged = signature with { S = signature.S + 1 };
        var result = GostSignatureScheme.Verify(message, forged, _p, _keys.Y);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void WrongKey_IsInvalid()
    {
        const string message = "Чужая пара ключей";
        var signature = GostSignatureScheme.Sign(message, _p, _keys);

        var otherKeys = GostKeys.Generate(_p); // другой секретный ключ x
        var result = GostSignatureScheme.Verify(message, signature, _p, otherKeys.Y);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void OutOfRangeSignature_IsRejected()
    {
        const string message = "Проверка границ";
        var result = GostSignatureScheme.Verify(message, new GostSignature(0, 1), _p, _keys.Y);
        Assert.False(result.IsValid);
        Assert.Contains("r₁", result.Reason);

        result = GostSignatureScheme.Verify(message, new GostSignature(1, _p.Q), _p, _keys.Y);
        Assert.False(result.IsValid);
        Assert.Contains("s", result.Reason);
    }
}
