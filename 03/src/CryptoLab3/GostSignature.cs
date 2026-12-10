using System.Numerics;

namespace CryptoLab3;

/// <summary>Электронная подпись (r₁, s) по ГОСТ Р34.10-94.</summary>
public sealed record GostSignature(BigInteger R1, BigInteger S);
