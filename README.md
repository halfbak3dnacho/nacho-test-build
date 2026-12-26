# nacho public test builds (RDNA 1 low-tier)

This is the public **test build** repository for low-tier `nacho` updates: test docs, feedback
and the **build source** (`source/`). It is **not the stable release**. The stable low-tier build
(compiled package, no saves) is the
[nacho-v1.0.11 release of halfbak3dnacho/Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1/releases/tag/nacho-v1.0.11);
its source is the Nacho-RDNA1 repository at tag `nacho-v1.0.11`.

## Test build 2026-12-25-r6 (shader/translation pack, engine `dece672`) - FAST_FP + 11 new / 2 upgraded replacements (117 total)

**FAST_FP, 11 new and 2 upgraded shader replacements, and 2 water interface sidecars; F10/F9, launcher v3.2
and all r3/r4/r5 defaults unchanged.** r6 is engine `dece672` on top of r5 `d6e8a58`; Play Nacho
Launcher v3.2 (unchanged) and `LARP_EXPOSURE_LOG` / `LARP_AMBIENT_ROOM_SKY` stay off by default. Supersedes r5
for shader/translation testing; r5 remains the fallback.

- **`bin\shader-replace`: 188 files = 117 `.dxil` replacements + 64 `.views` + 7 `.interface`.** r5 had 175
  (106 + 64 + 5); 173 of r5's files are byte-identical. Two `.dxil` were upgraded to RDNA versions:
  `456f02b52910aabc.pixel`, `fd46520032208bed.compute`. Eleven `.dxil` were added: `0908c3a85098c08c.compute`,
  `2d0cace65bc05bb2.pixel` (hair), `2dc364df5d3278b8.compute`, `34fb51b8a0312e82.compute`,
  `6f225b641c5b0708.compute`, `8cb27ccf2d50c606.compute`, `940c2635dc1312f4.compute`,
  `a25ed0e3d4d521ba.compute`, `b1317a69b11072be.compute`, `eae3498e6553afa8.compute`,
  `f0c91b4d2578f5bf.compute`. Two `.interface` were added for `6871d6e4b3ac9a10.compute` and
  `926c46bab3b86bd6.compute` (water passes that do not translate; now replaced without a translation).
- **`FAST_FP`** (`LARP_SHADER_OPT` bit 512; default-on 40-hash `LARP_FAST_FP_HASHES` list): nearest-even f16
  narrowing uses hardware `legacyF32ToF16`; native `FMax`/`FMin`; round-toward-zero callers and passing exact
  `half_check` paths stay exact. Fast-math tradeoff on listed programs; `LARP_FAST_FP_HASHES=0` disables it.
  Per-program membership is in the shader cache rules digest, so list edits only re-translate affected programs.
- **Credits:** VODKA v0.8.1 (five computes + `water_transmission.hlsli` + `fast_fp`), Tequila v0.6.0 (six
  computes, four with VODKA v1.5.0-pre.4 RDNA versions), VODKA v1.5.0-pre.4 (`2dc364df`, `34fb51b8`,
  `940c2635`, `f0c91b4d`, `456f02b5`, hair `2d0cace6`), larp-more-better v0.8.1 (`f16_short`). Pulled through
  the Nacho Cheese high-tier tree and adapted where stated; full text in `SOURCE.md` and HLSL headers.
- **Defaults unchanged / not a texture-streaming change:** `user.env` keeps the opt-in texture-distance note;
  shader replacements and FAST_FP do not change texture loading, budget or LOD distances.
