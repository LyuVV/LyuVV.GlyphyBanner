using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LyuVV.GlyphyBanner;

/// <summary>
/// Renders text as an ASCII-art banner using the built-in six-row font.
/// </summary>
public static class GlyphyBanner
{
    private static readonly string[] LineSeparators = { "\r\n", "\n", "\r" };
    private const int FallbackConsoleWidth = 80;

    /// <summary>
    /// The number of output rows produced for each line of text.
    /// </summary>
    public const int GlyphHeight = BannerFont.Height;

    /// <summary>
    /// A <c>maxWidth</c> value that makes the renderer use the current console width.
    /// </summary>
    public const int UseConsoleWidth = 0;

    /// <summary>
    /// Renders text as an ASCII-art banner.
    /// </summary>
    /// <param name="text">The text to render; line breaks are preserved.</param>
    /// <returns>A multiline string containing the rendered banner.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Render(string text)
    {
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        return RenderLines(SplitLines(text));
    }

    /// <summary>
    /// Renders text as an ASCII-art banner, wrapping long lines at glyph boundaries.
    /// </summary>
    /// <param name="text">The text to render; line breaks are preserved.</param>
    /// <param name="maxWidth">
    /// Maximum width of one rendered row in characters. A value less than or equal to
    /// <see cref="UseConsoleWidth"/> uses the current console width, or 80 columns when
    /// the console width is unavailable. A glyph wider than <paramref name="maxWidth"/>
    /// is kept intact on its own row.
    /// </param>
    /// <returns>A multiline string containing the wrapped banner.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static string Render(string text, int maxWidth)
    {
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        var width = ResolveWidth(maxWidth, () => Console.WindowWidth);
        return RenderLines(WrapLines(SplitLines(text), width));
    }

    /// <summary>
    /// Renders text as an ASCII-art banner in the specified foreground color.
    /// </summary>
    /// <param name="text">The text to render; line breaks are preserved.</param>
    /// <param name="color">The foreground color, encoded as ANSI escape sequences.</param>
    /// <returns>A colored multiline string containing the rendered banner.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static string Render(string text, ConsoleColor color)
    {
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        return WithColor(RenderLines(SplitLines(text)), color);
    }

    /// <summary>
    /// Renders a width-limited ASCII-art banner in the specified foreground color.
    /// </summary>
    /// <param name="text">The text to render; line breaks are preserved.</param>
    /// <param name="maxWidth">Maximum rendered row width; see <see cref="Render(string, int)"/>.</param>
    /// <param name="color">The foreground color, encoded as ANSI escape sequences.</param>
    /// <returns>A colored multiline string containing the rendered banner.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static string Render(string text, int maxWidth, ConsoleColor color)
    {
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        var width = ResolveWidth(maxWidth, () => Console.WindowWidth);
        return WithColor(RenderLines(WrapLines(SplitLines(text), width)), color);
    }

    /// <summary>
    /// Writes a rendered banner to <see cref="Console.Out"/>.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static void Print(string text) => Print(text, Console.Out);

    /// <summary>
    /// Writes a rendered banner to the specified writer.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="writer">The writer that receives the banner.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="writer"/> is <see langword="null"/>.
    /// </exception>
    public static void Print(string text, TextWriter writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.Write(Render(text));
    }

    /// <summary>
    /// Writes a width-limited banner to <see cref="Console.Out"/>.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="maxWidth">Maximum rendered row width; see <see cref="Render(string, int)"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static void Print(string text, int maxWidth) => Print(text, Console.Out, maxWidth);

    /// <summary>
    /// Writes a width-limited banner to the specified writer.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="writer">The writer that receives the banner.</param>
    /// <param name="maxWidth">Maximum rendered row width; see <see cref="Render(string, int)"/>.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="writer"/> is <see langword="null"/>.
    /// </exception>
    public static void Print(string text, TextWriter writer, int maxWidth)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.Write(Render(text, maxWidth));
    }

    /// <summary>
    /// Writes a colored banner to <see cref="Console.Out"/>.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="color">The foreground color.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static void Print(string text, ConsoleColor color) => Print(text, Console.Out, color);

    /// <summary>
    /// Writes a colored banner to the specified writer.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="writer">The writer that receives the banner.</param>
    /// <param name="color">The foreground color.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="writer"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static void Print(string text, TextWriter writer, ConsoleColor color)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.Write(Render(text, color));
    }

    /// <summary>
    /// Writes a colored, width-limited banner to <see cref="Console.Out"/>.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="maxWidth">Maximum rendered row width; see <see cref="Render(string, int)"/>.</param>
    /// <param name="color">The foreground color.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static void Print(string text, int maxWidth, ConsoleColor color) => Print(text, Console.Out, maxWidth, color);

    /// <summary>
    /// Writes a colored, width-limited banner to the specified writer.
    /// </summary>
    /// <param name="text">The text to render.</param>
    /// <param name="writer">The writer that receives the banner.</param>
    /// <param name="maxWidth">Maximum rendered row width; see <see cref="Render(string, int)"/>.</param>
    /// <param name="color">The foreground color.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="writer"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a defined console color.</exception>
    public static void Print(string text, TextWriter writer, int maxWidth, ConsoleColor color)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.Write(Render(text, maxWidth, color));
    }

    private static string WithColor(string banner, ConsoleColor color) =>
        AnsiColor.Foreground(color) + banner + AnsiColor.Reset;

    private static string[] SplitLines(string text) => text.Split(LineSeparators, StringSplitOptions.None);

    private static IEnumerable<string> WrapLines(IEnumerable<string> lines, int maxWidth)
    {
        foreach (var line in lines)
        {
            var chunk = new StringBuilder();
            var chunkWidth = 0;

            foreach (var character in line)
            {
                var glyphWidth = BannerFont.Get(character)[0].Length;

                if (chunkWidth > 0 && chunkWidth + glyphWidth > maxWidth)
                {
                    yield return chunk.ToString();
                    chunk.Clear();
                    chunkWidth = 0;
                }

                chunk.Append(character);
                chunkWidth += glyphWidth;
            }

            yield return chunk.ToString();
        }
    }

    private static string RenderLines(IEnumerable<string> lines)
    {
        var builder = new StringBuilder();

        foreach (var line in lines)
        {
            for (var row = 0; row < GlyphHeight; row++)
            {
                foreach (var character in line)
                    builder.Append(BannerFont.Get(character)[row]);

                builder.AppendLine();
            }
        }

        return builder.ToString();
    }

    internal static int ResolveWidth(int maxWidth, Func<int> consoleWidthProvider)
    {
        if (maxWidth > UseConsoleWidth)
            return maxWidth;

        try
        {
            var width = consoleWidthProvider();
            return width > 0 ? width : FallbackConsoleWidth;
        }
        catch (IOException)
        {
            return FallbackConsoleWidth;
        }
        catch (InvalidOperationException)
        {
            return FallbackConsoleWidth;
        }
        catch (PlatformNotSupportedException)
        {
            return FallbackConsoleWidth;
        }
    }
}
