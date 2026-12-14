# Security policy

The plugin runs inside your Jellyfin server, adds API routes to it, and can
create and delete collections in your library, so security reports matter.

## Reporting a vulnerability

Please **don't open a public issue.** Report it privately through
[GitHub's security advisories](https://github.com/bitstorm-labs/jellyfin-plugin-channels/security/advisories/new).
You'll get a reply within a few days, and credit in the release notes if you'd
like it.

Useful things to look at: a route that answers without sign-in (only the logo
images are meant to), a non-administrator reaching `/VirtualChannels/Manage`,
or the guide naming items from a library the caller can't open.

## Supported versions

Only the latest release gets fixes. Jellyfin offers updates through the plugin
catalogue.

## Problems in other projects

Vulnerabilities in [Jellyfin](https://github.com/jellyfin/jellyfin/security)
belong with that project. Tell us too if it affects how this plugin uses it.
