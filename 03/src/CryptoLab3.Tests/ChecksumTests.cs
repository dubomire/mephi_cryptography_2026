using System.Numerics;
using Xunit;

namespace CryptoLab3.Tests;

public class ChecksumTests
{
    [Fact]
    public void EmptyText_HashIsZero()
    {
        Assert.Equal(0u, Checksum.Xor32(""));
    }

    [Fact]
    public void SingleBlock_ReturnsThatWord()
    {
        // "ABCD" = байты 0x41 0x42 0x43 0x44, little-endian слово = 0x44434241
        Assert.Equal(0x44434241u, Checksum.Xor32("ABCD"));
    }

    [Fact]
    public void TwoIdenticalBlocks_XorIsZero()
    {
        Assert.Equal(0u, Checksum.Xor32("ABCDABCD"));
    }

    [Fact]
    public void RepeatedLetter_GivesLetterBlock()
    {
        Assert.Equal(0x41414141u, Checksum.Xor32("AAAA"));
    }

    [Fact]
    public void ShortText_PaddedWithZeroes()
    {
        // "A" = один байт 0x41 → слово 0x00000041
        Assert.Equal(0x41u, Checksum.Xor32("A"));
    }

    [Fact]
    public void Hash_MatchesXor32AsBigInteger()
    {
        Assert.Equal(new BigInteger(0x44434241u), Checksum.Hash("ABCD"));
    }

    [Fact]
    public void CyrillicText_Deterministic()
    {
        var h1 = Checksum.Xor32("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ");
        var h2 = Checksum.Xor32("ОСНОВЫ ЗАЩИТЫ ИНФОРМАЦИИ");
        Assert.Equal(h1, h2);
    }
}
