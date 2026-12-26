## 2026-12-25-r6 (shader/translation pack, engine `dece672`, launcher v3.2) quick checks

1. Launch through `Play Nacho Launcher.exe` as before (intro skip, low-tier profile, unchanged defaults).
2. Play the same route/areas as r5: water/transmission passes, clouds, indirect lighting/final gather, temporal
   resolve, material masks, hair strands, DoF composite and luminance histogram. Watch for black/wrong/missing
   materials, flicker, water artifacts or crashes that were not in r5; note area, F9 fps/VRAM and attach
   `logs\play.log`.
3. FAST_FP check: it is on by default for the 40-hash hot list. If artifacts appear after r6 only in listed
   programs, set `LARP_FAST_FP_HASHES=0` in `user.env` (exact old output) and report whether the artifact goes
   away; compare with r5 first (same save/settings).
4. F9 still cycles off -> small strip -> full card -> off; F10 still opens/closes; a plain launch still logs no
   `exposure:` lines. Texture streaming/LOD is unchanged by r6.
5. Rollback: use the r5 zip, or restore r5's `bin\larp.exe` and `bin\shader-replace` folder.

## 2026-12-25-r5 (shader pack, engine `d6e8a58`, launcher v3.2) quick checks

1. Launch through `Play Nacho Launcher.exe` as before (intro skip, low-tier profile, unchanged defaults).
2. Play the same route/areas as r4: deferred materials, terrain, foliage, vehicles, translucent materials,
   indirect-light volumes and the DoF tile composite. Watch for black/wrong/missing materials, flicker or
   crashes that were not in r4; note the area, F9 fps/VRAM and attach `logs\play.log`.
3. F9 still cycles off -> small strip -> full card -> off; F10 still opens/closes; a plain launch still logs
   no `exposure:` lines.
4. Texture check: r5 does not change texture streaming/LOD. If distant textures look low-res, compare with r4
   first (same save/settings), then try the opt-in texture-distance note at the top of `user.env` one change
   at a time (back up settings.ini; watch F9 VRAM).
5. Rollback: use the r4 build 2 zip, or restore r4 `bin\larp.exe` and delete the 13 new `.dxil` files.

## 2026-12-24-r4 build 2 (engine `9bd596c`) quick checks

1. F9: one press must advance one size only (off -> small strip -> full card -> off).
2. Card-clock: before the host clock threads are ready the F9 card must show no fake 100% GPU limit.

## 2026-12-24-r4 (play build, engine `b39549d`, launcher v3.2) quick checks

1. Launch through `Play Nacho Launcher.exe` (v3.2): intro skip + low-tier profile unchanged.
2. F10: new Sol look; mouse hover/clicks, drag a slider (upscaler sharpening, exposure, gamma,
   motion blur limit/scale, sensitivity); click a tab; click a switch/command.
3. Defaults: `Motion blur` shows the on/off switch at default with no `title (on)` duplicate;
   `Sync interval` lists 1, 2 (default), 3, 4 once; picking the default value stores default again.
4. Exit tab (last): `Exit game` row; Enter or click - game suspends (autosave) and closes.
5. Warnings: highlight `Sync interval` (or another frame-reset row) - pink warning in the help pane.
6. F9: cycle off -> small strip -> full card -> off; check fps, 1% low, limiter headline, graph,
   VRAM rows; F9 again hides. Report any visual glitch with a screenshot and `logs\play.log`.
7. r3 checks still apply: no `exposure:` lines on a plain launch; report dark spots / shadow flicker.

## 2026-12-22-r3 (play build, launcher v3.2) quick checks

0. Launcher v3.2 applies the low-tier profile: texture detail full, draw scale 50% (LARP_DRAW_SCALE), traffic/crowd density 65%, `lod_scale=0.25`, `tex_lod_scale_*=0.5`, `grass_lod=0.5`. Override in `user.env` to compare.


1. Launch through `Play Nacho Launcher.exe` (v3.1): the intro video is skipped (title arg `-skipToIIS`).
2. `logs\play.log` should have NO `exposure:` lines on a plain launch (diagnostics off).
3. Play for a few minutes: report any remaining shadow flicker / pixelated shadows / lighting swings
   or stutter with `logs\play.log` and `user.env`.
4. To run r2's diagnostics on purpose: `LARP_EXPOSURE_LOG=1` (exposure log + guard pass) and/or
   `LARP_AMBIENT_ROOM_SKY=1` (room-mark sky cut) in `user.env`.

# Nacho low-tier public testing guide (2026-12-22-r2 test build)