- Engine `bin\larp.exe`: 16,842,240 bytes, SHA-256 `A8FD50C263D2D713E0D62CAB028B30BAC33A72DA107D4566F7B97FE49400812F` (test-build repo commit `dece672b6cdcc75e022a8de2390c24094942a0b9` =
  r5 `d6e8a58` + FAST_FP + 11 new / 2 upgraded HLSLs + 2 interface sidecars; engine snapshot
  `nacho-lume-engine-source-dece672.zip`). Launcher `Play Nacho Launcher.exe` v3.2 unchanged:
  97,280 bytes, SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`. No saves in the zip.
- **RDNA 1 status: NOT yet hardware-run by the packager.** Offline checks: `cargo build --release --locked -p
  larp` OK; `cargo test --release --locked -p larp-shader --lib` 105 passed / 0 failed / 5 ignored; loader on the
  staged 188-file folder `usable=117 with_structure_views=64 with_interface=7 refused=0`; filtered translation
  of the 15 affected hashes (`I:\GTA6\ROGUE`, AMD host, wave64) 15/15 replaced, 15/15 validated, 15/15
  pipelines, 0 refused; FAST_FP default vs `off` shrinks `f8425d3c03df62a0` 47,484 -> 22,520 B and leaves
  out-of-list `4e35b816f2f91d68` identical.
- Release assets: `nacho-test-build-2026-12-25-r6.zip` (85,310,853 bytes, SHA-256 `E4257E4ABCE3B3DA046D09A0CA7814E67FCC88C4C0D4968907F14D98721341D1`), `nacho-test-build-2026-12-25-r6.sha256.txt`,
  `nacho-lume-engine-source-dece672.zip` (17,886,729 bytes, SHA-256 `A08E4433CAA367884DD1646BA82365D115C6D1A7F290B00AE8A0FB251097F03F`), `nacho-launcher-v3-source.zip` (85,119 bytes,
  SHA-256 `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Fallback: r5 or stable `nacho-v1.0.11` (Nacho-RDNA1). Quick rollback: restore r5's `bin\larp.exe` and
  `bin\shader-replace` folder (or the r5 zip).

## Previous test build 2026-12-25-r5 (shader pack, engine `d6e8a58`) - 13 more shader replacements (106 total) + f16_short

**Shader pack: 13 more compiled shader replacements (106 `.dxil` total) + bit-exact `f16_short` narrowing;
F10/F9, launcher v3.2 and all r3/r4 defaults unchanged.** r5 is engine `d6e8a58` on top of r4 build 2
`9bd596c`; Play Nacho Launcher v3.2 (unchanged) and `LARP_EXPOSURE_LOG` / `LARP_AMBIENT_ROOM_SKY` stay off
by default. Supersedes r4 build 2 for shader testing; r4 build 2 remains the fallback.

- **`bin\shader-replace`: 175 files = 106 `.dxil` replacements + 64 `.views` + 5 `.interface`.** r4's 162
  files are byte-identical; 13 new `.dxil` files were added: `19acd330dacc8f32.pixel`,
  `2809db6c31de483d.compute`, `2af15279e972b948.pixel`, `43e24028d4a1faef.pixel`, `43fc2af1f70920f1.pixel`,
  `456f02b52910aabc.pixel`, `64ea0f3428db6a24.pixel`, `6539386abadf88c7.pixel`, `6697dff15287e544.compute`,
  `9d1d228b02e56a96.compute`, `a9a0b814cd938ec0.pixel`, `d9fcb8a4425fc59b.pixel`, `e732a8b4bea4c0dd.vertex`.
  Each replaces only the translated code of that title program; the host interface (bindings) still comes
  from the translation and is checked by `shader_replace.rs`.
- **`f16_short` narrowing:** non-FAST_FP f32->f16 conversions in translated programs use the bit-exact short
  form ported from larp-more-better v0.8.1 (same bits for normal/subnormal/zero/inf/NaN; fewer instructions);
  unit test `f16_short_model_matches_the_emulation` added.
- **Not a texture-streaming change:** these files replace shader code; texture streaming, `stream_budget`,
  `texture_detail=full`, `lod_scale=0.25`, `grass_lod=0.5` and `tex_lod_scale_*=0.5` are unchanged. The zip's
  `user.env` has the opt-in texture-distance experiment (not defaults) and `README-FIRST-nacho.txt` explains it.
