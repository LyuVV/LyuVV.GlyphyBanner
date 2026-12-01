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

var rootCommand = new RootCommand("Renders text as an ASCII-art banner.")
{
    textArgument,
    widthOption
};

rootCommand.SetAction(parseResult => GlyphyBanner.Print(
    parseResult.GetValue(textArgument) ?? string.Empty,
    parseResult.GetValue(widthOption)));

return rootCommand.Parse(args).Invoke();
