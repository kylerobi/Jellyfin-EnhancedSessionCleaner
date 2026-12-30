# Working on this repository

Jellyfin plugin (C#, `Jellyfin.Plugin.SessionCleaner/`) called Session Manager, that cleans up old sessions, shows active sessions in the dashboard and can stop playback that stays paused too long. Version 2.x targets **Jellyfin 12 / .NET 10**. See README.md for setup and behaviour.

## The old name

- Called "Enhanced Session Cleaner" up to 2.1.4. The plugin id and the DLL name (`Jellyfin.Plugin.EnhancedSessionCleaner`) stay as they are: Jellyfin names the settings file after the DLL, so changing it would lose people's settings.
- Jellyfin only clears out old versions with the same name, so `OldNameRemover` deletes the ones with the old name.
- `scripts/update_manifest.py` sets the name in the manifest when it adds a version, so the catalog never shows the new name before there is a version with it.

## Beta builds

- The maintainer tests changes from the KyleRobi Beta catalog before a PR is opened. Ask first, then push the commit to the `beta` branch. `.github/workflows/beta.yml` publishes a pre-release `beta-<version>` and adds it to `manifest-beta.json` on `main`.
- Betas are numbered `<latest release>.<100 + commit count>`, so the next release replaces them.

## Releases

- Releases happen after the PR is merged, from the latest `main`. Claude publishes them with the **Publish release** button, but only after asking the maintainer and getting a yes each time:
  `gh api -X POST repos/kylerobi/jellyfin-plugin-session-manager/actions/workflows/release.yml/dispatches -f ref=main -f 'inputs[release_version]=X.Y.Z' -f 'inputs[changelog]=What changed, in one line'`
  (or Actions → Publish release → Run workflow on `main`).
- The workflow (`.github/workflows/release.yml`) builds version `X.Y.Z.0`, creates the `vX.Y.Z` tag and release with `session-manager_X.Y.Z.zip` (the DLL only), checks the uploaded zip, then adds the version to `manifest.json` on `main`. It refuses versions that already exist or aren't higher than every version in `manifest.json`.
- The version in `Directory.Build.props`, the `.csproj`, `build.yaml` and the README badge isn't used by the workflow; update it in the PR anyway so local builds match.
- Don't delete or recreate a release after the workflow has run: the zip is attached to the original release, so a recreated one has no download and Jellyfin fails to install it.
- Never edit `manifest.json` by hand except to remove a broken entry. A release's version can't be reused. If a release goes wrong, release the next version.

## Tabs and Menus notice

The settings page starts with a notice that asks for the Tabs and Menus plugin (`needsTabsAndMenus`). Every plugin of the catalog has the same block; its source is `docs/needs-tabs-and-menus.html` in jellyfin-plugin-tabs-and-menus. Change it there first, then copy it.