This is the public **test build** repository for low-tier `nacho` test updates: test docs,
feedback and the **build source** (`source/`). The stable low-tier build (compiled package, no
saves) stays at
[halfbak3dnacho/Nacho-RDNA1 release nacho-v1.0.11](https://github.com/halfbak3dnacho/Nacho-RDNA1/releases/tag/nacho-v1.0.11).

**2026-12-22-r2 build: NOT yet run on hardware by the packager.** It follows the 2026-12-21 test
build, which was tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): launches,
runs in the world and is playable. Verified offline only for 2026-12-22-r2: unit tests, shader
compilation, independent static review (PEACHES) and Haiku review. Your `logs\play.log` is the
first hardware check of the new exposure log (see TWO-STEP TEST below). Keep `nacho-low-tier.zip`
as your default/fallback and roll back if anything misbehaves.

**Do not use the first 2026-12-22 build (engine `417f963`)** - it lacked the pixel-draw exposure
hook, so its log could show the capture line but no `follows`/sample lines. This r2 build
(`54d687f`) replaces it.

## What you can test

Latest release: [nacho-test-2026-12-22-r2](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22-r2)

Naming: test builds use `nacho-test-YYYY-MM-DD` (tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`; this same-day fix-up is `nacho-test-2026-12-22-r2` /
`nacho-test-build-2026-12-22-r2.zip`. Previous builds: [nacho-test-2026-12-22](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22)
(withdrawn), [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21),
[nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218).

### Test build
- File: `nacho-test-build-2026-12-22-r2.zip`
  - size: 83,420,464 bytes
  - SHA-256: `44FE97924B0A978F2BA6CDDC4E8833BA60D8C47A2CFE67575FF2367701414671`
  - download: [nacho-test-build-2026-12-22-r2.zip](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-test-build-2026-12-22-r2.zip)
- Sidecar: [`nacho-test-build-2026-12-22-r2.sha256.txt`](nacho-test-build-2026-12-22-r2.sha256.txt)
- Repacked 2026-12-22: **no saves are included** - `data\` (saves/storage) was removed from the zip and the bundled READMEs now say the game starts with a fresh save; engine, launcher, shaders and all other files are byte-identical to the first publication (same engine/launcher SHAs below) and the new zip size/SHA-256 reflect only that repack.
- Engine `bin\larp.exe` (16,716,800 bytes, SHA-256
  `25B2D403E2CEE7AF07428A1FC9EB54847BCF3DF677CC48F7574BCA3B632E5922`): LumeGX 1.0.8 (`d9b9e5e`) + F1/F5 + view-slack + dstorage exact-fill test +
  `9a411b6` (Series S 1080p swap-chain cap; ambient fill exposure scaling; traced screen-probe
  bounce light OFF by default) + `417f963` + `54d687f`:
  - **Exposure guard follows the pixel draw** (`54d687f`): `PS_CalculateExposure`
    (`00fae01469d3945d`) is a pixel shader; the pipeline is checked at bind and the guard pass is
    recorded after the draw ran in draw, indexed draw, mesh dispatch (direct/records) and
    execute_indirect graphics/mesh-record paths. Exposure pipelines are never deferred/batched/
    records; compute paths unchanged; the graphics hook does not touch the stencil mask/ambient
    state.
  - **Exposure log**: capture line (`exposure: a small buffer view PS_CalculateExposure writes
    ...`), `follows` line (`exposure: the guard pass follows PS_CalculateExposure's state buffer
    ...` with address, bytes, format, candidates, rise, lower, upper, title_upper; first sample
    and new buffer), and sample lines at most every 5 s + first + status change (`exposure:
    PS_CalculateExposure's exposure E and 2^E ...` with `e`, `two`, `e_after`, `held`, `reset`,
    `over_upper`, `lower`, `upper`, `title_upper`, `rise`, `fps`, `ev_per_s`, counts).
    `LARP_EXPOSURE_LOG=0` silences it (default ON on non-RT hosts).
  - **Capture safety**: bounds check of the captured view against its host copy before the
    guard view is made; `candidates` count in the `follows` line; `LARP_EXPOSURE_RISE` refuses
    to write when >1 candidate view was bound in that bind or a sample failed the (2^E, E)
    layout check (warn once; resumes on a new target/valid sample); a second draw under one
    bind logs the right warning (one guard a bind); read-only guard holds the copy for the list
    (no copy-back).
  - **Rise cap OFF by default** (`LARP_EXPOSURE_RISE=0.02` to enable for Step 2 only).
  - From `417f963`: **ambient fill log fixed** (`ambient fill: ...` prints once on the first
    fill and carries `room_sky=true/false`); **room-mark sky cut** (`LARP_AMBIENT_ROOM_SKY`,
    default ON on non-RT hosts; `0`/`off` = old behaviour) cuts the fill's sky term in rooms
    marked by the title when the interior mask is absent.
  - 162 official shader-replace files unchanged.
