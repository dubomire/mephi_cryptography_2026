namespace CryptoLab1.Tests;

/// <summary>
/// Тесты многоалфавитного шифра (вариант № 3, алфавиты № 1, № 2, № 5 из таблицы 1.2).
/// </summary>
public class PolyalphabeticCipherTests
{
    private static readonly PolyalphabeticCipher Cipher = new(
        RussianAlphabet.Original,
        RussianAlphabet.Substitutions);

    // Контрольный пример, вычисленный вручную по таблице 1.2:
    //   А→Б (алф.1), Б→О (алф.2), В→О (алф.5),
    //   пробел→Ё (алф.1), Г→М (алф.2), Д→Р (алф.5), Е→Ь (алф.1)
    [Theory]
    [InlineData("АБВ ГДЕ", "БООЁМРЬ")]
    public void Encrypt_MatchesManualComputation(string plaintext, string expectedCiphertext)
    {
        var actual = Cipher.Encrypt(plaintext);
        Assert.Equal(expectedCiphertext, actual);
    }

    [Theory]
    [InlineData("АБВ ГДЕ")]
    [InlineData("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ")]
    [InlineData("МАМА МЫЛА РАМУ")]
    [InlineData("А")]
    [InlineData("ТС")]
    [InlineData("СЪЕШЬ ЖЕ ЕЩЁ ЭТИХ МЯГКИХ ФРАНЦУЗСКИХ БУЛОК")]
    [InlineData("ПРОВЕРКА БУКВ Ы Ь Ъ И Ё")]
    public void RoundTrip_ReturnsOriginalText(string text)
    {
        var ciphertext = Cipher.Encrypt(text);
        var decrypted = Cipher.Decrypt(ciphertext);
        Assert.Equal(text, decrypted);
    }

    [Theory]
    [InlineData("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ")]
    [InlineData("ТЕКСТ")]
    [InlineData("А Б В Г Д")]
    public void Encrypt_PreservesLength(string text)
    {
        var ciphertext = Cipher.Encrypt(text);
        Assert.Equal(text.Length, ciphertext.Length);
    }

    [Fact]
    public void Period_IsThree()
    {
        Assert.Equal(3, Cipher.Period);
    }

    [Fact]
    public void AllSubstitutionAlphabets_AreBijective()
    {
        foreach (var alphabet in RussianAlphabet.Substitutions)
        {
            Assert.True(RussianAlphabet.IsBijective(alphabet), $"Алфавит не биективен: «{alphabet}»");
            Assert.Equal(RussianAlphabet.Original.Length, alphabet.Length);
        }
    }

    [Fact]
    public void Encrypt_NonAlphabetCharacter_Throws()
    {
        Assert.Throws<FormatException>(() => Cipher.Encrypt("АБВ123"));
        Assert.Throws<FormatException>(() => Cipher.Encrypt("Привет, мир!"));
    }

    [Fact]
    public void Encrypt_LowercaseInput_IsNormalized()
    {
        var encrypted = Cipher.Encrypt("абв гд");
        var encryptedUpper = Cipher.Encrypt("АБВ ГД");
        Assert.Equal(encryptedUpper, encrypted);
        Assert.Equal("БООЁМР", encrypted);
    }

    [Fact]
    public void Cipher_WithNonBijectiveAlphabet_Throws()
    {
        // Алфавит с дублем символа (имитация ошибки данных) должен быть отклонён:
        // «Б» стоит на 1-й и 34-й позициях.
        Assert.Throws<InvalidOperationException>(() =>
            new PolyalphabeticCipher(
                RussianAlphabet.Original,
                new[] { "БЮГЫЕЬЗШЙЦЛФНТПРСОУМХКЧИЩЖЪДЭВЯ АБ", RussianAlphabet.Substitution2 }));
    }
}