- Engine `bin\larp.exe`: 16,830,976 bytes, SHA-256 `F945471B11F50A3AD4329F306D85BC6F794500BCCDAB37DF281E56FB3E3CC71A` (test-build repo commit `d6e8a589785e4fb04e48eeab2bccadec185bcbe9` = r4
  build 2 engine `9bd596c` + the 13 HLSLs/headers + `f16_short`; engine snapshot `nacho-lume-engine-source-d6e8a58.zip`).
  Launcher `Play Nacho Launcher.exe` v3.2 unchanged: 97,280 bytes, SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`. No saves in the zip.
- **RDNA 1 status: NOT yet hardware-run by the packager.** Offline checks on this tree: `cargo build --release
  --locked -p larp` OK; `cargo test -p larp-gpu --lib` 192 passed / 15 ignored; `cargo test -p larp-hle --lib`
  225 passed / 4 ignored; `cargo test -p larp-shader --lib` 101 passed; `cargo test -p larp-core --lib i18n`
  3 passed + 2 **pre-existing** failures unrelated to r5 (9 bundled catalogs vs test expecting 11 incl. `ru`;
  identical at r4 base `6b1243c`). Loader on the staged 175-file folder: `usable=106 with_structure_views=64
  with_interface=5 refused=0`. Filtered translation of the 13 new hashes (`larp.exe translate --validate
  --pipelines --list I:\GTA6\ROGUE`, `LARP_TRANSLATE_ONLY`, AMD host, wave64): 13/13 containers `replaced by`,
  `validated`, `pipeline created`; `13 programs by our own code; 0 replacements refused, 0 for programs that
  do not translate`.
- Release assets: `nacho-test-build-2026-12-25-r5.zip` (85,160,558 bytes, SHA-256 `64EB4B10C23864D3D7F855C6CE4A5A9771D24015586801E85D360C719CA85BA4`), `nacho-test-build-2026-12-25-r5.sha256.txt`, `nacho-lume-engine-source-d6e8a58.zip` (17,784,512 bytes,
  SHA-256 `385CC5AA46EB21F5E4B8B64A654BAD51C445F2020779F40FA1582A6083F6DD47`), `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256 `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Fallback: r4 build 2 or stable `nacho-v1.0.11` (Nacho-RDNA1). Rollback without the r4 zip: restore r4's
  `bin\larp.exe` and delete the 13 new `.dxil` files.

## Previous test build 2026-12-24-r4 (build 2, engine `9bd596c`) - play build (launcher v3.2)

**F10 Sol look (mouse, sliders, Exit tab, reset warnings) + F9 painted performance card.** r4 is
engine `9bd596c` on top of r3 `fb30abe` and Play Nacho Launcher v3.2 (unchanged). r3 defaults
stay: `LARP_EXPOSURE_LOG` and `LARP_AMBIENT_ROOM_SKY` off by default. Supersedes r3 for testing the
F10/F9 work; r3 stays the fallback.

- **F10 Sol look ported to low-tier:** mouse hover/click/slider drag/tab click, sliders for upscaler
  sharpening, exposure, gamma, motion blur limit/scale and mouse sensitivity; low-tier tabs kept
  (Display, Controls with profiles/binds, HUD, Memory, Upscaling, Frames, Performance, Advanced)
  plus a new **Exit** tab (last): `Exit game` row; Enter or click suspends the title like a window
  close (so it can autosave) and ends the game.
- **Defaults listed once:** when a choice carries the default, it is marked `(default)` in place;
  switches and sliders show their real state at default; picking the default stores the default
  again. No more duplicate `title (on)` / `on` or `2` / `title (2)` entries. Classic panel matches.
- **Frame-reset warnings:** the F10 help pane warns when a row is taken by the title's frame reset
  while the game runs; `sync_interval` names its known crash (set it before a session).
- **F9 painted performance card:** F9 cycles off -> small strip -> full card -> off; Sol-coloured
  GDI panels with fps / 1% low / frame time, headline limiter, frame graph, frame generation, VRAM
  use/target/budget, pipelines and copied MB.
- Engine `bin\larp.exe`: 16,831,488 bytes, SHA-256 `6522D4AB41106181D2D203ACF6D65E82443B5C1BE90B07EA6BDD63095901E3E6` (commit `9bd596c7aa99acb45a2baad6a109d3beebce6d65`).
- 162 official LumeGX 1.0.8 shader-replace files unchanged. No saves in the zip.
- Not yet hardware-run by the packager: offline only (`cargo build --release --locked -p larp` OK;
  `cargo test -p larp-gpu` 193 passed / 15 ignored; `cargo test -p larp-hle settings` 43 passed).

**r4 build 2 update:** F9 single-toggle path and card-clock readiness gate (free-model review fixes; engine `9bd596c`).

## Previous test build 2026-12-22-r3 - play build (engine `fb30abe`, launcher v3.1)

**No exposure diagnostics by default, room-sky cut off, intro skip in the launcher.** r3 is the
recommended test build for normal play. It is engine `fb30abe` (9a411b6 + 417f963 + 54d687f +
r3 defaults) and Play Nacho Launcher v3.2:

- `LARP_EXPOSURE_LOG` is **off by default**. The PS_CalculateExposure guard pass only runs when
  `LARP_EXPOSURE_LOG=1` or `LARP_EXPOSURE_RISE=0.02` is set (diagnostics opt-in). A plain launch
  does no per-frame guard work and writes no exposure lines.
- `LARP_AMBIENT_ROOM_SKY` is **off by default** (restores the 9a411b6 fill default). Set
  `LARP_AMBIENT_ROOM_SKY=1` to try the r2 room-mark sky cut.
- DRED and stall diagnostics stay opt-in (engine defaults: `LARP_D3D12_DRED` off, `LARP_STALL_S`
  20 s; the launcher sets neither).
- Launcher v3.2 (97,280 bytes, SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`) passes `-- -skipToIIS` to the title (intro video
  skipped by default) and ships the low-tier profile defaults: `LARP_TEXTURE_DETAIL=full`,
  `LARP_DRAW_SCALE=50%`, `LARP_TRAFFIC_DENSITY=65%`, `LARP_CROWD_DENSITY=65%`; `settings.ini`
  defaults `lod_scale=0.25`, `grass_lod=0.5`, `tex_lod_scale_*=0.5`, `texture_detail=full`.
  Frame generation stays forced off; stream budget 2500; `user.env` overrides.

