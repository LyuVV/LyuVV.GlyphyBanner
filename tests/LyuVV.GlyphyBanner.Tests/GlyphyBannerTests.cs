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

    [Fact]
    public void Render_WithSufficientWidth_MatchesUnwrappedBanner()
    {
        Assert.Equal(GlyphyBanner.Render("Hi"), GlyphyBanner.Render("Hi", 100));
    }

    [Fact]
    public void Render_WithSmallWidth_WrapsAtGlyphBoundaries()
    {
        Assert.Equal(GlyphyBanner.Render("He") + GlyphyBanner.Render("llo"), GlyphyBanner.Render("Hello", 15));
    }

    [Fact]
    public void Render_WithGlyphWiderThanLimit_KeepsGlyphIntact()
    {
        Assert.Equal(GlyphyBanner.Render("W"), GlyphyBanner.Render("W", 1));
    }

    [Fact]
    public void Render_WithWidth_HandlesMultipleInputLines()
    {
        Assert.Equal(
            GlyphyBanner.Render("A", 10) + GlyphyBanner.Render("B", 10),
            GlyphyBanner.Render("A\nB", 10));
    }

    [Fact]
    public void Render_WithAutoWidth_UsesConsoleWidth()
    {
        var text = new string('W', 20);

        Assert.Equal(GlyphyBanner.Render(text, SafeConsoleWidth), GlyphyBanner.Render(text, GlyphyBanner.UseConsoleWidth));
    }

    [Fact]
    public void Render_WithNullTextAndWidth_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Render(null!, 20));
    }

    [Fact]
    public void Print_WithWidth_WritesWrappedBanner()
    {
        using var writer = new StringWriter();

        GlyphyBanner.Print("Hello", writer, 15);

        Assert.Equal(GlyphyBanner.Render("Hello", 15), writer.ToString());
    }

    [Fact]
    public void Print_WithWidth_WritesToConsole()
    {
        var original = Console.Out;
        using var writer = new StringWriter();
        try
        {
            Console.SetOut(writer);

            GlyphyBanner.Print("Hello", 15);
        }
        finally
        {
            Console.SetOut(original);
        }

        Assert.Equal(GlyphyBanner.Render("Hello", 15), writer.ToString());
    }

    [Fact]
    public void Print_WithNullWriterAndWidth_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => GlyphyBanner.Print("Hi", null!, 20));
    }

    private static int SafeConsoleWidth
    {
        get
        {
            try
            {
                var width = Console.WindowWidth;
                return width > 0 ? width : 80;
            }
            catch (IOException)
            {
                return 80;
            }
            catch (InvalidOperationException)
            {
                return 80;
            }
            catch (PlatformNotSupportedException)
            {
                return 80;
            }
        }
    }

    private static string Normalize(string value) => value.Replace("\r\n", "\n");

    private static string[] SplitLines(string value) => value.Split(LineSeparators, StringSplitOptions.None);
}
