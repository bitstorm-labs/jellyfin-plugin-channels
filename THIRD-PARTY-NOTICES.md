# Third-party notices

Channels is MIT-licensed (see [LICENSE](LICENSE)). The release zip contains
only `Jellyfin.Plugin.Channels.dll` and `Jellyfin.Plugin.Channels.Core.dll`;
no third-party code or data ships inside it. The plugin builds on the projects
below. Each keeps its own license, and none of them endorses this plugin.

## Software

| Project | How Channels uses it | License |
|---|---|---|
| [Jellyfin](https://github.com/jellyfin/jellyfin) | Host server; the plugin compiles against the `Jellyfin.Controller` package (12.1.0) and runs inside Jellyfin | GPL-2.0 |
| [.NET](https://github.com/dotnet/runtime) and [ASP.NET Core](https://github.com/dotnet/aspnetcore) | Runtime and web framework, provided by the Jellyfin server | MIT |

Used only to build and test (not shipped): [xUnit.net](https://github.com/xunit/xunit)
(`xunit`, `xunit.runner.visualstudio`; Apache-2.0),
[coverlet](https://github.com/coverlet-coverage/coverlet) (`coverlet.collector`; MIT),
[Microsoft.NET.Test.Sdk](https://github.com/microsoft/vstest) (MIT).

CI uses these GitHub Actions, all MIT-licensed and pinned to commit SHAs:
[actions/checkout](https://github.com/actions/checkout),
[actions/setup-dotnet](https://github.com/actions/setup-dotnet),
[actions/create-github-app-token](https://github.com/actions/create-github-app-token),
[actions/upload-artifact](https://github.com/actions/upload-artifact),
[actions/download-artifact](https://github.com/actions/download-artifact),
[softprops/action-gh-release](https://github.com/softprops/action-gh-release) and
[dependabot/fetch-metadata](https://github.com/dependabot/fetch-metadata).

## Artwork

The channel logos in `src/Jellyfin.Plugin.Channels/Logos/` were drawn for this
project as hand-written SVG (the PNGs are rendered from them). They contain no
third-party artwork or fonts and are covered by this repository's MIT license.

## Data and services

Channels makes no network requests of its own. Everything it schedules comes
from your Jellyfin library, and titles, genres and runtimes are the metadata
Jellyfin already stores (often from [TMDB](https://www.themoviedb.org/) or
[TheTVDB](https://thetvdb.com/) through Jellyfin's own providers). This product
uses that metadata but is not endorsed or certified by TMDB or TheTVDB.
