using System.CommandLine;
using LyuVV.GlyphyBanner;

var textArgument = new Argument<string>("text")
{
    Description = "Text to render as an ASCII-art banner.",
    DefaultValueFactory = _ => "Hello, World!"
};

var rootCommand = new RootCommand("Renders text as an ASCII-art banner.")
{
    textArgument
};

rootCommand.SetAction(parseResult => GlyphyBanner.Print(parseResult.GetValue(textArgument) ?? string.Empty));

return rootCommand.Parse(args).Invoke();
