# Nacho low-tier public testing guide (2026-12-21 test build)

This is the public **test build** repository for low-tier `nacho` test updates. The stable
low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

**Tested on RDNA 1 hardware** (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): the 2026-12-21 test
build launches, runs in the world and is playable. It is still a test build — other RDNA 1 cards
and drivers are not yet validated and no FPS, performance or broad stability claim is made. Keep
`nacho-low-tier.zip` as your default/fallback and roll back if anything misbehaves.

## What you can test

Latest release: [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21)

Naming: test builds use `nacho-test-YYYY-MM-DD` (tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`; the earlier 2026-12-18 build keeps its original names. The 2026-12-21 zip keeps the internal archive root `nacho-public-test-20261221/`; it was rebuilt with the bundled README/build-record text updated to the tested wording (engine, launcher, shaders and all other files unchanged; 5 .txt files changed).
(previous: [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218))

### Test build
- File: `nacho-test-build-2026-12-21.zip`
  - size: 85,466,165 bytes
  - SHA-256: `DE94B7B94D36A9077965526159304400D2D381B69D84D68CDAF4307E63E22FFF`
  - download: [nacho-test-build-2026-12-21.zip](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-21/nacho-test-build-2026-12-21.zip)
- Sidecar: [`nacho-test-build-2026-12-21.sha256.txt`](nacho-test-build-2026-12-21.sha256.txt)
- Engine `bin\larp.exe` (16,675,840 bytes, SHA-256
  `3B041EF299A7A176433E0720A8E72A04295993E6219DDCF0CE079CFCE985C74C`): LumeGX 1.0.8
  (`d9b9e5e`) + F1 (#3349 blob-only skip + #5242 fill lane, AMD Windows only) + F5 (parallel DXC
  build pool) + view-slack (4 KiB typed-buffer slack) + dstorage exact-fill test, plus commit
  `9a411b6`:
  - **Series S 1080p swap-chain cap**: without an explicit `LARP_RESOLUTION` / settings.ini
    resolution the swap chain is capped at 1920x1080 instead of 3840x2160 (the series S 4K UI
    overlay plane no longer inflates it). Expected: Game Bar recordings show the full frame
    instead of the picture only in the top-left corner, and 4K present/upscale work is saved.
  - **Ambient fill exposure scaling**: the fill and its sky share are scaled by
    `2^-exposure-ceiling`, so fill brightness is a share of the shown light (no more white-out
    at small values).
  - **Traced screen-probe bounce light OFF by default** (it caused bright flashing blocks around
    lamps/doorways); the ambient fill draws instead. `LARP_SCREEN_PROBES_TRACE=1` re-enables it,
    `LARP_SCREEN_PROBES_GAIN=0..8` scales it, sky/door-exit light is capped at 4x mean sky.
  - 162 official shader-replace files unchanged.
- Launcher: `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), unchanged from 2026-12-18:
  GPU/TIER auto-detect, Options overlay (frame rate 30/40/60, stream budget 2500/2000 MB,
  controls/prompts), themes, Saves / Open logs / Backup / About.
- Source (GPL-3.0-or-later): `nacho-lume-engine-source-9a411b6.zip` (17,525,153 bytes) and
  `nacho-launcher-v3-source.zip` (84,901 bytes) on the same release.

## Who can help

- Best fit: RDNA 1 cards - Radeon RX 5000 series (RX 5300 / 5500 / 5600 / 5700 family) and related
  RDNA 1 Radeon Pro cards. 6-8 GB cards are the expected target (defaults tuned for RX 5600 XT 6 GB).
- 4 GB and 3 GB cards are **not validated** and may not run well. If you try one and it runs, lower
  `Texture detail` to `2 levels down`, use `FSR Performance`, or drop output resolution if VRAM is
  tight.
- Upstream's engine fix was tested on an RX 5700 XT 8 GB; other Navi 10/12/14 cards are not
  confirmed.
- Please also compare against stable `nacho-v1.0.10` (and/or 2026-12-18) on the same PC/settings
  when possible; same route/save/settings make reports far more useful.

