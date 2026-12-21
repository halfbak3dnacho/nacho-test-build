# nacho public test builds (RDNA 1 low-tier)

This is the public **test build** repository for low-tier `nacho` updates. It is **not
the stable release**. The stable low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

> **Tested on RDNA 1 hardware** (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): this build launches,
> runs in the world and is playable. It is still a test build — feedback is wanted, other RDNA 1
> cards and drivers are not yet validated, and no FPS, performance or broad stability claim is
> made. Keep the standard package as your default/fallback:
> [nacho-low-tier.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/nacho-low-tier.zip).

## Latest release: [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21)

Naming: test builds use `nacho-test-YYYY-MM-DD` (release tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`. The earlier 2026-12-18 test build keeps its original names. The 2026-12-21 zip keeps the internal archive root `nacho-public-test-20261221/`; it was rebuilt with the bundled README/build-record text updated to the tested wording (engine, launcher, shaders and all other files unchanged; 5 .txt files changed).

**Status:** first hardware run on RDNA 1 (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM) — launches,
runs in the world and is playable. Feedback is still wanted, especially on the lighting defaults,
Game Bar recording and other RDNA 1 cards.

### Test build
- Asset: [`nacho-test-build-2026-12-21.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-21/nacho-test-build-2026-12-21.zip)
  - size: 85,466,165 bytes
  - SHA-256: `DE94B7B94D36A9077965526159304400D2D381B69D84D68CDAF4307E63E22FFF`
- Sidecar: [`nacho-test-build-2026-12-21.sha256.txt`](nacho-test-build-2026-12-21.sha256.txt)
- Engine `bin\larp.exe` (16,675,840 bytes, SHA-256
  `3B041EF299A7A176433E0720A8E72A04295993E6219DDCF0CE079CFCE985C74C`): LumeGX 1.0.8
  (`d9b9e5e`) rebuilt with the same F1 / F5 / view-slack / dstorage-test patches as 2026-12-18,
  plus commit `9a411b6`:
  - **Series S 1080p swap-chain cap** (ported from our high-tier layer): with no explicit
    `LARP_RESOLUTION` / `settings.ini` resolution, the implicit swap chain is capped at
    1920x1080 instead of being inflated to 3840x2160 by the Series S 4K UI overlay plane
    (the scene is 1920x1080). Fixes Game Bar window recordings showing the picture only in
    the top-left corner and removes the wasted 4K present/upscale step. Explicit resolutions
    still set the swap-chain size exactly.
  - **Ambient fill exposure scaling**: the fallback fill (and its sky share) is scaled by
    `2^-exposure-ceiling`, so it is a share of the shown mean light instead of being
    multiplied up to 8x on screen by the title's +3 EV exposure ceiling (which made even
    `LARP_AMBIENT_FILL=0.005` wash rooms out white).
  - **Traced screen-probe bounce light now OFF by default**: turning it off removed the
    flashing bright blocks/patches around lamps and doorways reported on RX 5600 XT; the
    ambient fill draws instead. `LARP_SCREEN_PROBES_TRACE=1` (or `on/true/yes`) re-enables
    it, `LARP_SCREEN_PROBES_GAIN=0..8` (default 1) scales it, and sky/door-exit light taken
    from last frame's colour is capped at 4x the mean sky luminance.
  - Tests: larp-gpu 187 passed / 14 ignored; larp-hle 224 passed / 5 ignored; release
    `--help` exit 0; Haiku review APPROVE. 162 official shader-replace files unchanged.
- Launcher: unchanged from 2026-12-18 - `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), v3 with GPU / TIER
  auto-detect and Options overlay.

### Source assets (GPL-3.0-or-later, see LICENSE)
- [`nacho-lume-engine-source-9a411b6.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-21/nacho-lume-engine-source-9a411b6.zip)
  - 17,525,153 bytes - complete corresponding source of the engine `bin\larp.exe` above
    (`git archive` of commit `9a411b6` = LumeGX 1.0.8 `d9b9e5e` + F1/F5 `f760c72` +
    view-slack `1954383` + dstorage test `ae7bd77` + this build's changes).
- [`nacho-launcher-v3-source.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-21/nacho-launcher-v3-source.zip)
  - 84,901 bytes - Play Nacho Launcher v3 source (`NachoLauncher.cs`, `MakeIcon.cs`,
    `build.ps1`, `app.manifest`, assets, test scripts, `SOURCE-NOTE.txt`).

## Previous test build: [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218)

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
  candidate patches and commit `9a411b6` listed above; complete corresponding source is the
  `nacho-lume-engine-source-9a411b6.zip` release asset. Upstream stable source notes:
  [halfbak3dnacho/nacho SOURCE.md](https://github.com/halfbak3dnacho/nacho/blob/main/SOURCE.md).
- Launcher: `Play Nacho Launcher.exe` source is the `nacho-launcher-v3-source.zip` release
  asset (GPL-3.0-or-later); the unchanged upstream `LumeGX Launcher.exe` (LumeGX Vista by
  dgm21, GPL-3.0-or-later) is bundled as-is in the package.
- This test package contains no game files. Not affiliated with Rockstar Games or Take-Two
  Interactive.
