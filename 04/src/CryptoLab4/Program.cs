using CryptoLab4;

// ---------------------------------------------------------------------------
// Лабораторная работа № 4. Вариант № 9.
// Протокол Диффи-Хеллмана на эллиптических кривых.
// Кривая E97(2, 3), точка G(3, 6), секреты k₁ = 12, k₂ = 6 (таблица 8.1).
// ---------------------------------------------------------------------------

// UTF-8 для корректного вывода кириллицы в консоли Windows.
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// Исходные данные варианта № 9 (таблица 8.1).
const long a = 2, b = 3, p = 97;
var g = new EllipticCurvePoint(3, 6, false);
const long k1 = 12, k2 = 6;

try
{
    // 1. Кривая Ep(a, b) с проверкой корректности по формуле (8.2).
    var curve = new EllipticCurve(a, b, p);
    var check82 = EllipticCurve.Mod(4 * a * a * a + 27 * b * b, p);

    // 2. Проверка принадлежности точки G кривой.
    var onCurve = curve.ContainsPoint(g);

    // 3. Открытые значения абонентов: K_A = k₁·G, K_B = k₂·G.
    var ka = DiffieHellman.PublicValue(curve, g, k1);
    var kb = DiffieHellman.PublicValue(curve, g, k2);

    // 4. Общий секрет: k₁·K_B = k₂·K_A = k₁·k₂·G.
    var sharedA = DiffieHellman.SharedSecret(curve, k1, kb);
    var sharedB = DiffieHellman.SharedSecret(curve, k2, ka);
    var keyEquals = sharedA == sharedB;

    Console.WriteLine();
    Console.WriteLine("Лабораторная работа № 4. Вариант № 9. Протокол Диффи-Хеллмана на эллиптических кривых");
    Console.WriteLine();

    Console.WriteLine("Исходные данные (таблица 8.1):");
    Console.WriteLine($"  эллиптическая кривая: y² = x³ + {a}·x + {b} (mod {p})");
    Console.WriteLine($"  точка G = {g}");
    Console.WriteLine($"  секрет абонента А: k₁ = {k1}; секрет абонента B: k₂ = {k2}");
    Console.WriteLine();

    Console.WriteLine("Проверка кривой (задание п. 2):");
    Console.WriteLine($"  (8.2) 4·a³ + 27·b² mod p = {check82} ≠ 0 → кривая корректна: {(curve.IsValid() ? "да" : "нет")}");
    Console.WriteLine($"  точка G лежит на кривой: {(onCurve ? "да" : "нет")}");
    Console.WriteLine();

    Console.WriteLine("Открытые значения, передаваемые по каналу:");
    Console.WriteLine($"  А → B: K_A = k₁·G = {ka}");
    Console.WriteLine($"  B → A: K_B = k₂·G = {kb}");
    Console.WriteLine();

    Console.WriteLine("Вычисление общего секрета:");
    Console.WriteLine($"  абонент А: K = k₁·K_B = {sharedA}");
    Console.WriteLine($"  абонент B: K = k₂·K_A = {sharedB}");
    Console.WriteLine($"  координаты совпадают у обоих абонентов: {(keyEquals ? "да" : "нет")}");
    Console.WriteLine();

    Console.WriteLine("Использование общего секрета:");
    Console.WriteLine($"  общая точка: {sharedA}");
    Console.WriteLine($"  одна координата как ключ симметричного шифрования: X = {sharedA.X}");
}
catch (Exception ex)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine($"Ошибка: {ex.Message}");
}