## How to test

1. **Verify the download.** In PowerShell:
   ```powershell
   Get-FileHash .\nacho-test-build-2026-12-21.zip -Algorithm SHA256
   ```
   It must match `DE94B7B94D36A9077965526159304400D2D381B69D84D68CDAF4307E63E22FFF`.
   Or: `certutil -hashfile nacho-test-build-2026-12-21.zip SHA256`.
2. **Extract to a new empty folder** (for example `C:\nacho-test-20261221`). Do not extract over
   your stable `nacho` folder or your game folder. Close the game first; keep your stable
   package/saves as backup.
3. **First start.** Double-click `Play Nacho Launcher.exe` and pick the folder containing
   `game_scarlett_master.exe`. First load can be slow while the cache builds; later launches reuse
   `cache\`.
4. **Launcher checks:** GPU / TIER row shows your actual GPU; Options overlay (frame rate, stream
   budget, controls/prompts), themes cycle/persist in `nacho-theme.ini`; Saves, Open logs, Backup
   (game closed), About work; PLAY starts the game with frame generation still forced OFF.
   Note: `options.ini` and `nacho-theme.ini` exist only after changing an option or cycling the
   theme; `launcher.ini` is created on first PLAY.
5. **Engine checks (2026-12-21 build):**
   - **Swap-chain cap / recording:** with a fresh/default Series S profile, `logs\play.log` should
     show `swap chain: presenting to a window width=1920 height=1080` (instead of 3840x2160).
     Record a few seconds with Xbox Game Bar (Win+Alt+R) and check the saved video shows the full
     game picture, not a small picture in the top-left corner. On-screen framing should look as
     before. If you set `LARP_RESOLUTION` or a resolution in settings.ini, the swap chain matches
     that instead and the cap does not apply.
   - **Lighting (new defaults):** the traced bounce light is off by default, so interiors are lit
     by the ambient fill. Check the bedroom/doorway and other indoor scenes: no bright flashing
     blocks/patches around lamps or doorways; interior should not be white/washed out. Try ONE
     `user.env` change at a time if needed: `LARP_AMBIENT_FILL=0.1` (brighter fill) or `0.02`
     (dimmer), `LARP_AMBIENT_FLOOR=0.2`, `LARP_AMBIENT_SKY=0`, `LARP_AMBIENT_LOCAL=0`,
     `LARP_EXPOSURE=0.5` / `-0.5`; or `LARP_SCREEN_PROBES_TRACE=1` (with optional
     `LARP_SCREEN_PROBES_GAIN=0.5`) to bring the traced bounce light back with the new cap/gain.
     Report scene + exact lines + screenshot for each look.
   - Compare with stable on the same route/save/settings: stale fog/cloud tiles in open sky
     (view-slack), hitches/pop-in on first use, any new visual holes/artifacts, crashes/device
     removals. Keep caches separate between packages.
   - `logs\play.log` also shows the ambient fill line with `fill`, `fill_in_scene_units`,
     `sky_share`, `floor`; report it when testing lighting.
   - Report frame lines/FPS only as observations; no performance result is claimed until measured.

## How to report

Open an issue: [testing-report template](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)
(or use [TESTING-REPORT-TEMPLATE.md](TESTING-REPORT-TEMPLATE.md)). Include:
- exact zip filename + SHA-256, whether it was this test build, 2026-12-18, or stable `nacho-v1.0.10`
- GPU/VRAM, driver version, CPU, RAM, Windows version, display/output resolution + scaling
- fresh or warm cache, route/settings, what happened, expected vs actual
- `logs\play.log` (zipped), `user.env`, `nacho-build-record.txt`; `options.ini`,
  `nacho-theme.ini`, `launcher.ini` if present; `data\7952987A\crashes.log` only if present
- screenshots/short clip for visual issues (lighting, corner recording), and whether it crashed
  (with any error dialog text). If GitHub refuses `user.env`, paste its text into the issue.
Review logs/screenshots for personal info; do not upload game files or copyrighted assets.
