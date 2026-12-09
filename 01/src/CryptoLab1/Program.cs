using CryptoLab1;

// ---------------------------------------------------------------------------
// Лабораторная работа № 1. Вариант № 3.
// Многоалфавитный шифр: подстановочные алфавиты № 1, № 2, № 5 (таблица 1.2).
// ---------------------------------------------------------------------------

// UTF-8 для корректного ввода/вывода кириллицы в консоли Windows.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

const string defaultText = "ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ";

// Исходный текст: берётся из аргумента командной строки, иначе вводится
// с консоли, при пустом вводе используется текст по умолчанию (по аналогии
// с примером из задания).
string text;
if (args.Length > 0)
{
    text = args[0];
}
else
{
    Console.Write("Введите текст для шифрования (Enter - использовать текст по умолчанию): ");
    var input = Console.ReadLine();
    text = string.IsNullOrWhiteSpace(input) ? defaultText : input;
}

var cipher = new PolyalphabeticCipher(RussianAlphabet.Original, RussianAlphabet.Substitutions);

try
{
    var ciphertext = cipher.Encrypt(text);
    var decrypted = cipher.Decrypt(ciphertext);
    var restored = decrypted == text;

    Console.WriteLine();
    Console.WriteLine("Лабораторная работа № 1. Вариант № 3");
    Console.WriteLine("Многоалфавитный шифр (подстановочные алфавиты № 1, № 2, № 5, таблица 1.2), период r = 3");
    Console.WriteLine();
    Console.WriteLine($"Исходный текст:       {text}");
    Console.WriteLine($"Криптограмма:         {ciphertext}");
    Console.WriteLine($"Расшифрованный текст: {decrypted}");
    Console.WriteLine($"Текст восстановлен:   {(restored ? "да" : "нет")}");
}
catch (FormatException ex)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
    Console.Error.WriteLine("Текст должен быть набран русским алфавитом (буквы А–Я с Ё и пробел).");
}
