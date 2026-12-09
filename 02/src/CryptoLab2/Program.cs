using CryptoLab2;

// ---------------------------------------------------------------------------
// Лабораторная работа № 2. Вариант № 11.
// Криптосистема RSA: p = 241, q = 307 (таблица 4.1).
// ---------------------------------------------------------------------------

// UTF-8 для корректного ввода/вывода кириллицы в консоли Windows.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// Параметры варианта № 11 (таблица 4.1 задания).
const long p = 241;
const long q = 307;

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
    Console.Write("Введите текст для шифрования (Enter - использовать текст по умолчанию): ");
    var input = Console.ReadLine();
    text = string.IsNullOrWhiteSpace(input) ? defaultText : input;
}

try
{
    // 1. Генерация ключей на основе p и q (e - минимально возможное, d - по расширенному Евклиду).
    var keys = RsaKeyGenerator.Generate(p, q);

    // 2. Проверка взаимной простоты e и φ(n) (задание п. 4).
    var coprime = RsaKeyGenerator.AreCoprime(keys.E, keys.Phi);

    // 3. Шифрование открытым ключом (e, n): c_i = m_i^e mod n.
    var ciphertext = RsaCipher.Encrypt(text, keys.E, keys.N);

    // 4. Расшифрование секретным ключом (d, n): m_i = c_i^d mod n.
    var decrypted = RsaCipher.Decrypt(ciphertext, keys.D, keys.N);
    var restored = decrypted == text;

    // 5. Вывод ключей и зашифрованного текста (задание п. 3).
    Console.WriteLine();
    Console.WriteLine("Лабораторная работа № 2. Вариант № 11. Криптосистема RSA");
    Console.WriteLine();
    Console.WriteLine($"Секретные параметры:        p = {keys.P}, q = {keys.Q}");
    Console.WriteLine($"Модуль:                     n = {keys.N}");
    Console.WriteLine($"Функция Эйлера:             φ(n) = {keys.Phi}");
    Console.WriteLine($"Открытый ключ  (шифрование):  e = {keys.E}");
    Console.WriteLine($"Секретный ключ (расшифрование): d = {keys.D}");
    Console.WriteLine($"Проверка: НОД(e, φ(n)) = 1:   {(coprime ? "да" : "нет")}");
    Console.WriteLine();
    Console.WriteLine($"Исходный текст:       {text}");
    Console.WriteLine($"Криптограмма (cᵢ):    {string.Join(" ", ciphertext)}");
    Console.WriteLine($"Расшифрованный текст: {decrypted}");
    Console.WriteLine($"Текст восстановлен:   {(restored ? "да" : "нет")}");
}
catch (Exception ex)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
}
