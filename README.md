# LyuVV.GlyphyBanner

[![CI](https://github.com/LyuVV/LyuVV.GlyphyBanner/actions/workflows/ci.yml/badge.svg)](https://github.com/LyuVV/LyuVV.GlyphyBanner/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/LyuVV.GlyphyBanner.svg)](https://www.nuget.org/packages/LyuVV.GlyphyBanner/)

![LyuVV.GlyphyBanner icon](icon.png)

A lightweight, dependency-free .NET library that renders text as six-row ASCII-art banners. It targets `netstandard2.0`, so it can be used from .NET Framework 4.6.1+, .NET Core 2.0+, and modern .NET.

## Installation

```dotnetcli
dotnet add package LyuVV.GlyphyBanner
```

## Usage

```csharp
using LyuVV.GlyphyBanner;

// Get the banner as a string.
string banner = GlyphyBanner.Render("Hi");

// Or write it directly to the console.
GlyphyBanner.Print("Hi");
```

Output:

```text
 _   _  _
| | | |(_)
| |_| || |
|  _  || |
|_| |_||_|
```

The built-in font supports A-Z, a-z, 0-9, common punctuation, brackets and operators. Unsupported characters are rendered as spaces. Line breaks in the input produce consecutive banners.

To write to any `TextWriter`, use `GlyphyBanner.Print(text, writer)`.

### Width-limited banners

Long banners can be wrapped so that each rendered row stays within a given width. Wrapping happens at glyph boundaries, so glyphs are never split. All original overloads keep their behavior; the width-limited API is additive.

```csharp
// Wrap to an explicit width of 60 characters.
string wrapped = GlyphyBanner.Render("A very long banner text", 60);
GlyphyBanner.Print("A very long banner text", 60);

// Wrap to the current console width (80 columns when unavailable).
GlyphyBanner.Print("A very long banner text", GlyphyBanner.UseConsoleWidth);

// Write a wrapped banner to any TextWriter.
using var writer = new StringWriter();
GlyphyBanner.Print("A very long banner text", writer, 60);
```

The sample app exposes the same feature through `--width` (use `0` for the console width):

```dotnetcli
dotnet run --project samples/LyuVV.GlyphyBanner.Sample -- "Hello, World!" --width 20
```

### Colors

Any `ConsoleColor` can be used as the foreground color. The color is encoded as ANSI escape sequences, so it works in modern terminals and is preserved when writing to a `TextWriter`.

```csharp
string colored = GlyphyBanner.Render("Hi", ConsoleColor.DarkCyan);
GlyphyBanner.Print("Hi", ConsoleColor.DarkCyan);

// Combine color with width limiting.
GlyphyBanner.Print("A very long banner text", 60, ConsoleColor.Green);
GlyphyBanner.Print("A very long banner text", writer, 60, ConsoleColor.Green);
```

The sample app accepts `--color`:

```dotnetcli
dotnet run --project samples/LyuVV.GlyphyBanner.Sample -- "Hello, World!" --color DarkCyan
```

## Repository layout

```text
src/LyuVV.GlyphyBanner/             NuGet library
samples/LyuVV.GlyphyBanner.Sample/  Console example
tests/LyuVV.GlyphyBanner.Tests/     xUnit tests
.github/workflows/                  CI and publish workflows
```

## Build and test

```dotnetcli
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release --collect:"XPlat Code Coverage"
```

Run the sample:

```dotnetcli
dotnet run --project samples/LyuVV.GlyphyBanner.Sample -- "Hello, World!"
```

## Publish to NuGet

Publishing uses [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) (OIDC), so no long-lived API key is stored.

One-time setup:

1. Sign in to nuget.org, open your account menu and select **Trusted Publishing**.
2. Add a policy with **Repository Owner** `LyuVV`, **Repository** `LyuVV.GlyphyBanner`, and **Workflow File** `publish.yml`. Leave **Environment** empty and scope the policy to the `LyuVV.GlyphyBanner*` package.
3. Add a GitHub repository secret named `NUGET_USER` containing your nuget.org profile name (not your email address).

After that, create a GitHub release with a version tag (for example `v1.0.0`). The `publish` workflow takes the version from the tag, runs the tests, packs the library, obtains a short-lived key through `NuGet/login@v1`, and pushes the package.

To pack locally:

```dotnetcli
dotnet pack src/LyuVV.GlyphyBanner/LyuVV.GlyphyBanner.csproj --configuration Release --output artifacts
```

## License

Released under the [MIT License](LICENSE).