- Launcher: `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), unchanged from 2026-12-21.
- Source (GPL-3.0-or-later): in this repository under [`source/engine/`](source/engine/)
  (engine workspace at `54d687f`) and [`source/launcher/`](source/launcher/) (Play Nacho
  Launcher v3); see [SOURCE.md](SOURCE.md). The same source is attached to the release as
  `nacho-lume-engine-source-54d687f.zip` (17,533,832 bytes, SHA-256
  `158D41437707E230430BAB6E6BBC04676EFAE05CB5F1B8FBF9F9479D7A57A772`) and
  `nacho-launcher-v3-source.zip` (84,901 bytes). The stable v1.0.11 compiled build (no saves)
  is [nacho-low-tier.zip](https://github.com/halfbak3dnacho/Nacho-RDNA1/releases/download/nacho-v1.0.11/nacho-low-tier.zip);
  its source is [halfbak3dnacho/Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1) at
  tag `nacho-v1.0.11`.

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
   Get-FileHash .\nacho-test-build-2026-12-22-r2.zip -Algorithm SHA256
   ```
   It must match `44FE97924B0A978F2BA6CDDC4E8833BA60D8C47A2CFE67575FF2367701414671`.
   Or: `certutil -hashfile nacho-test-build-2026-12-22-r2.zip SHA256`.
2. **Extract to a new empty folder** (for example `C:\nacho-test-20261222-r2`). Do not extract
   over your stable `nacho` folder or your game folder. Close the game first; keep your stable
   package/saves as backup.
3. **First start.** Double-click `Play Nacho Launcher.exe` and pick the folder containing
   `game_scarlett_master.exe`. First load can be slow while the cache builds; later launches reuse
   `cache\`.
4. **Two-step white-out test (2026-12-22-r2 build; please follow the order):**
   - **Step 1 - log only (default build: add nothing to `user.env`):** play normally, including the
     places where the white flash happened (hotel rooms, crouching next to a car in daytime, camera
     looking up/around in a car over a bright parking lot), for a few minutes. Close the game and
     send `logs\play.log`. Step 1 is accepted only if the log shows:
     - `exposure: a small buffer view PS_CalculateExposure writes` (capture OK);
     - `exposure: the guard pass follows PS_CalculateExposure's state buffer ...` (the pixel-draw
       hook fired; this line is absent in the withdrawn first 2026-12-22 build);
     - exposure sample lines where `two` ~ 2^`e` (status 0), with no WARN "does not look like
       (2^E, E)" and no WARN "... no small unordered buffer view was bound";
     - the `ambient fill: ... room_sky=...` line once.
     Also report whether the white flashes changed with this build (the room-sky cut is active by
     default; `LARP_AMBIENT_ROOM_SKY=0` turns it off for an A/B).
   - **Step 2 - rise cap (only after Step 1's log is clean):** add this line to `user.env` beside
     the launcher, restart: `LARP_EXPOSURE_RISE=0.02`. Compare with the same play without it
     (Step 1 log): look for `held_frames` > 0 / `held=true`, `e_after` < `e`, `over_upper`, and
     `e` vs `upper`/`title_upper`. If Step 1 shows a layout mismatch, multiple candidates, or no
     `follows` line, do NOT set `LARP_EXPOSURE_RISE`.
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
- exact zip filename + SHA-256, whether it was this test build (2026-12-22-r2), 2026-12-21, 2026-12-18, or stable `nacho-v1.0.11`
- GPU/VRAM, driver version, CPU, RAM, Windows version, display/output resolution + scaling
- fresh or warm cache, route/settings, what happened, expected vs actual
- `logs\play.log` (zipped) - required for Step 1 and Step 2; `user.env`, `nacho-build-record.txt`;
  `options.ini`, `nacho-theme.ini`, `launcher.ini` if present; `data\7952987A\crashes.log` only if present
- screenshots/short clip for visual issues (lighting, corner recording, white flashes), and whether
  it crashed (with any error dialog text). If GitHub refuses `user.env`, paste its text into the issue.
Review logs/screenshots for personal info; do not upload game files or copyrighted assets.
