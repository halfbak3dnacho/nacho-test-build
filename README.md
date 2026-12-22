# nacho public test builds (RDNA 1 low-tier)

This is the public **test build** repository for low-tier `nacho` updates. It is **not
the stable release**. The stable low-tier build stays at
[halfbak3dnacho/nacho release nacho-v1.0.10](https://github.com/halfbak3dnacho/nacho/releases/tag/nacho-v1.0.10).

> **2026-12-22 build: NOT yet run on hardware by the packager.** It follows the 2026-12-21
> test build, which was tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM):
> launches, runs in the world and is playable. The 2026-12-22 engine was verified by unit
> tests, shader compilation and Haiku review only; your `logs\play.log` is the first hardware
> check of the new exposure log. It is still a test build - feedback is wanted, other RDNA 1
> cards and drivers are not yet validated, and no FPS, performance or broad stability claim is
> made. Keep the standard package as your default/fallback:
> [nacho-low-tier.zip](https://github.com/halfbak3dnacho/nacho/releases/download/nacho-v1.0.10/nacho-low-tier.zip).

## Latest release: [nacho-test-2026-12-22](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22)

Naming: test builds use `nacho-test-YYYY-MM-DD` (release tag), `nacho-test-build-YYYY-MM-DD.zip` and `nacho-test-build-YYYY-MM-DD.sha256.txt`. The 2026-12-22 zip keeps the internal archive root `nacho-public-test-20261222/`.

**Status:** not yet hardware-run (see above). White-out work for the RX 5600 XT: the ambient fill
now cuts the sky's light in rooms the title marks as rooms (default on), the missing `ambient fill`
log line is fixed, and a new exposure guard pass logs the title's real exposure E and 2^E from
`PS_CalculateExposure` (log only by default). **Two-step test:** Step 1 = default build (log only);
send `logs\play.log`. Step 2 = only after Step 1's log shows the capture line and samples with
two ~ 2^e, add `LARP_EXPOSURE_RISE=0.02` to `user.env` and compare.

### Test build
- Asset: [`nacho-test-build-2026-12-22.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22/nacho-test-build-2026-12-22.zip)
  - size: 85,484,184 bytes
  - SHA-256: `E5839E31226F1963C7D97654B8B6C125E9B532EAB681FBD6B1C172ADADD4C2B1`
- Sidecar: [`nacho-test-build-2026-12-22.sha256.txt`](nacho-test-build-2026-12-22.sha256.txt)
- Engine `bin\larp.exe` (16,712,704 bytes, SHA-256
  `E695EA9F3D654520E8C3EA19D6BB620711A170456DE6C9DF9539FEBC367E94D1`): LumeGX 1.0.8 (`d9b9e5e`) rebuilt with the F1 / F5 / view-slack /
  dstorage-test patches, `9a411b6` (tested on RDNA 1 in the 2026-12-21 build: Series S 1080p
  swap-chain cap, ambient fill exposure scaling, traced screen-probe light off by default) and
  commit `417f963`:
  - **Ambient fill log fixed**: the `ambient fill: ...` line now prints once on the first fill
    (the old check never fired when a probe pass had taken a slot first) and carries `room_sky`.
  - **Room-mark sky cut** (`LARP_AMBIENT_ROOM_SKY`, default ON on cards without ray tracing;
    `0`/`off` turns it off = old behaviour): when the interior mask is absent (the default), the
    title's own room mark now also counts the screen as inside for the sky's light in the fill
    (0.1x on top of the 0.1x `open_to_sky` already applied), aimed at the whole-screen white
    flashes in rooms/hotel/car at some angles.
  - **Exposure guard pass** behind `PS_CalculateExposure` (`00fae01469d3945d`): captures the small
    unordered buffer view it writes, reads state words 0 (2^E) and 1 (E), validates finite and
    `2^E ~ exp2(E)`, and copies 64 bytes to a read-back ring. Logs `exposure: a small buffer view
    PS_CalculateExposure writes ...` once per candidate and, at most every 5 s (plus first sample
    and status change), `exposure: PS_CalculateExposure's exposure E and 2^E ...` with `e`, `two`,
    `e_after`, `held`, `reset`, `over_upper`, `lower`, `upper`, `title_upper`, `rise`, `fps`,
    `ev_per_s`, counts. `LARP_EXPOSURE_LOG=0` silences it (default ON on non-RT hosts).
  - **Rise cap** (`LARP_EXPOSURE_RISE=<EV per frame>`; 0.02 was the tried value): OFF by default
    in this build. The write path has not run on a real card yet; enable it only after Step 1's
    log is clean. It never raises E, never goes under the lower bound, and leaves falls alone.
  - Log-only mode is read-only. Tests: larp-gpu 188 passed / 14 ignored (default), 190 / 14
    (`--features diagnostics`); shader compile test includes the guard shader; clippy clean on
    added lines (3 pre-existing `ambient.rs` warnings remain); `cargo fmt --check` fails on
    pre-existing unformatted files. Haiku review: code accepted for shipment; two-step test order
    required. The no-RT path on RX 9060 XT / 9070 is blocked by the fork's pre-existing
    `amdxc64.dll` crash (the 2026-12-21 exe crashes identically as a control); test on RDNA 1.
  - 162 official shader-replace files unchanged.
- Launcher: unchanged from 2026-12-21 - `Play Nacho Launcher.exe` (96,768 bytes, SHA-256
  `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176`), v3 with GPU / TIER
  auto-detect and Options overlay.

### Source assets (GPL-3.0-or-later, see LICENSE)
- [`nacho-lume-engine-source-417f963.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22/nacho-lume-engine-source-417f963.zip)
  - 17,532,585 bytes - complete corresponding source of the engine `bin\larp.exe` above
    (`git archive` of commit `417f963` = LumeGX 1.0.8 `d9b9e5e` + F1/F5 `f760c72` +
    view-slack `1954383` + dstorage test `ae7bd77` + `9a411b6` + `417f963`).
- [`nacho-launcher-v3-source.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22/nacho-launcher-v3-source.zip)
  - 84,901 bytes (SHA-256 `FC86D608262688E36213DAE9E103827DE4D497DF0917D8E6963D9E4A70161BD5`) - Play Nacho Launcher v3 source, unchanged from 2026-12-21.

## Previous test build: [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21)

Tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): launches, runs in the world
and is playable. Kept for rollback/comparison. `nacho-test-build-2026-12-21.zip` (85,466,165 bytes,
SHA-256 `DE94B7B94D36A9077965526159304400D2D381B69D84D68CDAF4307E63E22FFF`), engine `bin\larp.exe`
16,675,840 bytes SHA-256 `3B041EF299A7A176433E0720A8E72A04295993E6219DDCF0CE079CFCE985C74C`
(`9a411b6`).

## Earlier test build: [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218)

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
  patches and commits listed above; complete corresponding source is the
  `nacho-lume-engine-source-417f963.zip` release asset. Upstream stable source notes:
  [halfbak3dnacho/nacho SOURCE.md](https://github.com/halfbak3dnacho/nacho/blob/main/SOURCE.md).
- Launcher: `Play Nacho Launcher.exe` source is the `nacho-launcher-v3-source.zip` release
  asset (GPL-3.0-or-later); the unchanged upstream `LumeGX Launcher.exe` (LumeGX Vista by
  dgm21, GPL-3.0-or-later) is bundled as-is in the package.
- This test package contains no game files. Not affiliated with Rockstar Games or Take-Two
  Interactive.
