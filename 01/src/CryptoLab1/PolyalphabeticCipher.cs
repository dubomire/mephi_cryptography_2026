using System.Text;

namespace CryptoLab1;

/// <summary>
/// Многоалфавитный шифр: открытый текст разбивается на группы по r символов,
/// i-й символ группы шифруется i-м подстановочным алфавитом (циклически).
/// </summary>
public class PolyalphabeticCipher
{
    private readonly string _original;
    private readonly IReadOnlyList<string> _alphabets;

    /// <param name="original">Исходный алфавит открытого текста.</param>
    /// <param name="alphabets">Подстановочные алфавиты в порядке циклического использования.</param>
    public PolyalphabeticCipher(string original, IEnumerable<string> alphabets)
    {
        _original = original;
        _alphabets = alphabets.ToArray();

        if (_alphabets.Count == 0)
            throw new ArgumentException("Не задано ни одного подстановочного алфавита.", nameof(alphabets));

        ValidateBijective();
    }

    /// <summary>Количество используемых подстановочных алфавитов (период шифра).</summary>
    public int Period => _alphabets.Count;

    /// <summary>
    /// Шифрование: каждый символ открытого текста заменяется символом подстановочного
    /// алфавита с тем же номером, что у символа в исходном алфавите.
    /// </summary>
    /// <exception cref="FormatException">Символ не входит в исходный алфавит.</exception>
    public string Encrypt(string plaintext)
    {
        var result = new StringBuilder(plaintext.Length);

        for (var i = 0; i < plaintext.Length; i++)
        {
            var ch = char.ToUpperInvariant(plaintext[i]);
            var idx = _original.IndexOf(ch);
            if (idx < 0)
                throw new FormatException(
                    $"Символ «{plaintext[i]}» (позиция {i}) не входит в исходный алфавит.");

            result.Append(_alphabets[i % _alphabets.Count][idx]);
        }

        return result.ToString();
    }

    /// <summary>
    /// Расшифрование: для каждого символа шифртекста в подстановочном алфавите ищется его номер,
    /// по которому из исходного алфавита извлекается символ открытого текста.
    /// </summary>
    /// <exception cref="FormatException">Символ не входит в подстановочный алфавит.</exception>
    public string Decrypt(string ciphertext)
    {
        var result = new StringBuilder(ciphertext.Length);

        for (var i = 0; i < ciphertext.Length; i++)
        {
            var ch = char.ToUpperInvariant(ciphertext[i]);
            var subAlphabet = _alphabets[i % _alphabets.Count];
            var idx = subAlphabet.IndexOf(ch);
            if (idx < 0)
                throw new FormatException(
                    $"Символ «{ciphertext[i]}» (позиция {i}) не входит в подстановочный алфавит № {i % _alphabets.Count + 1}.");

            result.Append(_original[idx]);
        }

        return result.ToString();
    }

    private void ValidateBijective()
    {
        foreach (var alphabet in _alphabets)
        {
            if (alphabet.Length != _original.Length)
                throw new InvalidOperationException(
                    "Длина подстановочного алфавита не совпадает с длиной исходного алфавита.");

            if (alphabet.Distinct().Count() != alphabet.Length)
                throw new InvalidOperationException(
                    "Подстановочный алфавит содержит повторяющиеся символы: расшифрование будет неоднозначным.");
        }
    }
}
