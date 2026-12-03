using System;

namespace LyuVV.GlyphyBanner;

/// <summary>
/// ANSI SGR foreground codes for console colors.
/// </summary>
internal static class AnsiColor
{
    internal const string Reset = "\u001b[0m";

    internal static string Foreground(ConsoleColor color) => color switch
    {
        ConsoleColor.Black => "\u001b[30m",
        ConsoleColor.DarkBlue => "\u001b[34m",
        ConsoleColor.DarkGreen => "\u001b[32m",
        ConsoleColor.DarkCyan => "\u001b[36m",
        ConsoleColor.DarkRed => "\u001b[31m",
        ConsoleColor.DarkMagenta => "\u001b[35m",
        ConsoleColor.DarkYellow => "\u001b[33m",
        ConsoleColor.Gray => "\u001b[37m",
        ConsoleColor.DarkGray => "\u001b[90m",
        ConsoleColor.Blue => "\u001b[94m",
        ConsoleColor.Green => "\u001b[92m",
        ConsoleColor.Cyan => "\u001b[96m",
        ConsoleColor.Red => "\u001b[91m",
        ConsoleColor.Magenta => "\u001b[95m",
        ConsoleColor.Yellow => "\u001b[93m",
        ConsoleColor.White => "\u001b[97m",
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Unknown console color.")
    };
}
