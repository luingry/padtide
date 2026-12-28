<p align="center">
  <img src="assets/padtide.png" width="112" height="112" alt="PadTide icon" />
</p>

<h1 align="center">PadTide</h1>

<p align="center">
  <strong>Your GameSir Nova 2 Lite battery, always in sight on Windows.</strong><br />
  A small controller on your screen that fills and drains along with the real one.
</p>

<p align="center">
  <a href="https://github.com/luingry/padtide/releases/latest"><img src="https://img.shields.io/github/v/release/luingry/padtide?style=flat-square&label=release&color=FF9B78" alt="Latest release" /></a>
  <img src="https://img.shields.io/badge/SwissTechKnife-module-E8743C?style=flat-square" alt="Also a SwissTechKnife module" />
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Windows 10 | 11" />
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/language-Portugu%C3%AAs-555?style=flat-square" alt="Interface in Portuguese" />
  <img src="https://img.shields.io/badge/license-MIT-555?style=flat-square" alt="MIT license" />
</p>

<p align="center">
  <a href="https://github.com/luingry/padtide/releases/latest"><b>⬇ Download for Windows</b></a>
  &nbsp;·&nbsp;
  <a href="#how-it-works">How it works</a>
  &nbsp;·&nbsp;
  <a href="#swisstechknife-module">SwissTechKnife module</a>
  &nbsp;·&nbsp;
  <a href="#for-developers">For developers</a>
  &nbsp;·&nbsp;
  <a href="README.pt-BR.md">Leia em português</a>
</p>

<p align="center">
  <img src="docs/widget.png" width="520" alt="Controller-shaped widget showing 65%, a charging bolt and, with a yellow outline, 9%" />
</p>

## Why

Windows doesn't show how much battery your wireless controller has left. You find out when it dies in the middle of a match.

With PadTide, you turn the controller on and the percentage appears in a small widget on the screen and in the notification area. Turn it off and the widget goes away, leaving only the icon. There is nothing to open or set up.

- **Live battery level:** the percentage is updated every 5 seconds, and the outline of the controller fills up to the battery level.
- **Low battery warning:** below 15%, the outline of the widget turns yellow.
- **Charging:** with the cable plugged in, a bolt replaces the percentage and the water moves. The controller doesn't report its level over the cable, so the water stays at the last wireless reading.
- **Discreet:** the widget starts at 50% opacity. You choose the opacity and the size, from 30 to 100 px.
- **Light:** a single small program. With the controller off, it sits idle until Windows says the controller is back.
- **Always up to date:** when a new version comes out, it asks and then updates itself.

## Getting started

1. Download `PadTide-Setup-x.y.z.exe` from the [latest release](https://github.com/luingry/padtide/releases/latest).
2. Open it. Installation takes a few seconds and needs no administrator password.
3. Turn the controller on. The widget appears in the bottom right corner of the screen.

The installer has no digital signature yet, so Windows may show a SmartScreen warning: choose **More info**, then **Run anyway**.

You don't need GameSir Connect installed.

## How it works

The interface is in Portuguese, so the names below are the ones you see on the screen.

| You want to… | Do this |
|---|---|
| Move the widget | Drag it. It always stays fully inside the monitor, and you can take it to another one |
| Open the settings | Double-click the widget, or click the icon in the notification area |
| Start it with Windows | Turn on **Iniciar com o Windows** in the settings |
| Look for a new version | Click **Verificar** in the settings |
| Close the program | Right-click the icon in the notification area and choose **Encerrar** |

<p align="center">
  <img src="docs/settings.png" width="360" alt="PadTide settings with opacity and size controls. The water in the background rises to the battery level" />
</p>

The water behind the settings rises to the real battery level.

## SwissTechKnife module

PadTide is also a module of [SwissTechKnife](https://github.com/luingry/SwissTechKnife), the app that brings small Windows tools together. Open SwissTechKnife → **Modules** → **PadTide** → **Install**.

SwissTechKnife then starts, updates and closes PadTide for you, and copies your preferences from the installed version the first time. If both versions are open, the module waits for the other one to close.

In the module, the icon in the notification area is PadTide's own, without the percentage, which stays on the widget.

## Where your data lives

Preferences are in `%APPDATA%\PadTide`, or in the module's data folder inside SwissTechKnife. PadTide goes online only to look for and download updates.

## Good to know

**The icon is not on the taskbar. What now?**
Windows hides new icons behind the `^` arrow next to the clock. Drag the PadTide icon to the taskbar, or turn it on in the Windows settings, under **Personalization > Taskbar > Other system tray icons**.

**How do I open the settings with the controller off?**
Click the PadTide icon in the notification area.

**The percentage suddenly changed. Is that normal?**
PadTide shows the number the controller itself reports, and that value can fluctuate.

## Requirements

- Windows 10 or 11. .NET Framework 4.8 is already part of Windows.
- A GameSir Nova 2 Lite connected through the **2.4G dongle**.

Over the cable, PadTide shows the charging bolt, without the percentage. Over Bluetooth, it doesn't show the battery yet. PadTide is an independent project, not affiliated with GameSir.

## For developers

```powershell
./scripts/build.ps1
```

The project is C#/WPF on .NET Framework 4.8.

- Versioning and release rules: [AGENTS.md](AGENTS.md)
- Version history: [CHANGELOG.md](CHANGELOG.md)
- Known problems and their fixes: [ERRORS.md](ERRORS.md)

## License

[MIT](LICENSE) © luingry
