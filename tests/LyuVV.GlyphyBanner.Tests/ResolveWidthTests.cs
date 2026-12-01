using System.IO;
using Xunit;

namespace LyuVV.GlyphyBanner.Tests;

public class ResolveWidthTests
{
    [Fact]
    public void ResolveWidth_ExplicitWidth_ReturnsIt()
    {
        Assert.Equal(42, GlyphyBanner.ResolveWidth(42, () => throw new InvalidOperationException()));
    }

    [Fact]
    public void ResolveWidth_AutoWidth_UsesProvider()
    {
        Assert.Equal(100, GlyphyBanner.ResolveWidth(GlyphyBanner.UseConsoleWidth, () => 100));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void ResolveWidth_AutoWidth_WithNonPositiveWidth_UsesFallback(int width)
    {
        Assert.Equal(80, GlyphyBanner.ResolveWidth(GlyphyBanner.UseConsoleWidth, () => width));
    }

    [Fact]
    public void ResolveWidth_AutoWidth_WithIOException_UsesFallback()
    {
        Assert.Equal(80, GlyphyBanner.ResolveWidth(GlyphyBanner.UseConsoleWidth, () => throw new IOException()));
    }

    [Fact]
    public void ResolveWidth_AutoWidth_WithInvalidOperationException_UsesFallback()
    {
        Assert.Equal(80, GlyphyBanner.ResolveWidth(GlyphyBanner.UseConsoleWidth, () => throw new InvalidOperationException()));
    }

    [Fact]
    public void ResolveWidth_AutoWidth_WithPlatformNotSupportedException_UsesFallback()
    {
        Assert.Equal(80, GlyphyBanner.ResolveWidth(GlyphyBanner.UseConsoleWidth, () => throw new PlatformNotSupportedException()));
    }
}
