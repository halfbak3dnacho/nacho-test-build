# nacho public test builds (RDNA 1 low-tier)

This is the public **test build** repository for low-tier `nacho` updates. It is **not
the stable release**. The stable low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.11](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.11).

> **2026-12-22-r2 build: NOT yet run on hardware by the packager.** It follows the 2026-12-21
> test build, which was tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM):
> launches, runs in the world and is playable. The 2026-12-22-r2 engine was verified by unit
> tests, shader compilation, independent static review (PEACHES) and Haiku review only; your
> `logs\play.log` is the first hardware check of the new exposure log (Step 1). It is still a
> test build - feedback is wanted, other RDNA 1 cards and drivers are not yet validated, and no
> FPS, performance or broad stability claim is made. Keep the standard package as your
> default/fallback:
> [nacho-low-tier.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.11/nacho-low-tier.zip).
>
> **The first 2026-12-22 build (engine `417f963`) is withdrawn - do not use it.** Its exposure
> guard only hooked compute dispatch paths; `PS_CalculateExposure` is a pixel shader, so the log
> could show the capture line but no `follows` line and no exposure samples. Use this r2 build.

## Latest release: [nacho-test-2026-12-22-r2](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22-r2)

Naming: test builds use `nacho-test-YYYY-MM-DD` (release tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`; this fix-up of the same day is `nacho-test-2026-12-22-r2` / `nacho-test-build-2026-12-22-r2.zip`.

**Status:** not yet hardware-run (see above). White-out work for the RX 5600 XT: the ambient fill
cuts the sky's light in rooms the title marks as rooms (default on), the missing `ambient fill`
log line is fixed, and the exposure guard pass now follows the **pixel** draw of
`PS_CalculateExposure` (draw, indexed, mesh, indirect graphics/mesh-record paths) to log the
title's real exposure E and 2^E (log only by default). **Two-step test:** Step 1 = default build
(log only); send `logs\play.log` and accept only if it shows the capture line, the `follows` line,
samples with `two ~ 2^e` and no layout/no-view WARN; Step 2 = only then add
`LARP_EXPOSURE_RISE=0.02` to `user.env` and compare.

### Test build
- Asset: [`nacho-test-build-2026-12-22-r2.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-test-build-2026-12-22-r2.zip)
  - size: 85,480,573 bytes
  - SHA-256: `6B56FE0908132A9987CAD49370E94E01A9A5C3A7FEFED595C01F22CE0EB68B21`
- Sidecar: [`nacho-test-build-2026-12-22-r2.sha256.txt`](nacho-test-build-2026-12-22-r2.sha256.txt)
- Engine `bin\larp.exe` (16,716,800 bytes, SHA-256
  `25B2D403E2CEE7AF07428A1FC9EB54847BCF3DF677CC48F7574BCA3B632E5922`): LumeGX 1.0.8 (`d9b9e5e`) rebuilt with the F1 / F5 / view-slack /
  dstorage-test patches, `9a411b6` (tested on RDNA 1 in the 2026-12-21 build: Series S 1080p
  swap-chain cap, ambient fill exposure scaling, traced screen-probe light off by default),
  `417f963` and `54d687f`:
  - **Exposure guard follows the pixel draw** (`54d687f`): at bind the pipeline stages are
    checked for `PS_CalculateExposure` (`00fae01469d3945d`); after the draw ran the guard pass is
    recorded directly behind it (draw, indexed draw, mesh dispatch direct/records,
    execute_indirect graphics and mesh-record branches). Exposure pipelines are never
    deferred/batched/records; the compute paths are unchanged and the graphics hook does not
    touch the stencil mask/ambient state.
  - **Exposure log**: `exposure: a small buffer view PS_CalculateExposure writes ...` (capture);
    `exposure: the guard pass follows PS_CalculateExposure's state buffer ...` with address,
    bytes, format, candidates, rise, lower, upper, title_upper (first sample and new buffer);
    and at most every 5 s (plus first sample and status change) `exposure: PS_CalculateExposure's
    exposure E and 2^E ...` with `e`, `two`, `e_after`, `held`, `reset`, `over_upper`, `lower`,
    `upper`, `title_upper`, `rise`, `fps`, `ev_per_s`, counts. A good sample has `two ~ 2^e`
    and no WARN. `LARP_EXPOSURE_LOG=0` silences it (default ON on non-RT hosts).
  - **Capture safety**: captured view bounds-checked against its host copy before the guard
    view is made; `candidates` count in the `follows` line; `LARP_EXPOSURE_RISE` refuses to
    write when >1 candidate view was bound in that bind or a sample failed the (2^E, E) layout
    check (warn once; resumes on a new target/valid sample); a second draw under one bind logs
    the right warning (one guard a bind); read-only guard holds the copy for the list.
  - **Rise cap** (`LARP_EXPOSURE_RISE=<EV per frame>`; 0.02 was the tried value): OFF by default
    in this build. Enable only after Step 1's log is clean; never raises E, never under the
    lower bound, leaves falls alone.
  - **Ambient fill log fixed** (`417f963`): prints once on the first fill and carries
    `room_sky`; **room-mark sky cut** (`LARP_AMBIENT_ROOM_SKY`, default ON on non-RT hosts;
    `0`/`off` = old behaviour) cuts the fill's sky term in rooms marked by the title when the
    interior mask is absent.
  - Log-only mode is read-only. Tests: larp-gpu 188 passed / 14 ignored (default), diagnostics
    build compiles; shader compile test includes the guard shader. Reviews: PEACHES static
    review REVIEW-20261222-01-A (blocker + capture-safety findings addressed) and Haiku
    re-review APPROVE for `54d687f`. The local no-RT run on RX 9060 XT / 9070 is blocked by the
    fork's pre-existing `amdxc64.dll` crash (the 2026-12-21 exe crashes identically as a
    control); test on RDNA 1.
  - 162 official shader-replace files unchanged.
