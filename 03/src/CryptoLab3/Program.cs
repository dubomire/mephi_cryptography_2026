using System.Numerics;
using CryptoLab3;

// ---------------------------------------------------------------------------
// Лабораторная работа № 3. Вариант № 3.
// Электронная подпись ГОСТ Р34.10-94.
// Контрольная сумма (вариант 3): XOR 32-битных блоков текста.
// ---------------------------------------------------------------------------

// UTF-8 для корректного ввода/вывода кириллицы в консоли Windows.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

const string defaultText = "ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ";

// Исходный текст: берётся из аргумента командной строки, иначе вводится
// с консоли, при пустом вводе используется текст по умолчанию.
string text;
if (args.Length > 0)
{
    text = args[0];
}
else
{
    Console.Write("Введите текст для подписания (Enter - использовать текст по умолчанию): ");
    var input = Console.ReadLine();
    text = string.IsNullOrWhiteSpace(input) ? defaultText : input;
}

try
{
    // 1. Генерация параметров ГОСТ Р34.10-94 (p, q, a) и ключей (x, y).
    Console.WriteLine("Генерация параметров и ключей (512-битные простые)...");
    var parameters = GostParameters.Generate();
    var keys = GostKeys.Generate(parameters);

    // 2. Выработка электронной подписи (r₁, s).
    var signature = GostSignatureScheme.Sign(text, parameters, keys);

    // 3. Проверка подписи: целостный документ, изменённый документ,
    //    изменённая подпись (задание п. 5).
    var checkIntact = GostSignatureScheme.Verify(text, signature, parameters, keys.Y);

    var alteredText = text + " "; // внесены изменения (дописан пробел)
    var checkAlteredText = GostSignatureScheme.Verify(alteredText, signature, parameters, keys.Y);

    var forgedR1 = signature with { R1 = signature.R1 + 1 }; // изменён r₁
    var checkForgedR1 = GostSignatureScheme.Verify(text, forgedR1, parameters, keys.Y);

    var forgedS = signature with { S = signature.S + 1 };    // изменён s
    var checkForgedS = GostSignatureScheme.Verify(text, forgedS, parameters, keys.Y);

    // 4. Вывод результатов.
    var hash = Checksum.Hash(text);

    Console.WriteLine();
    Console.WriteLine("Лабораторная работа № 3. Вариант № 3. Электронная подпись ГОСТ Р34.10-94");
    Console.WriteLine();

    Console.WriteLine("Параметры системы (не секретные):");
    Console.WriteLine($"  p = {parameters.P}");
    Console.WriteLine($"  q = {parameters.Q}");
    Console.WriteLine($"  a = {parameters.A}");
    Console.WriteLine($"  проверки: q | (p−1): {(parameters.P - 1) % parameters.Q == 0}, a^q mod p = 1: {BigInteger.ModPow(parameters.A, parameters.Q, parameters.P) == 1}");
    Console.WriteLine();

    Console.WriteLine("Ключи:");
    Console.WriteLine($"  x (секретный)              = {keys.X}");
    Console.WriteLine($"  y = a^x mod p (открытый)   = {keys.Y}");
    Console.WriteLine();

    Console.WriteLine("Контрольная сумма (вариант 3: XOR 32-битных блоков):");
    Console.WriteLine($"  H(m) = {hash} = 0x{(uint)hash:x8}");
    Console.WriteLine();

    Console.WriteLine($"Исходный текст: {text}");
    Console.WriteLine();
    Console.WriteLine("Электронная подпись (r₁, s):");
    Console.WriteLine($"  r₁ = {signature.R1}");
    Console.WriteLine($"  s  = {signature.S}");
    Console.WriteLine();

    Console.WriteLine("Проверка подписи:");
    Console.WriteLine($"  Документ целостен:                {Status(checkIntact)}");
    Console.WriteLine($"  Изменён документ (добавлен пробел): {Status(checkAlteredText)}  ({checkAlteredText.Reason})");
    Console.WriteLine($"  Изменена подпись (r₁ → r₁ + 1):     {Status(checkForgedR1)}  ({checkForgedR1.Reason})");
    Console.WriteLine($"  Изменена подпись (s  → s  + 1):     {Status(checkForgedS)}  ({checkForgedS.Reason})");

    static string Status(VerifyResult r) => r.IsValid ? "подпись ДЕЙСТВИТЕЛЬНА" : "подпись НЕДЕЙСТВИТЕЛЬНА";
}
catch (Exception ex)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
}
