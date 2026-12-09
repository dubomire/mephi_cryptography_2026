namespace CryptoLab2;

/// <summary>
/// Сгенерированные ключи RSA и вспомогательные величины.
/// (e, n) — открытый ключ; (d, n) — секретный ключ; p, q не публикуются.
/// </summary>
public sealed record RsaKeys(long P, long Q, long N, long Phi, long E, long D)
{
    public override string ToString()
        => $"p = {P}, q = {Q}, n = {N}, φ(n) = {Phi}, e = {E}, d = {D}";
}
