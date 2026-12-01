using System.IO;
using Xunit;

namespace LyuVV.GlyphyBanner.Tests;

public class GlyphyBannerTests
{
    private static readonly string[] LineSeparators = { "\r\n", "\n", "\r" };

    private const string SupportedCharacters =
        " ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789" +
        "!.,:?'\"`_()[]{}<>+-*=#%/\\|^~@&$";

    public static TheoryData<char> Characters
    {
        get
        {
            var data = new TheoryData<char>();
            foreach (var character in SupportedCharacters)
                data.Add(character);

            return data;
        }
    }

    [Fact]
    public void Render_KnownText_ProducesExpectedBanner()
    {
        var expected = string.Join("\n",
            " _   _  _ ",
            "| | | |(_)",
            "| |_| || |",
            "|  _  || |",
            "|_| |_||_|",
            new string(' ', 10)) + "\n";

        Assert.Equal(expected, Normalize(GlyphyBanner.Render("Hi")));
    }

    [Fact]
    public void Render_NullText_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Render(null!));
    }

    [Fact]
    public void Render_EmptyText_ProducesSixEmptyRows()
    {
        var expected = string.Concat(System.Linq.Enumerable.Repeat("\n", GlyphyBanner.GlyphHeight));

        Assert.Equal(expected, Normalize(GlyphyBanner.Render(string.Empty)));
    }

    [Fact]
    public void Render_UnsupportedCharacter_FallsBackToSpace()
    {
        Assert.Equal(GlyphyBanner.Render(" "), GlyphyBanner.Render("Ж"));
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\n")]
    [InlineData("\r")]
    public void Render_LineBreaks_ProduceSeparateBanners(string lineBreak)
    {
        var expected = GlyphyBanner.Render("A") + GlyphyBanner.Render("B");

        Assert.Equal(expected, GlyphyBanner.Render("A" + lineBreak + "B"));
    }

    [Theory]
    [MemberData(nameof(Characters))]
    public void Render_SupportedCharacter_ProducesSixEquallySizedRows(char character)
    {
        var lines = SplitLines(GlyphyBanner.Render(character.ToString()));

        Assert.Equal(GlyphyBanner.GlyphHeight + 1, lines.Length);
        Assert.True(lines[0].Length > 0);
        Assert.All(lines.Take(GlyphyBanner.GlyphHeight), line => Assert.Equal(lines[0].Length, line.Length));
    }

    [Fact]
    public void Print_WithWriter_WritesRenderedBanner()
    {
        using var writer = new StringWriter();

        GlyphyBanner.Print("Hi", writer);

        Assert.Equal(GlyphyBanner.Render("Hi"), writer.ToString());
    }

    [Fact]
    public void Print_WithNullWriter_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Print("Hi", null!));
    }

    [Fact]
    public void Print_WithoutWriter_WritesToConsole()
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);

            GlyphyBanner.Print("Hi");
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Equal(GlyphyBanner.Render("Hi"), writer.ToString());
    }

    private static string Normalize(string value) => value.Replace("\r\n", "\n");

    private static string[] SplitLines(string value) => value.Split(LineSeparators, StringSplitOptions.None);
}
