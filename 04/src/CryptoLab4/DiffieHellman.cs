namespace CryptoLab4;

/// <summary>
/// Протокол Диффи-Хеллмана на эллиптических кривых.
/// Абоненты А и B совместно выбирают кривую E и точку G на ней.
/// Каждый выбирает своё секретное целое число (k₁, k₂), вычисляет
/// произведение k·G и передаёт его другому абоненту по открытому каналу.
/// Общий секрет: k₁·(k₂·G) = k₂·(k₁·G) = k₁·k₂·G.
/// </summary>
public static class DiffieHellman
{
    /// <summary>Открытое значение абонента: K = k·G (передаётся по незащищённому каналу).</summary>
    public static EllipticCurvePoint PublicValue(EllipticCurve curve, EllipticCurvePoint generator, long secret)
        => curve.Multiply(generator, secret);

    /// <summary>Общий секрет абонента: k·(K_другого) = k₁·k₂·G.</summary>
    public static EllipticCurvePoint SharedSecret(EllipticCurve curve, long secret, EllipticCurvePoint otherPublic)
        => curve.Multiply(otherPublic, secret);
}
