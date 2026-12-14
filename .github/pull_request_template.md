## What and why

## Checklist

- [ ] `dotnet test tests/Jellyfin.Plugin.Channels.Core.Tests` passes, and there's a test that fails without this change
- [ ] `dotnet build src/Jellyfin.Plugin.Channels -c Release -warnaserror` is clean
- [ ] Core still references nothing from Jellyfin; channel viewing still writes no progress
- [ ] New routes are authorised (`[Authorize]`, or `RequiresElevation` for management)
- [ ] README updated if behaviour or the API changed
