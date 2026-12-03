using System;
using System.IO;
using Xunit;

namespace LyuVV.GlyphyBanner.Tests;

public class ColorTests
{
    public static TheoryData<ConsoleColor, string> Colors => new()
    {
        { ConsoleColor.Black, "\u001b[30m" },
        { ConsoleColor.DarkBlue, "\u001b[34m" },
        { ConsoleColor.DarkGreen, "\u001b[32m" },
        { ConsoleColor.DarkCyan, "\u001b[36m" },
        { ConsoleColor.DarkRed, "\u001b[31m" },
        { ConsoleColor.DarkMagenta, "\u001b[35m" },
        { ConsoleColor.DarkYellow, "\u001b[33m" },
        { ConsoleColor.Gray, "\u001b[37m" },
        { ConsoleColor.DarkGray, "\u001b[90m" },
        { ConsoleColor.Blue, "\u001b[94m" },
        { ConsoleColor.Green, "\u001b[92m" },
        { ConsoleColor.Cyan, "\u001b[96m" },
        { ConsoleColor.Red, "\u001b[91m" },
        { ConsoleColor.Magenta, "\u001b[95m" },
        { ConsoleColor.Yellow, "\u001b[93m" },
        { ConsoleColor.White, "\u001b[97m" }
    };

    [Theory]
    [MemberData(nameof(Colors))]
    public void Render_WithColor_WrapsBannerInAnsiCodes(ConsoleColor color, string code)
    {
        Assert.Equal(code + GlyphyBanner.Render("Hi") + "\u001b[0m", GlyphyBanner.Render("Hi", color));
    }

    [Fact]
    public void Render_WithUndefinedColor_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GlyphyBanner.Render("Hi", (ConsoleColor)123));
    }

    [Fact]
    public void Render_WithNullTextAndColor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Render(null!, ConsoleColor.Red));
    }

    [Fact]
    public void Render_WithWidthAndColor_CombinesBoth()
    {
        var expected = "\u001b[92m" + GlyphyBanner.Render("Hello", 15) + "\u001b[0m";

        Assert.Equal(expected, GlyphyBanner.Render("Hello", 15, ConsoleColor.Green));
    }

    [Fact]
    public void Render_WithNullTextWidthAndColor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Render(null!, 20, ConsoleColor.Red));
    }

    [Fact]
    public void Print_WithWriterAndColor_WritesColoredBanner()
    {
        using var writer = new StringWriter();

        GlyphyBanner.Print("Hi", writer, ConsoleColor.Cyan);

        Assert.Equal(GlyphyBanner.Render("Hi", ConsoleColor.Cyan), writer.ToString());
    }

    [Fact]
    public void Print_WithNullWriterAndColor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Print("Hi", null!, ConsoleColor.Cyan));
    }

    [Fact]
    public void Print_WithWidthWriterAndColor_WritesColoredBanner()
    {
        using var writer = new StringWriter();

        GlyphyBanner.Print("Hello", writer, 15, ConsoleColor.Yellow);

        Assert.Equal(GlyphyBanner.Render("Hello", 15, ConsoleColor.Yellow), writer.ToString());
    }

    [Fact]
    public void Print_WithNullWriterWidthAndColor_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Print("Hi", null!, 20, ConsoleColor.Yellow));
    }

    [Fact]
    public void Print_WithColor_WritesToConsole()
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);

            GlyphyBanner.Print("Hi", ConsoleColor.Magenta);
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Equal(GlyphyBanner.Render("Hi", ConsoleColor.Magenta), writer.ToString());
    }

    [Fact]
    public void Print_WithWidthAndColor_WritesToConsole()
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);

            GlyphyBanner.Print("Hello", 15, ConsoleColor.Blue);
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Equal(GlyphyBanner.Render("Hello", 15, ConsoleColor.Blue), writer.ToString());
    }

    [Fact]
    public void Print_WithUndefinedColor_ThrowsArgumentOutOfRangeException()
    {
        using var writer = new StringWriter();

        Assert.Throws<ArgumentOutOfRangeException>(() => GlyphyBanner.Print("Hi", writer, (ConsoleColor)123));
    }
}