Motivation: on RDNA 1 hardware r2 (diagnostics ON by default + room-mark sky cut ON) showed
shadow texture flicker, pixelated/blown-out shadows, room lighting swings and stutter from the
constant writes. Feedback wanted: r3 with `logs\play.log` if anything is still off.

- Release assets: `nacho-test-build-2026-12-22-r3.zip` (83,425,913 bytes, SHA-256
  `94676CFAC060EDC0D55F9AB52168037F0981D63CF124C8F53A8B2E7831DFB40E`),
  `nacho-test-build-2026-12-22-r3.sha256.txt`, `nacho-lume-engine-source-fb30abe.zip`
  (17,534,000 bytes, SHA-256 `4D1411DC08892CF3B0B6F4BCF1AF7DC31FBF362B2015815E2B744B35A376C01C`),
  `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256
  `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Source: `source/engine/` at `fb30abe`, `source/launcher/` (v3.2). Not yet hardware-run;
  offline: larp-gpu 188 passed / 14 ignored, launcher self-test + contract test pass.
- Fallback: stable `nacho-v1.0.11` (Nacho-RDNA1) or the 2026-12-21 test build (engine 9a411b6).

> **2026-12-22-r2 build: NOT yet run on hardware by the packager.** It follows the 2026-12-21
> test build, which was tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM):
> launches, runs in the world and is playable. The 2026-12-22-r2 engine was verified by unit
> tests, shader compilation, independent static review (PEACHES) and Haiku review only; your
> `logs\play.log` is the first hardware check of the new exposure log (Step 1). It is still a
> test build - feedback is wanted, other RDNA 1 cards and drivers are not yet validated, and no
> FPS, performance or broad stability claim is made. Keep the standard package as your
> default/fallback:
> [nacho-low-tier.zip](https://github.com/halfbak3dnacho/Nacho-RDNA1/releases/download/nacho-v1.0.11/nacho-low-tier.zip).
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
  - size: 83,420,464 bytes
  - SHA-256: `44FE97924B0A978F2BA6CDDC4E8833BA60D8C47A2CFE67575FF2367701414671`
- Sidecar: [`nacho-test-build-2026-12-22-r2.sha256.txt`](nacho-test-build-2026-12-22-r2.sha256.txt)
- Repacked 2026-12-22: **no saves are included** - `data\` (saves/storage) was removed from the zip and the bundled READMEs now say the game starts with a fresh save; engine, launcher, shaders and all other files are byte-identical to the first publication (same engine/launcher SHAs below) and the new zip size/SHA-256 reflect only that repack.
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

### Build source in this repository (GPL-3.0-or-later, see LICENSE)

The build source of the r2 test build is in this repository:

- [`source/engine/`](source/engine/) - complete engine workspace source at commit `54d687f`
  (LumeGX 1.0.8 `d9b9e5e` + F1/F5 `f760c72` + view-slack `1954383` + dstorage test `ae7bd77` +
  `9a411b6` + `417f963` + `54d687f`; upstream `.github/` removed). Build with
  `cargo build --release --locked` (Rust 1.98.1, pinned by `rust-toolchain.toml`).
- [`source/launcher/`](source/launcher/) - Play Nacho Launcher v3 source (unchanged from
  2026-12-21). Build with `powershell -File build.ps1`; see
  [`source/launcher/README.md`](source/launcher/README.md).
- Full provenance, commit list and build commands: [SOURCE.md](SOURCE.md).

The same source is also attached to the r2 release as snapshot zips:
- [`nacho-lume-engine-source-54d687f.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-lume-engine-source-54d687f.zip)
  - 17,533,832 bytes (SHA-256 `158D41437707E230430BAB6E6BBC04676EFAE05CB5F1B8FBF9F9479D7A57A772`) - `git archive` of commit `54d687f`.
