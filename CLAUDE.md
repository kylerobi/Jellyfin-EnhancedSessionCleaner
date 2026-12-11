# Working on this repository

Jellyfin plugin (C#, `Jellyfin.Plugin.SessionCleaner/`) that cleans up old sessions, shows active sessions in the dashboard and can stop playback that stays paused too long. Version 2.x targets **Jellyfin 12 / .NET 10**. See README.md for setup and behaviour.

## Releases

- Releases happen after the PR is merged, from the latest `main`. Claude publishes them with the **Publish release** button, but only after asking the maintainer and getting a yes each time:
  `gh api -X POST repos/kylerobi/Jellyfin-EnhancedSessionCleaner/actions/workflows/release.yml/dispatches -f ref=main -f 'inputs[release_version]=X.Y.Z' -f 'inputs[changelog]=What changed, in one line'`
  (or Actions → Publish release → Run workflow on `main`).
- The workflow (`.github/workflows/release.yml`) builds version `X.Y.Z.0`, creates the `vX.Y.Z` tag and release with `Jellyfin.Plugin.EnhancedSessionCleaner_X.Y.Z.zip` (the DLL only), checks the uploaded zip, then adds the version to `manifest.json` on `main`. It refuses versions that already exist or aren't higher than every version in `manifest.json`.
- The version in `Directory.Build.props`, the `.csproj`, `build.yaml` and the README badge isn't used by the workflow; update it in the PR anyway so local builds match.
- Don't delete or recreate a release after the workflow has run: the zip is attached to the original release, so a recreated one has no download and Jellyfin fails to install it.
- Never edit `manifest.json` by hand except to remove a broken entry. A release's version can't be reused. If a release goes wrong, release the next version.