- Launcher: unchanged from 2026-12-21 - `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), v3 with GPU / TIER
  auto-detect and Options overlay.

### Source assets and public build repository (GPL-3.0-or-later, see LICENSE)

**Whole build + complete source in one public repo:**
[halfbak3dnacho/nacho-low-tier](https://github.com/halfbak3dnacho/nacho-low-tier) - the
playable low-tier build is at the repository root (this r2 build: `bin\`, `data\`,
`Play Nacho Launcher.exe`, package READMEs) together with the complete engine source
(`main` = engine `54d687f`) and launcher v3 source (`launcher\`). Click the green **Code**
button and choose **Download ZIP** to download the whole build, or `git clone` it.

The source assets attached to this release remain for reference:
- [`nacho-lume-engine-source-54d687f.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-lume-engine-source-54d687f.zip)
  - 17,533,832 bytes (SHA-256 `158D41437707E230430BAB6E6BBC04676EFAE05CB5F1B8FBF9F9479D7A57A772`) - complete corresponding source of the engine `bin\larp.exe` above
    (`git archive` of commit `54d687f` = LumeGX 1.0.8 `d9b9e5e` + F1/F5 `f760c72` +
    view-slack `1954383` + dstorage test `ae7bd77` + `9a411b6` + `417f963` + `54d687f`).
- [`nacho-launcher-v3-source.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-launcher-v3-source.zip)
  - 84,901 bytes (SHA-256 `FC86D608262688E36213DAE9E103827DE4D497DF0917D8E6963D9E4A70161BD5`) - Play Nacho Launcher v3 source, unchanged from 2026-12-21.

## Previous test builds

### [nacho-test-2026-12-22](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22) - WITHDRAWN / superseded by r2
First 2026-12-22 build, engine `417f963` (zip 85,484,184 bytes, SHA-256
`E5839E31226F1963C7D97654B8B6C125E9B532EAB681FBD6B1C172ADADD4C2B1`, engine `bin\larp.exe`
16,712,704 bytes SHA-256 `E695EA9F3D654520E8C3EA19D6BB620711A170456DE6C9DF9539FEBC367E94D1`). It
lacked the pixel-draw exposure hook (no `follows`/sample lines). Kept only for history - do not use.

### [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21)
Tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): launches, runs in the world
and is playable. Kept for rollback/comparison. `nacho-test-build-2026-12-21.zip` (85,466,165 bytes,
SHA-256 `DE94B7B94D36A9077965526159304400D2D381B69D84D68CDAF4307E63E22FFF`), engine `bin\larp.exe`
16,675,840 bytes SHA-256 `3B041EF299A7A176433E0720A8E72A04295993E6219DDCF0CE079CFCE985C74C`
(`9a411b6`).

### [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218)
Kept for rollback/comparison. `nacho-public-test-20261218.zip` (84,194,036 bytes, SHA-256
`052C828185D4EC3BF9DDC90710BCE1AAE392A03099140D15CC3934DBFFEDA32D`), engine `bin\larp.exe`
16,671,232 bytes SHA-256 `A86A99661AF3553E5FEB291261E00C594101D4D6325C6B0F578D6B8059644704`
(LumeGX 1.0.8 + F1/F5 + view-slack + dstorage test), same v3 launcher.

## Please test and report

Read **[TESTING.md](TESTING.md)** for the full checklist. Report via
**[Issues](https://github.com/halfbak3dnacho/nacho-test-build/issues/new?template=testing-report.md)**
with the exact zip SHA, GPU/VRAM, driver, CPU/RAM, Windows version, fresh/warm cache, route/settings,
`logs\play.log` (zipped), screenshots for visual issues, and whether it crashed or looked worse.
RDNA 1 testers (RX 5000 series / related RDNA 1 Radeon Pro cards; 6-8 GB target) are wanted.
4 GB/3 GB cards are not validated and may not run well.

## Source and license

- Engine: modified LumeGX 1.0.8 by gabztoo and contributors (GPL-3.0-or-later), plus the
  patches and commits listed above; the whole build and complete corresponding source are
  in the public build repository
  [halfbak3dnacho/nacho-low-tier](https://github.com/halfbak3dnacho/nacho-low-tier)
  (`main` = engine `54d687f` + launcher v3 source + build files at the root; green
  **Code** -> **Download ZIP**). The
  `nacho-lume-engine-source-54d687f.zip` release asset remains for reference. Upstream
  stable source notes:
  [halfbak3dnacho/nacho SOURCE.md](https://github.com/halfbak3dnacho/nacho/blob/main/SOURCE.md).
- Launcher: `Play Nacho Launcher.exe` source is `launcher/` in
  [halfbak3dnacho/nacho-low-tier](https://github.com/halfbak3dnacho/nacho-low-tier)
  (GPL-3.0-or-later; the `nacho-launcher-v3-source.zip` release asset remains for
  reference); the unchanged upstream `LumeGX Launcher.exe` (LumeGX Vista by
  dgm21, GPL-3.0-or-later) is bundled as-is in the package.
- This test package contains no game files. Not affiliated with Rockstar Games or Take-Two
  Interactive.
