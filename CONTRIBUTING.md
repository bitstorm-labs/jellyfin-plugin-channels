# Contributing

Thanks for helping. Bug reports, fixes and ideas are all welcome.

## Reporting a bug

Open an [issue](https://github.com/bitstorm-labs/jellyfin-plugin-channels/issues/new/choose) with your plugin and Jellyfin versions, how
Jellyfin is installed (Docker, Linux package, Windows…), the channel's
definition if it matters (dayparts, blocks, time zone), and the
`Jellyfin.Plugin.Channels` lines from the Jellyfin log. Please remove your
server address and any API keys before posting.

## Code changes

1. Fork, branch, and keep the change focused on one thing.
2. Build and test. Core and its tests need the .NET 9 SDK or runtime; the plugin
   shell needs the .NET 10 SDK (`Jellyfin.Controller` 12.1.0 is net10.0 only):
   ```bash
   dotnet test tests/Jellyfin.Plugin.Channels.Core.Tests
   dotnet build src/Jellyfin.Plugin.Channels -c Release -warnaserror
   ```
   These are the two commands CI runs.
3. Add a test that fails without your change. Scheduling rules live in
   `src/Jellyfin.Plugin.Channels.Core`, which references nothing from Jellyfin,
   so they can be tested directly. The README explains why each rule exists;
   read the matching section before changing behaviour.
4. Open a pull request against `main` describing what changed and why. CI must
   pass.

House rules the code relies on:

- `Core` stays free of Jellyfin references.
- Channel viewing never writes playback progress or watched state.
- The running order is decided per item, never by position, so a new download
  doesn't reshuffle a channel. No `System.Random`.
- Every controller route is authorised: `[Authorize]` for viewers,
  `RequiresElevation` for anything that changes or reveals how channels are
  built. The guide only names items the caller may see.

By contributing you agree your contribution is licensed under the
[MIT License](LICENSE) and that you'll follow the [Code of Conduct](CODE_OF_CONDUCT.md).
