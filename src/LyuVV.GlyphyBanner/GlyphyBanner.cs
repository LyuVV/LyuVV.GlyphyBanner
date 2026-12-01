using System;
using System.IO;
using System.Text;

namespace LyuVV.GlyphyBanner;

/// <summary>
/// Renders text as an ASCII-art banner using the built-in six-row font.
/// </summary>
public static class GlyphyBanner
{
    private static readonly string[] LineSeparators = { "\r\n", "\n", "\r" };

    /// <summary>
    /// The number of output rows produced for each line of text.
    /// </summary>
    public const int GlyphHeight = BannerFont.Height;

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

        var builder = new StringBuilder();

        foreach (var line in text.Split(LineSeparators, StringSplitOptions.None))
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
}
