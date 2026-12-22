# Nacho low-tier public testing guide (2026-12-22 test build)

This is the public **test build** repository for low-tier `nacho` test updates. The stable
low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

**2026-12-22 build: NOT yet run on hardware by the packager.** It follows the 2026-12-21 test
build, which was tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): launches,
runs in the world and is playable. Verified offline only for 2026-12-22: unit tests, shader
compilation and Haiku review. Your `logs\play.log` is the first hardware check of the new exposure
log (see TWO-STEP TEST below). Keep `nacho-low-tier.zip` as your default/fallback and roll back if
anything misbehaves.

## What you can test

Latest release: [nacho-test-2026-12-22](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22)

Naming: test builds use `nacho-test-YYYY-MM-DD` (tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`; the earlier 2026-12-18 build keeps its original names. The 2026-12-22 zip keeps the internal archive root `nacho-public-test-20261222/`.
(previous: [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21),
[nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218))

### Test build
- File: `nacho-test-build-2026-12-22.zip`
  - size: 85,484,184 bytes
  - SHA-256: `E5839E31226F1963C7D97654B8B6C125E9B532EAB681FBD6B1C172ADADD4C2B1`
  - download: [nacho-test-build-2026-12-22.zip](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22/nacho-test-build-2026-12-22.zip)
- Sidecar: [`nacho-test-build-2026-12-22.sha256.txt`](nacho-test-build-2026-12-22.sha256.txt)
- Engine `bin\larp.exe` (16,712,704 bytes, SHA-256
  `E695EA9F3D654520E8C3EA19D6BB620711A170456DE6C9DF9539FEBC367E94D1`): LumeGX 1.0.8 (`d9b9e5e`) + F1/F5 + view-slack + dstorage exact-fill test +
  `9a411b6` (Series S 1080p swap-chain cap; ambient fill exposure scaling; traced screen-probe
  bounce light OFF by default) + commit `417f963`:
  - **Ambient fill log fixed**: `ambient fill: ...` now prints once on the first fill and carries
    `room_sky=true/false`.
  - **Room-mark sky cut** (`LARP_AMBIENT_ROOM_SKY`, default ON on non-RT hosts; `0`/`off` = old
    behaviour): when the interior mask is absent (the default) the title's room mark also counts
    the screen as inside for the sky term in the fill (0.1x on top of `open_to_sky`'s 0.1x).
  - **Exposure guard pass** behind `PS_CalculateExposure`: logs the capture line (`exposure: a
    small buffer view PS_CalculateExposure writes ...`) and, at most every 5 s, the exposure the
    title actually wrote (`e`, `two`, `e_after`, `held`, `reset`, `over_upper`, `lower`, `upper`,
    `title_upper`, `rise`, `fps`, `ev_per_s`, counts). `LARP_EXPOSURE_LOG=0` silences it.
  - **Rise cap OFF by default** (`LARP_EXPOSURE_RISE=0.02` to enable for Step 2 only).
  - 162 official shader-replace files unchanged.
- Launcher: `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), unchanged from 2026-12-21.
- Source (GPL-3.0-or-later): `nacho-lume-engine-source-417f963.zip` (17,532,585 bytes) and
  `nacho-launcher-v3-source.zip` (84,901 bytes) on the same release.

## Who can help

- Best fit: RDNA 1 cards - Radeon RX 5000 series (RX 5300 / 5500 / 5600 / 5700 family) and related
  RDNA 1 Radeon Pro cards. 6-8 GB cards are the expected target (defaults tuned for RX 5600 XT 6 GB).
- 4 GB and 3 GB cards are **not validated** and may not run well. If you try one and it runs, lower
  `Texture detail` to `2 levels down`, use `FSR Performance`, or drop output resolution if VRAM is
  tight.
- Upstream's engine fix was tested on an RX 5700 XT 8 GB; other Navi 10/12/14 cards are not
  confirmed.
- Do not use an RX 9060 XT / 9070 for the no-ray-tracing path: this fork has a pre-existing
  `amdxc64.dll` compiler crash on RX 9000 cards (the 2026-12-21 exe crashes identically).

## How to test

