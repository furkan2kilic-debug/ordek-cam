<p align="center">
  <img src="docs/logo.png" width="128" alt="Ördek Cam logo">
</p>

<h1 align="center">Ördek Cam</h1>

<p align="center">
  See-through windows and a jelly wobble while you drag them, without injecting code into other programs
</p>

<p align="center">
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Platform">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/license-MIT-2ea44f" alt="MIT license">
  <img src="https://img.shields.io/badge/languages-T%C3%BCrk%C3%A7e%20%7C%20English-orange" alt="Türkçe | English">
</p>

<p align="center">
  <b>English</b> · <a href="README.tr.md">🇹🇷 Türkçe</a>
</p>

---

"Cam" means "glass" in Turkish. Ördek Cam is a small tray app from the same family as [Ördek Dock](https://github.com/furkan2kilic-debug/ordek-dock), [Ördek Live Wallpaper](https://github.com/furkan2kilic-debug/ordek-live-wallpaper) and [Ördek Baloncuk](https://github.com/furkan2kilic-debug/ordek-baloncuk).

## Features

- **Transparent windows.** All normal windows get the opacity you pick (60–95 %). The window you are using can stay fully opaque.
- **Jelly windows.** Grab a window by its title bar and drag it: the spot you hold follows the mouse, the far corners lag behind and wobble, and the window settles back when you let go. Three softness levels.
- **No code injection.** Transparency uses Windows' own layered-window setting, applied from outside. For the jelly, Ördek Cam takes a picture of the window, hides the real one for the moment of the drag and draws the picture on a spring mesh. Explorer and other programs are never patched.
- **Videos stay clear.** Windows of video players, and browser windows playing YouTube, Netflix, Twitch and similar sites, are kept fully opaque (tray item, on by default).
- **Sharp on any display scale.** The jelly reads the scale from its own drawing layer, so windows keep their size at 125 %, 150 % and other scales.
- **Safe for games.** Full-screen windows are never touched. `cs2.exe`, `valorant.exe`, Steam, OBS and the other Ördek apps are excluded by default; add your own in **Excluded programs…**.
- **Everything goes back.** Quitting restores every window. If Ördek Cam ever crashes, the next start restores the windows it had changed.
- Turkish and English interface.

## Install

1. Download **`OrdekCam-v1.0.1-win-x64.zip`** from the [latest release](https://github.com/furkan2kilic-debug/ordek-cam/releases/latest).
2. Unzip it to a folder you keep, for example `C:\Programs\Ordek Cam`.
3. Run `OrdekCam.exe`. A duck appears in the tray.

Needs Windows 10 or 11 with .NET Framework 4.8 (built into Windows).

## Use

| | |
|---|---|
| **Left-click the tray duck** | Transparency on / off |
| **Right-click** | Opacity, "keep the front window opaque", jelly on / off, jelly softness, excluded programs, start with Windows, language, exit |

### Start with Windows, and Task Manager

Windows 11 runs Task Manager as administrator, and Windows does not let a normal program change an administrator's window. **Start with Windows** therefore creates a Task Scheduler task that starts Ördek Cam as administrator at sign-in, without a UAC prompt. Creating the task needs Ördek Cam to be running as administrator once (right-click `OrdekCam.exe` → *Run as administrator*, then tick the option).

## Limits

- **Start menu:** Windows ignores outside transparency on the Start menu; making it glassy needs code injection, which this app does not do.
- **WPF programs** remove the transparency setting from their own windows, so they stay opaque. They still get the jelly: Ördek Cam hides them with an empty window region instead.
- Programs that already draw their own transparent windows are left alone.

## Build from source

Windows' built-in C# compiler is enough, no Visual Studio needed:

```powershell
powershell -ExecutionPolicy Bypass -File derle.ps1
```

`derle.ps1` also generates `Dil.cs` from `sozluk.tsv` (Turkish⇥English pairs).

Self-test: copy `OrdekCam.exe` to an empty folder and run `OrdekCam.exe --test result`. It opens its own test windows, touches only them, and writes `result.txt` plus screenshots.

## License

[MIT](LICENSE)
