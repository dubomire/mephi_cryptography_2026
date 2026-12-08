namespace CryptoLab1;

/// <summary>
/// Алфавиты для варианта № 3 лабораторной работы № 1: многоалфавитный шифр
/// с подстановочными алфавитами № 1, № 2, № 5 (таблица 1.2, русские алфавиты).
/// </summary>
public static class RussianAlphabet
{
    /// <summary>
    /// Исходный алфавит Z34: 33 буквы русского алфавита (с «Ё») и пробел.
    /// Номер символа в таблице 1.2 = индекс в строке + 1.
    /// </summary>
    public static readonly string Original = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ ";

    /// <summary>Подстановочный алфавит № 1 (рус.). Символ на позиции i заменяет Original[i].</summary>
    public static readonly string Substitution1 = "БЮГЫЕЬЗШЙЦЛФНТПРСОУМХКЧИЩЖЪДЭВЯ АЁ";

    /// <summary>
    /// Подстановочный алфавит № 2 (рус.).
    /// Оговорка: в исходной Markdown-версии таблицы 1.2 позиции 19 и 20 содержали пробел (дубликат);
    /// для обеспечения взаимной однозначности позиции 20 поставлена буква «Я» (согласовано).
    /// </summary>
    public static readonly string Substitution2 = "СОУМКХИЧЩЖЪДЭВАБЮГ ЯЕЬЗШЙЦЁФНТПРЫЛ";

    /// <summary>Подстановочный алфавит № 5 (рус.). Символ на позиции i заменяет Original[i].</summary>
    public static readonly string Substitution5 = "МНОПРСТУФХЦЧШЩЪЬЫЭЮЯ АБВГДЕЁЖЗИЙКЛ";

    /// <summary>Все подстановочные алфавиты варианта в порядке циклического использования: № 1, № 2, № 5.</summary>
    public static readonly IReadOnlyList<string> Substitutions = new[]
    {
        Substitution1,
        Substitution2,
        Substitution5
    };

    /// <summary>Проверяет, что каждый символ алфавита уникален (биективность подстановки).</summary>
    public static bool IsBijective(string alphabet)
    {
        return alphabet.Length == Original.Length && alphabet.Distinct().Count() == Original.Length;
    }
}
