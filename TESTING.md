# Nacho low-tier public testing guide (2026-12-18 test build)

This is the public **test build** repository for untested low-tier `nacho` updates. The stable
low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

**This test build is UNTESTED on RDNA 1 hardware.** Offline unit/contract tests and code review
passed only. No FPS, performance, stability or visual claim is made. Keep `nacho-low-tier.zip` as
your default/fallback and roll back if anything misbehaves.

## What you can test

Release (only build): [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218)

### Test build
- File: `nacho-public-test-20261218.zip`
  - size: 84,194,036 bytes
  - SHA-256: `052C828185D4EC3BF9DDC90710BCE1AAE392A03099140D15CC3934DBFFEDA32D`
  - download: [nacho-public-test-20261218.zip](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-testing-20261218/nacho-public-test-20261218.zip)
- Sidecar: [`nacho-public-test-20261218.sha256.txt`](nacho-public-test-20261218.sha256.txt)
- Engine `bin\larp.exe` (16,671,232 bytes, SHA-256
  `A86A99661AF3553E5FEB291261E00C594101D4D6325C6B0F578D6B8059644704`): LumeGX 1.0.8
  (`d9b9e5e`) + F1 (#3349 blob-only skip + #5242 fill lane, AMD Windows only) + F5 (parallel DXC
  build pool) + view-slack (4 KiB typed-buffer slack; intended stale fog/cloud fix) + dstorage
  exact-fill test only. 162 official shader-replace files unchanged.
- Launcher: `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), updated v3:
  GPU/TIER auto-detect, Options overlay (frame rate 30/40/60, stream budget 2500/2000 MB,
  controls/prompts Auto follow device / Xbox pad / PlayStation pad / Keyboard + mouse),
  themes Medianoche / Sol / Comal / Clasico, Saves / Open logs / Backup / Theme / Options / About.

## Who can help

- Best fit: RDNA 1 cards - Radeon RX 5000 series (RX 5300 / 5500 / 5600 / 5700 family) and related
  RDNA 1 Radeon Pro cards. 6-8 GB cards are the expected target (defaults tuned for RX 5600 XT 6 GB).
- 4 GB and 3 GB cards are **not validated** and may not run well. If you try one and it runs, lower
  `Texture detail` to `2 levels down`, use `FSR Performance`, or drop output resolution if VRAM is
  tight.
- Upstream's engine fix was tested on an RX 5700 XT 8 GB; other Navi 10/12/14 cards are not
  confirmed.
- Please also keep/compare against stable `nacho-v1.0.10` on the same PC/settings when possible;
  same route/save/settings make reports far more useful.

## How to test

1. **Verify the download.** In PowerShell:
   ```powershell
   Get-FileHash .\nacho-public-test-20261218.zip -Algorithm SHA256
   ```
   It must match `052C828185D4EC3BF9DDC90710BCE1AAE392A03099140D15CC3934DBFFEDA32D`.
   Or: `certutil -hashfile nacho-public-test-20261218.zip SHA256`.
2. **Extract to a new empty folder** (for example `C:\nacho-test-20261218`). Do not extract over
   your stable `nacho` folder or your game folder. Close the game first; keep your stable
   package/saves as backup. Delete the old `Play Nacho 5600 XT.lnk` shortcut if present; this
   launcher creates `Play Nacho Launcher.lnk`.
3. **First start.** Double-click `Play Nacho Launcher.exe` and pick the folder containing
   `game_scarlett_master.exe`. First load can be slow while the cache builds; later launches reuse
   `cache\`.
4. **Launcher checks:**
   - GPU / TIER row shows your actual GPU (auto-detected; discrete preferred on hybrid laptops).
   - Options overlay: click Frame rate (30/40/60), Stream budget (2500/2000 MB), Controls/prompts
     (Auto follow device / Xbox pad / PlayStation pad / Keyboard + mouse), FSR frame generation
     (default/3.1 in this test package). Confirm `options.ini` / `user.env` update and survive a
     launcher restart. 2000 MB lowers streaming and textures may pop in; 2500 MB is the default.
   - Themes cycle/persist in `nacho-theme.ini`; Saves, Open logs, Backup (game closed), About work.
   - PLAY starts the game with frame generation still forced OFF and no new crash/hang.
5. **Engine candidate checks (this test build):**
   - First run/menu: let it warm completely, exit normally, then run again warm.
   - Compare with stable on the same route/save/settings: stale fog/cloud tiles in open sky
     (view-slack), hitches/pop-in on first use or background fill, any new visual holes/artifacts,
     crashes/device removals. Keep caches separate between packages; do not clear candidate cache
     between its first and second run.
   - `logs\play.log`: "host pipelines: all made" lines should include `amd_skipped_unasked`; look
     for AMD background fill start/drain lines.
   - Report frame lines/FPS only as observations; no performance result is claimed until measured.

## How to report

Open an issue: [testing-report template](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)
(or use [TESTING-REPORT-TEMPLATE.md](TESTING-REPORT-TEMPLATE.md)). Include:
- exact zip filename + SHA-256, whether it was this test build or stable `nacho-v1.0.10`
- GPU/VRAM, driver version, CPU, RAM, Windows version, display/output resolution
- fresh or warm cache, route/settings, what happened, expected vs actual
- `logs\play.log` (zipped), `options.ini`/`user.env`/`nacho-theme.ini` if relevant, screenshots for
  visual issues, and whether it crashed (with any error dialog text)
Review logs/screenshots for personal info; do not upload game files or copyrighted assets.
