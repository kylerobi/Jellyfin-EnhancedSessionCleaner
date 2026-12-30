# Session Manager for Jellyfin

![Plugin Version](https://img.shields.io/badge/version-2.2.1.0-blue)
![Jellyfin Compatible](https://img.shields.io/badge/jellyfin-12.0--12.4-purple)

Signs out devices that haven't been used for a while, shows every active session in the Dashboard, and can stop videos that stay paused too long. Based on the original Jellyfin Session Cleaner. Called **Enhanced Session Cleaner** up to version 2.1.4.

<p align="center">
  <img src="docs/screenshots/settings-and-sessions.png" width="720" alt="The plugin's dashboard page: cleanup days for web, TV and other clients, Stop Paused Playback settings, client detection keywords, and the Active Sessions list with a Kill button for each session">
</p>

<p align="center"><sub>Screenshots are from a stock Jellyfin 12.4 web client with no custom CSS.</sub></p>



##  Key Features

*   **Active Session Dashboard**: View a real-time list of all active sessions directly from the plugin configuration page.
*   **Kill Switch**: Manually disconnect (logout) any specific session or device with a single click.
*   **Auto-Cleanup**: Automatically removes sessions/devices that have been inactive for a configurable number of days.
*   **Per-Client Cleanup Rules**: Set separate retention periods for **web** (browser) sessions, **TV** clients (Android TV, Roku, Apple TV, webOS, Tizen, Kodi, ...) and **all other** clients. Leave a web/TV value empty to use the default, or set it to `0` to never clean that client type. The keywords used to detect web and TV clients are editable, and each active session in the dashboard shows the type it was detected as.
*   **Stop Paused Playback**: Optionally stop videos that stay paused longer than a set number of minutes, with separate limits for web, TV and other clients. The client is **not** signed out and the resume position is kept; an optional message is shown on the client. Off by default.

##  Compatibility

*   **Required:** Jellyfin 12.0 to 12.4. No other plugin is needed.
*   **Optional plugins:** none.
*   **Tested with:** Jellyfin 12.4 in Docker (the settings page and the active sessions list). Not tested: Jellyfin 10.x (use version 1.x there).

##  Security

*   The plugin adds no web addresses of its own and makes no requests to other servers. Its Dashboard page uses Jellyfin's own Sessions API with the administrator's sign-in.
*   It can sign out devices and stop playback, so only administrators can use the Kill button, the settings and the scheduled tasks.
*   Cleaning signs a device out, so people have to sign in again on it. Stopping paused playback does not sign anyone out.
*   Set a cleanup value of `0` to never clean that type of client.

##  Build & Installation

### Requirements
*   .NET 10.0 SDK
*   Jellyfin 12.0 – 12.4 (version 2.x). For Jellyfin 10.11, use plugin version 1.x.

```bash
dotnet build -c Release
```

### Repository Installation

1.  Open your Jellyfin Dashboard.
2.  Go to **Plugins** > **Repositories**.
3.  Click (+) Add Repository.
4.  Name: `KyleRobi`
5.  Repository URL: `https://raw.githubusercontent.com/kylerobi/jellyfin-plugin-repo/main/manifest.json`
6.  Save and go to the Catalog to install **Session Manager**.

This one repository lists all of my Jellyfin plugins, so you only add it once. If you already added this plugin's own repository (the `manifest.json` in this repo, under its current or an older name), it still works, but remove it after adding the shared one so the plugin isn't listed twice.

> **Updating from Enhanced Session Cleaner 2.x?** Update it like any other plugin and restart Jellyfin. Your settings are kept, and the version with the old name is removed.

> **Upgrading from 1.x (Jellyfin 10.11)?** Uninstall the old version first, or delete its `Enhanced Session Cleaner_1.0.0.0` folder from Jellyfin's `plugins` folder, then restart. Otherwise the old copy can stop the new one from loading.

**Tabs and Menus:** Session Manager is meant to run together with [Tabs and Menus](https://github.com/kylerobi/jellyfin-plugin-tabs-and-menus). If that plugin is missing, the settings page offers to install it; if you still have Custom Tabs, it offers to replace it and keeps your tabs and settings. Session Manager works without it too.

## Credits & License

This project is a **hard fork** of the original [Jellyfin Session Cleaner Plugin](https://github.com/jellyfin/jellyfin-plugin-sessioncleaner).
Original code licensed under the generic MIT/GPL license of the original repository.

Modifications and enhancements (UI, Kill Switch) developed by Trewqa.
