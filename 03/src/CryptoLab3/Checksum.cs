using System.Numerics;
using System.Text;

namespace CryptoLab3;

/// <summary>
/// Контрольная сумма (хэш-значение) для ЭЦП ГОСТ Р34.10-94.
/// Вариант № 3: разбиение исходного текста на блоки по 32 бита
/// и выполнение над ними операции сложения по модулю 2 (XOR всех блоков).
/// Байты текста — UTF-8; блок из 4 байт (little-endian), неполный последний
/// блок дополняется нулями. Результат — 32-битное число.
/// </summary>
public static class Checksum
{
    public static uint Xor32(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        uint xor = 0;

        for (var i = 0; i < bytes.Length; i += 4)
        {
            uint word = 0;
            for (var b = 0; b < 4; b++)
            {
                var value = (i + b < bytes.Length) ? bytes[i + b] : (byte)0;
                word |= (uint)value << (8 * b); // little-endian
            }

            xor ^= word;
        }

        return xor;
    }

    /// <summary>Хэш-значение как целое число для использования в формулах ГОСТ Р34.10-94.</summary>
    public static BigInteger Hash(string text)
    {
        return Xor32(text);
    }
}
