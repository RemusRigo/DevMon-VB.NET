# DevMon: User's Guide

> DevMon is **in progress**: monitoring works, more features are planned.



## Downloads & Runtimes

Download the latest release from the [Releases page](https://github.com/RemusRigo/DevMon-VB.NET/releases).

Each release contains one folder per framework and architecture:

|Folder|Target Framework|Architecture|Required Runtime|
|-|-|-|-|
|`net4.8 x64`|.NET Framework 4.8|64-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10/11)|
|`net4.8 x86`|.NET Framework 4.8|32-bit|[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (included in Windows 10/11)|
|`net8.0 x64`|.NET 8.0|64-bit|[.NET 8.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net8.0 x86`|.NET 8.0|32-bit|[.NET 8.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/8.0)|
|`net10.0 x64`|.NET 10.0|64-bit|[.NET 10.0 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)|
|`net10.0 x86`|.NET 10.0|32-bit|[.NET 10.0 Desktop Runtime (x86)](https://dotnet.microsoft.com/download/dotnet/10.0)|

> **Which one do I need?** On 64-bit Windows 10/11, use **x64**. The **net4.8** build runs without
> installing anything. For the .NET 8.0/10.0 builds, pick the version whose **Desktop Runtime** you
> already have installed, or install one from the links above.
> The plain ".NET Runtime" is not enough; those builds need the **Desktop** Runtime.

To check which runtimes are installed, run `dotnet --list-runtimes` and look for a `Microsoft.WindowsDesktop.App 8.x` or `10.x` line.



## Install

DevMon is portable: there is no installer, and it does not need administrator rights.

1. Download and extract the folder that matches your system, e.g. `net4.8 x64`.
2. Copy the **whole folder** to a location where you have write access, for example `D:\My Apps\DevMon\`.
   DevMon saves its device lists in a `Presets` folder next to `DevMon.exe`.
3. Double-click `DevMon.exe`.

> If Windows blocks the file ("Windows protected your PC"), right-click `DevMon.exe` →
> **Properties** → check **Unblock** → **OK**, then try again.



## Usage

### Main window

|Button|What it does|
|-|-|
|**Load**|Opens a device list (preset, `.json`) and starts monitoring it|
|**Devices**|Opens the **Devices** window to add, edit or remove devices and manage preset files|
|⚙ **Settings**|Opens the **Settings** window|
|☀ / ☾|Switches between dark and light theme|

Each device is shown as a card:

|Dot|Meaning|
|-|-|
|🟢 green|Online: the device answered the last ping|
|🔴 red|Offline: no answer within 1 second, or the hostname could not be found|
|⚪ grey|Not pinged yet|

Under the name, the card shows the IP address and the response time (e.g. `192.168.1.1 · 3 ms`).
The bottom bar shows how many devices are **Online** and **Offline**.
The title shows the name of the preset being monitored, without `.json`, e.g. `DevMon - office` for `Presets\office.json`.
With no preset loaded, the title is just `DevMon`.

### Devices window

The window title shows the name of the open preset file, without `.json`, e.g. `Devices - office` for `Presets\office.json`.
With no file open, the title is just `Devices`.
A `*` after it (`Devices - office *`) means the list has changes that are not saved yet.

**Editing the list** (top row):

|Button|What it does|
|-|-|
|**Add**|Adds the **HostName** / **IP Address** you typed (or press Enter in the textboxes)|
|**Edit**|Loads the selected device into the textboxes (or double-click the device); the button turns into **Update**|
|**Update**|Saves the changes to the device being edited (or press Enter); press **Esc** to cancel|
|**Delete**|Removes the selected devices (or press the Delete key)|

* Type a hostname, an IP address, or both. If an IP address is given, DevMon pings the IP; otherwise it pings the hostname.
* Invalid IP addresses and devices already in the list are refused. IPv4 addresses need all 4 parts, without leading zeros (e.g. `192.168.1.10`).

**Files** (bottom row):

|Button|What it does|
|-|-|
|**New**|Asks for a file name and creates a new, empty preset in `Presets\`|
|**Save**|Saves the list to the open file (asks for a file name if no file is open)|
|**Close**|Saves the list, then closes the file and empties the list|
|**Load**|Replaces the list with a saved preset|
|**Ok**|Saves the list (asks for a file name if no file is open) and returns to the main window, which starts monitoring it|

If the list has unsaved changes, **New**, **Load** and closing the window with **X** first ask whether to save them:

* **Yes** saves the list. When closing, the main window then monitors the saved list, as with **Ok**.
* **No** discards the changes.
* **Cancel** keeps the window open with your changes.

If you saved, loaded, created or closed a file in the Devices window, closing it with **X** works like **Ok**: the main window switches to that file.

### Settings window

|Setting|Meaning|
|-|-|
|**Ping every (s)**|Seconds between two ping rounds, 1–3600 (default 5)|

Click **Ok** to save; the new interval is used right away.

### What DevMon remembers

At startup DevMon reopens the last preset you loaded or saved (if the file still exists), with the last theme and ping interval.
If you never chose a theme, DevMon follows the Windows app theme.

The settings are stored in the registry under `HKEY_CURRENT_USER\Software\Remus RIGO\DevMon-VB.NET`.

### Preset files

Presets are plain JSON and can be edited with any text editor:

```json
[
  { "Hostname": "Router", "IPAddress": "192.168.1.1" },
  { "Hostname": "NAS", "IPAddress": "" }
]
```



## Uninstall

1. Delete the folder you copied in step 2 of *Install* (this also deletes your presets).
2. Optional: remove the settings by running in a Command Prompt:
   ```
   reg delete "HKCU\Software\Remus RIGO\DevMon-VB.NET" /f
   ```
