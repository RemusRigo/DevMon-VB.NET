# DevMon
DevMon: a Windows network monitor that pings your devices and shows which ones are online

![Screenshot](https://github.com/RemusRigo/DevMon-VB.NET/blob/main/Screenshots/Screenshot1.png)<br>
![Screenshot](https://github.com/RemusRigo/DevMon-VB.NET/blob/main/Screenshots/Screenshot2.png)



## 👤 Author

* [@remusrigo](https://github.com/RemusRigo)
* [@remusrigo](https://sourceforge.net/u/remusrigo/profile)



## ✨ Features

* Pings all devices in parallel, at an interval you choose (1–3600 s)
* One card per device: 🟢 online / 🔴 offline, hostname, IP address and response time
* Online / offline counters
* Device lists (presets) saved as JSON files; the last used preset reopens at startup
* Add devices by hostname, IP address or both (IP and duplicates are checked); edit or delete them
* Preset files: New, Save, Close and Load, with the preset name and an unsaved-changes `*` in the title; the main window title shows the preset being monitored
* Asks to save unsaved changes before New, Load or closing the Devices window
* Dark and light theme, with a dark title bar
* Round buttons with Segoe Fluent icons
* Portable: no installer, settings in the registry (`HKCU`)



## ⚙️ User's Guide

See the [User's Guide](Users%20Guide.md) for downloads, runtimes, installation and usage.



## 🛠️ Statistics

![Lang](https://img.shields.io/badge/Language-VB.NET-blue)
<br>
![API](https://img.shields.io/badge/API-ICMP%20Ping-lightblue)
<br>
![File](https://img.shields.io/badge/File-JSON-lightblue)
<br>
![Runtime](https://img.shields.io/badge/Runtime-.NET%204.8-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%208.0-lightblue)
![Runtime](https://img.shields.io/badge/Runtime-.NET%2010.0-lightblue)
<br>
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio-purple)
<br>
![status](https://img.shields.io/badge/status-in%20progress-orange)
<br>
![Downloads](https://img.shields.io/github/downloads/RemusRigo/DevMon-VB.NET/total)



## 🗺️ Roadmap

* 2026-12-13: Add: Encrypt Presets: Key is saved in the registry, protected with Windows DPAPI (only your Windows account on this PC can read it)
* 2026-12-13: Mod: rename all .json files to .cfg
* 2026-12-13: Add: Settings: Width % and Heigth % of the Device Card in the settings
* 2026-12-13: Add: Monitor: switch between show online/offline/all
* 2026-12-13: Mod: UI in Monitor form (Options and Info panel are a littke lighter)
* 2026-12-13: Add: two buttons in Devices to move Up/down the items in ListView
* 2026-12-13: Add: [Connection](https://www.flaticon.com/free-icon/connection_498896) icon by [Magnific](https://www.flaticon.com/authors/magnific)
* 2026-12-13: Add: preset name (without extension) in the main window and Devices window titles
* 2026-12-12: Add: save prompt for unsaved changes in the Devices window
* 2026-12-12: Add: Edit button in the Devices window
* 2026-12-12: Add: New, Save and Close buttons in the Devices window; file name in the title
* 2026-12-12: Add: glyph placeholders in the Devices window
* 2026-12-12: Add: ping interval in Settings form
* 2026-12-12: Add: IP address and response time on the cards
* 2026-12-12: Add: theme, last preset and ping interval saved in the registry
* 2026-12-12: Add: dark / light theme, round buttons
* 2026-12-12: Add: device cards, parallel ping, JSON presets
* 2026-12-11: Project started
