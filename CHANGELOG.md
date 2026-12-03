# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.0] - 2026-12-03

### Added

- Foreground color support via `ConsoleColor` overloads of `Render` and `Print`, encoded as ANSI escape sequences.
- Color and width can be combined in a single call.
- `--color` option in the sample app.

All existing overloads keep their original behavior.

## [1.1.0] - 2026-12-01

### Added

- Optional width-limited rendering via `Render(text, maxWidth)` and `Print(text, writer, maxWidth)`.
- `UseConsoleWidth` wraps banners to the console width, with a fallback of 80 columns.
- `--width` option in the sample app.
- Package icon for NuGet Package Manager and nuget.org.

All existing overloads keep their original behavior.

## [1.0.0] - 2026-12-01

### Added

- Initial release of `GlyphyBanner.Render` and `GlyphyBanner.Print`.
- Built-in font with letters, digits, punctuation, brackets and operators.
- Console sample with command-line argument parsing.
- xUnit test suite with code coverage collection.
- GitHub Actions workflows for CI and NuGet publishing via Trusted Publishing (OIDC).