- [`nacho-launcher-v3-source.zip`](https://github.com/halfbak3dnacho/nacho-test-build/releases/download/nacho-test-2026-12-22-r2/nacho-launcher-v3-source.zip)
  - 84,901 bytes (SHA-256 `FC86D608262688E36213DAE9E103827DE4D497DF0917D8E6963D9E4A70161BD5`) - Play Nacho Launcher v3 source.

**Stable v1.0.11 (engine `9a411b6` + Play Nacho Launcher v3):**
[halfbak3dnacho/Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1) holds the stable
source (tag `nacho-v1.0.11`); the compiled package (no saves) is the
[`nacho-low-tier.zip`](https://github.com/halfbak3dnacho/Nacho-RDNA1/releases/download/nacho-v1.0.11/nacho-low-tier.zip)
asset of its `nacho-v1.0.11` release.

## Previous test builds

### [nacho-test-2026-12-22](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-22) - WITHDRAWN / superseded by r2
First 2026-12-22 build, engine `417f963` (zip 83,418,991 bytes, SHA-256
`CDDA2D16825E1D41E6CCC642BDF5782BEC5820D9723F9B5937223507280176D9`, engine `bin\larp.exe`
16,712,704 bytes SHA-256 `E695EA9F3D654520E8C3EA19D6BB620711A170456DE6C9DF9539FEBC367E94D1`). It
lacked the pixel-draw exposure hook (no `follows`/sample lines). Kept only for history - do not use. Repacked 2026-12-22 without saves (`data\` removed; binaries/shaders unchanged).

### [nacho-test-2026-12-21](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-test-2026-12-21)
Tested on RDNA 1 hardware (RX 5600 XT 6 GB, Ryzen 5 5500, 32 GB RAM): launches, runs in the world
and is playable. Kept for rollback/comparison. `nacho-test-build-2026-12-21.zip` (83,406,701 bytes,
SHA-256 `AAC035F131F314A257EB71BA74B5CA8D3EFB64D99B83DE5101C089BA5D3BF1D3`; repacked 2026-12-22 without saves, binaries/shaders unchanged), engine `bin\larp.exe`
16,675,840 bytes SHA-256 `3B041EF299A7A176433E0720A8E72A04295993E6219DDCF0CE079CFCE985C74C`
(`9a411b6`).

### [nacho-testing-20261218](https://github.com/halfbak3dnacho/nacho-test-build/releases/tag/nacho-testing-20261218)
Kept for rollback/comparison. `nacho-public-test-20261218.zip` (83,399,857 bytes, SHA-256
`9B3F1CED8E5BC6A2D8C1B7F13311BE8B689049C055831E08EA1AF602FB1B754F`; repacked 2026-12-22 without saves, binaries/shaders unchanged), engine `bin\larp.exe`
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

- Engine: modified LumeGX 1.0.8 by gabztoo and contributors (GPL-3.0-or-later; pulled from and
  modified/adapted here, not an exact merge), including SonicRaT's replacement-shader work
  (LumeGX-RDNA1 PR #45 / commit `4cd580f`), plus the patches and commits listed above. LumeGX is
  itself a modified version of larp-amd / larp / VIctory by Marvisak and contributors
  (https://github.com/Marvisak/VIctory, GPL-3.0-or-later). Complete corresponding source of this test build is
  `source/engine/` in this repository (also attached as `nacho-lume-engine-source-54d687f.zip`).
  See [SOURCE.md](SOURCE.md) and the stable source notes in
  [halfbak3dnacho/Nacho-RDNA1 SOURCE.md](https://github.com/halfbak3dnacho/Nacho-RDNA1/blob/main/SOURCE.md).
- Launcher: `Play Nacho Launcher.exe` source is `source/launcher/` in this repository (also
  attached as `nacho-launcher-v3-source.zip`, GPL-3.0-or-later); the unchanged upstream
  `LumeGX Launcher.exe` (LumeGX Vista by dgm21, GPL-3.0-or-later) is bundled as-is in the package.
- These test packages contain no game files and no saves. Not affiliated with Rockstar Games or
  Take-Two Interactive.