1. **Verify the download.** In PowerShell:
   ```powershell
   Get-FileHash .\nacho-test-build-2026-12-22.zip -Algorithm SHA256
   ```
   It must match `E5839E31226F1963C7D97654B8B6C125E9B532EAB681FBD6B1C172ADADD4C2B1`.
   Or: `certutil -hashfile nacho-test-build-2026-12-22.zip SHA256`.
2. **Extract to a new empty folder** (for example `C:\nacho-test-20261222`). Do not extract over
   your stable `nacho` folder or your game folder. Close the game first; keep your stable
   package/saves as backup.
3. **First start.** Double-click `Play Nacho Launcher.exe` and pick the folder containing
   `game_scarlett_master.exe`. First load can be slow while the cache builds; later launches reuse
   `cache\`.
4. **Two-step white-out test (2026-12-22 build; please follow the order):**
   - **Step 1 - log only (default build: add nothing to `user.env`):** play normally, including the
     places where the white flash happened (hotel rooms, crouching next to a car in daytime, camera
     looking up/around in a car over a bright parking lot), for a few minutes. Close the game and
     send `logs\play.log`. Step 1 is accepted only if the log shows:
     - `exposure: a small buffer view PS_CalculateExposure writes` (capture OK; if missing, the
       state buffer is a root UAV and the guard is off, so the rise would do nothing anyway);
     - exposure sample lines where `two` ~ 2^`e` (status 0), with no WARN "does not look like
       (2^E, E)" and no WARN "... no small unordered buffer view was bound";
     - the `ambient fill: ... room_sky=...` line once.
     Also report whether the white flashes changed with this build (the room-sky cut is active by
     default; `LARP_AMBIENT_ROOM_SKY=0` turns it off for an A/B).
   - **Step 2 - rise cap (only after Step 1's log is clean):** add this line to `user.env` beside
     the launcher, restart: `LARP_EXPOSURE_RISE=0.02`. Compare with the same play without it
     (Step 1 log): look for `held_frames` > 0 / `held=true`, `e_after` < `e`, `over_upper`, and
     `e` vs `upper`/`title_upper`. If Step 1 shows a layout mismatch, do NOT set
     `LARP_EXPOSURE_RISE`.
   - Switches: `LARP_EXPOSURE_RISE` (default off; `0.02` enables; `off`/`0` off),
     `LARP_AMBIENT_ROOM_SKY` (default on for non-RT; `0`/`off` off), `LARP_EXPOSURE_LOG` (default
     on for non-RT; `0`/`off` off). Order for A/B: Step 1 with rise off first; then Step 2 rise
     on; room-sky off only as a separate A/B.
5. **Engine checks (earlier 2026-12-21 items still apply):**
   - Fresh/default Series S profile: `logs\play.log` should show `swap chain: presenting to a
     window width=1920 height=1080`; Game Bar recordings should show the full frame.
   - Interiors are lit by the ambient fill (traced bounce light off by default). Existing knobs
     still work: `LARP_AMBIENT_FILL=0.1` / `0.02`, `LARP_AMBIENT_FLOOR=0.2`, `LARP_AMBIENT_SKY=0`,
     `LARP_AMBIENT_LOCAL=0`, `LARP_EXPOSURE=0.5` / `-0.5`, `LARP_SCREEN_PROBES_TRACE=1` (with
     optional `LARP_SCREEN_PROBES_GAIN=0.5`).
   - Report frame lines/FPS only as observations; no performance result is claimed until measured.

## How to report

Open an issue: [testing-report template](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)
(or use [TESTING-REPORT-TEMPLATE.md](TESTING-REPORT-TEMPLATE.md)). Include:
- exact zip filename + SHA-256, whether it was this test build, 2026-12-21, 2026-12-18, or stable `nacho-v1.0.10`
- GPU/VRAM, driver version, CPU, RAM, Windows version, display/output resolution + scaling
- fresh or warm cache, route/settings, what happened, expected vs actual
- `logs\play.log` (zipped) - required for Step 1 and Step 2; `user.env`, `nacho-build-record.txt`;
  `options.ini`, `nacho-theme.ini`, `launcher.ini` if present; `data\7952987A\crashes.log` only if present
- screenshots/short clip for visual issues (lighting, corner recording, white flashes), and whether
  it crashed (with any error dialog text). If GitHub refuses `user.env`, paste its text into the issue.
Review logs/screenshots for personal info; do not upload game files or copyrighted assets.
