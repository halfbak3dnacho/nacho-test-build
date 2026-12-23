# Play Nacho Launcher v3.2 source

Custom WinForms launcher source for the nacho low-tier (RDNA 1) package.

- `NachoLauncher.cs` - launcher UI, Options overlay and launch logic (C# 5, .NET Framework
  `csc.exe`). It keeps the same engine launch contract as the earlier Play Nacho launcher
  (required-file checks, first-run `launcher.ini` defaults, `controls.ini` classic-keyboard
  cleanup, `data`/`cache`/`logs` folders, optional title-id `settings.ini`, desktop
  shortcut, `LARP_*` environment and `user.env` handling, forced frame generation off,
  `bin\larp.exe` with `console series-s` and stream budget 2500, and passes `-- -skipToIIS` to the title so the intro video is skipped by default - v3.1), detects the active GPU
  for the GPU / TIER row (prefers a discrete PCI adapter over an integrated display
  adapter; falls back to `GPU not detected`) and cycles the launcher theme
  (`nacho-theme.ini`; the selected theme is passed to the engine as the additive
  `LARP_NACHO_THEME` variable). It also sets the corner-weights records switch and keeps
  frame generation forced off. `--self-test` exercises the file helpers.
- `MakeIcon.cs` - generates the chip icon assets (`assets/nacho.ico`, `assets/nacho-chip-*.png`).
- `build.ps1` - compiles `MakeIcon.exe`, regenerates the icon assets, builds
  `dist\Play Nacho Launcher.exe` with `csc.exe`, runs the launcher `--self-test` and
  renders headless preview PNGs into `preview\`.
- `app.manifest` - as-invoker x64 DPI-aware manifest.
- `assets/` - generated icon files used by the build.
- `test/contract-test.ps1`, `test/LaunchShim.cs` - launch contract test: runs the real
  launcher in an isolated temporary package with a test-double `ComSpec`, checking the
  profile variables/args, `user.env` handling, forced-off frame generation, theme
  variable, ini updates, first-run folders/settings, classic controls cleanup and the
  desktop shortcut target.

```powershell
# From the repository root:
powershell -NoProfile -ExecutionPolicy Bypass -File launcher\build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File launcher\test\contract-test.ps1
```

Build requirements: Windows with .NET Framework 4.x `csc.exe`
(`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`, 14.8.10001.0 used for the
shipped exe). Built with `/codepage:65001 /optimize+ /target:winexe /platform:x64`,
referencing `System.Management.dll` for GPU detection.

Package layout: place `Play Nacho Launcher.exe` in the package root next to `bin\`,
`data\`, `options.ini`, `game-dir.txt` and (optionally) `user.env`. The shipped build is
96,768 bytes, SHA-256
`C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`.

The launcher is a separate helper program; it does not modify the engine executable or
the official shader-replacement files. The unchanged upstream `LumeGX Launcher.exe`
(LumeGX Vista by dgm21) is bundled in the package as an optional advanced launcher; its
source is in `../apps/larp-launcher/` as upstream ships it.

GPL-3.0-or-later; see `../LICENSE` and `../SOURCE.md`.


## v3.2 defaults (low-tier profile)

`LARP_TEXTURE_DETAIL=full`, `LARP_DRAW_SCALE=50%`, `LARP_TRAFFIC_DENSITY=65%`, `LARP_CROWD_DENSITY=65%`; `settings.ini` defaults `lod_scale=0.25`, `grass_lod=0.5`, `tex_lod_scale_*=0.5`, `texture_detail=full`. `user.env` overrides them.
