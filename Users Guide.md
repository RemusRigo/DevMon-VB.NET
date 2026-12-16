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
   DevMon saves its device lists (presets, `.cfg` files) in a `Presets` folder next to `DevMon.exe`.
   For security, presets can only be loaded from and saved to this folder (not its subfolders); the Load window lists only the presets in it, and the Save window asks only for a preset name.
3. Double-click `DevMon.exe`.

> If Windows blocks the file ("Windows protected your PC"), right-click `DevMon.exe` →
> **Properties** → check **Unblock** → **OK**, then try again.



## Usage

### Main window

|Button|What it does|
|-|-|
|**Load**|Opens a device list (preset, `.cfg`) and starts monitoring it. The Load window lists the presets in the `Presets` folder (the last one is selected): double-click one, or press Enter, to load it|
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
On its right, **Online** / **Offline** / **All** choose which cards are shown; devices not pinged yet appear only under **All**.
The choice is remembered.

The title shows the DevMon version and the name of the preset being monitored, without `.cfg`,
e.g. `DevMon v1.3.20261213 - office` for `Presets\office.cfg`. With no preset loaded, the title is just `DevMon v1.3.20261213`.

Right-click the title bar and choose **About** (below **Close Alt+F4**) for the version, the GitHub link and the donation links.

An **encrypted** preset opens in the main window without a password, if its password was entered in the Devices window
on this PC before (see [Encrypted presets](#encrypted-presets)). Otherwise DevMon shows a message and does not load it.

### Devices window

The window title shows the name of the open preset file, without `.cfg`, e.g. `Devices - office` for `Presets\office.cfg`.
With no file open, the title is just `Devices`.
A `*` after it (`Devices - office *`) means the list has changes that are not saved yet.

**Editing the list** (top row):

|Button|What it does|
|-|-|
|**Add**|Adds the **HostName** / **IP Address** you typed (or press Enter in the textboxes)|
|**Edit**|Loads the selected device into the textboxes (or double-click the device); the button turns into **Update**|
|**Update**|Saves the changes to the device being edited (or press Enter); press **Esc** to cancel|
|**Delete**|Removes the selected devices (or press the Delete key)|
|▲ / ▼|Moves the selected devices one place up / down|

* Type a hostname, an IP address, or both. If an IP address is given, DevMon pings the IP; otherwise it pings the hostname.
* Invalid IP addresses and devices already in the list are refused. IPv4 addresses need all 4 parts, without leading zeros (e.g. `192.168.1.10`).

**Files** (bottom row):

|Button|What it does|
|-|-|
|**New**|Asks for a file name and creates a new, empty preset in `Presets\`|
|**Save**|Saves the list to the open file (asks for a file name if no file is open)|
|**Close**|Saves the list, then closes the file and empties the list|
|**Load**|Replaces the list with a saved preset (asks for the password if it is encrypted)|
|**Ok**|Saves the list (asks for a file name if no file is open) and returns to the main window, which starts monitoring it|

If the list has unsaved changes, **New**, **Load** and closing the window with **X** first ask whether to save them:

* **Yes** saves the list. When closing, the main window then monitors the saved list, as with **Ok**.
* **No** discards the changes.
* **Cancel** keeps the window open with your changes.

If you saved, loaded, created or closed a file in the Devices window, closing it with **X** works like **Ok**: the main window switches to that file.

**Encryption** (bottom row): **Encrypt files** and the 🔒 **Password** box. See [Encrypted presets](#encrypted-presets).

### Settings window

|Setting|Meaning|
|-|-|
|**Ping every (s)**|Seconds between two ping rounds, 1–3600 (default 5)|
|**Card width**|Width of the device cards, 75–200 % of 200 px (default 100 %). A wider card shows longer names before cutting them off with `…`|
|**Card height**|Height of the device cards, 75–200 % of 52 px (default 100 %). The text and the status dot grow and shrink with it|

Click **Ok** to save; the new interval and card size are used right away.

### What DevMon remembers

At startup DevMon reopens the last preset you loaded or saved (if the file still exists), with your last settings.
If you never chose a theme, DevMon follows the Windows app theme.

The settings are stored in the registry under `HKEY_CURRENT_USER\Software\Remus RIGO\DevMon-VB.NET`:

|Value|Meaning|
|-|-|
|`Theme`|`Dark` or `Light`; missing = follow Windows|
|`LastPreset`|File name of the preset reopened at startup (from the `Presets` folder)|
|`PingInterval`|Seconds between ping rounds|
|`ShowDevices`|`ShowAll`, `ShowOnline` or `ShowOffline`|
|`CardWidth` / `CardHeight`|Card size in %|
|`EncryptPresets`|Last state of **Encrypt files** in the Devices window|
|`Keys\…`|Remembered keys of encrypted presets (see below)|

### Preset files

Presets are `.cfg` files. A plain (not encrypted) preset is JSON and can be edited with any text editor.
Each line is one device: `"address": ["hostname", "description"]`.

```json
{
   "192.168.1.1": ["Router", "Main gateway"],
   "192.168.1.8": ["My PC", ""],
   "nas.local": ["", "Backup NAS"]
}
```

* The **address** (key) is what gets pinged: the IP address, or the hostname if the device has no IP address
  (then the first item is `""`).
* The **description** is shown in the Devices list and as a tooltip on the device card in the main window.
  The switch button in the main window swaps them: description on the card, hostname as tooltip.
* `"192.168.1.1": "Router"` (hostname only, no description) also works.
* Presets in the older format (`[ { "Hostname": "Router", "IPAddress": "192.168.1.1" } ]`) still load; saving converts them to the new format.

Presets from older versions were `.json` files with the same content: rename them to `.cfg`, so the Load dialog shows them.

### Encrypted presets

A preset can be encrypted with a password (AES-256). An encrypted file cannot be read or edited with a text editor.

**To encrypt a preset**: in the Devices window, check **Encrypt files**, type a password in the 🔒 **Password** box,
then click **Save** or **Ok**. **New** also creates an encrypted file while **Encrypt files** is checked.

**To change the password**: type the new one in the **Password** box and save.
**To remove the encryption**: uncheck **Encrypt files** and save.

**Opening an encrypted preset**:

* **Devices window**: always asks for the password, when the window opens with an encrypted preset and when you **Load** one.
  A wrong password can be retried; **Cancel** closes the Devices window (or, for **Load**, keeps the current list).
* **Main window**: never asks. When you enter or set a password in the Devices window, DevMon remembers the preset's **key**
  (not the password) in the registry, protected with Windows DPAPI: only your Windows account on this PC can use it.
  The main window opens the preset with that key, also at startup.

On another PC or another Windows account, the main window cannot open the preset until you open it once in the Devices window there and enter its password.

> ⚠ There is no way to recover a forgotten password. Keep a copy of important presets, or remember the password.



## Uninstall

1. Delete the folder you copied in step 2 of *Install* (this also deletes your presets).
2. Optional: remove the settings and the remembered preset keys by running in a Command Prompt:
   ```
   reg delete "HKCU\Software\Remus RIGO\DevMon-VB.NET" /f
   ```
