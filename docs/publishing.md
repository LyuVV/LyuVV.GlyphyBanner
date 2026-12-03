# Publishing to NuGet

Maintainer guide for releasing new versions of `LyuVV.GlyphyBanner`. Users of the package do not need this document.

## One-time setup

Publishing uses [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) (OIDC), so no long-lived API key is stored.

1. Sign in to nuget.org, open your account menu and select **Trusted Publishing**.
2. Add a policy with **Repository Owner** `LyuVV`, **Repository** `LyuVV.GlyphyBanner`, and **Workflow File** `publish.yml`. Leave **Environment** empty and scope the policy to the `LyuVV.GlyphyBanner*` package.
3. Add a GitHub repository secret named `NUGET_USER` containing your nuget.org profile name (not your email address).

## Release a new version

1. Update `<Version>` in `src/LyuVV.GlyphyBanner/LyuVV.GlyphyBanner.csproj` and add the release notes to `CHANGELOG.md` (the format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and [Semantic Versioning](https://semver.org/spec/v2.0.0.html)).
2. Commit and push the changes to `main`.
3. Create an annotated tag and push it:

   ```dotnetcli
   git tag -a vX.Y.Z -m "Release vX.Y.Z"
   git push origin vX.Y.Z
   ```

4. Create a GitHub Release from that tag. The `publish` workflow takes the version from the tag, runs the tests, packs the library, obtains a short-lived key through [`NuGet/login@v1`](https://github.com/NuGet/login), and pushes the package to nuget.org.

## Pack locally

```dotnetcli
dotnet pack src/LyuVV.GlyphyBanner/LyuVV.GlyphyBanner.csproj --configuration Release --output artifacts
```

The package and symbol package are written to `artifacts/`, which is excluded from Git.
