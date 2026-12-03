using System.CommandLine;
using LyuVV.GlyphyBanner;

var textArgument = new Argument<string>("text")
{
    Description = "Text to render as an ASCII-art banner.",
    DefaultValueFactory = _ => "Hello, World!"
};

var widthOption = new Option<int>("--width")
{
    Description = "Maximum banner width in characters (0 = console width).",
    DefaultValueFactory = _ => 0
};

var colorOption = new Option<ConsoleColor?>("--color")
{
    Description = "Foreground color, for example Red, Green or DarkCyan."
};

var rootCommand = new RootCommand("Renders text as an ASCII-art banner.")
{
    textArgument,
    widthOption,
    colorOption
};

rootCommand.SetAction(parseResult =>
{
    var text = parseResult.GetValue(textArgument) ?? string.Empty;
    var width = parseResult.GetValue(widthOption);
    var color = parseResult.GetValue(colorOption);

    if (color.HasValue)
        GlyphyBanner.Print(text, width, color.Value);
    else
        GlyphyBanner.Print(text, width);
});

return rootCommand.Parse(args).Invoke();
