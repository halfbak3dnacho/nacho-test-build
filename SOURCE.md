# Source, provenance and license (nacho test builds)

This repository holds the public test builds of **nacho**, the low-tier RDNA 1 build for AMD
Radeon RX 5000 series and related RDNA 1 Radeon Pro cards, together with their corresponding
source code under `source/`. Source code only: no game files, no compiled binaries, no saves.

The stable v1.0.11 build (engine `9a411b6` + Play Nacho Launcher v3) lives in
[halfbak3dnacho/Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1): source in the
repository (tag `nacho-v1.0.11`), compiled package as the `nacho-low-tier.zip` release asset.

## Current test build: 2026-12-25-r6 (engine `dece672`, launcher v3.2)

- Engine source: `source/engine/` (test-build repo commit `dece672b6cdcc75e022a8de2390c24094942a0b9` on top of r5 package `af2ed70`: + FAST_FP
  (`LARP_SHADER_OPT` bit 512 + 40-hash `LARP_FAST_FP_HASHES`, per-program rules digest in `emit::by_hash::rules_for`)
  + 11 new / 2 upgraded replacement HLSLs + 2 interface sidecars under `shaders/replace/`; 117 `.hlsl` total).
  Built binary: `bin/larp.exe` 16,842,240 bytes SHA-256 `A8FD50C263D2D713E0D62CAB028B30BAC33A72DA107D4566F7B97FE49400812F`.
- Launcher source: `source/launcher/` (v3.2 unchanged: `-- -skipToIIS` intro skip + low-tier profile
  defaults). Built binary: `Play Nacho Launcher.exe` 97,280 bytes SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`.
- Release source snapshots: `nacho-lume-engine-source-dece672.zip` (17,886,729 bytes, SHA-256 `A08E4433CAA367884DD1646BA82365D115C6D1A7F290B00AE8A0FB251097F03F`),
  `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256 `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Release package: `nacho-test-build-2026-12-25-r6.zip` (85,310,853 bytes, SHA-256 `E4257E4ABCE3B3DA046D09A0CA7814E67FCC88C4C0D4968907F14D98721341D1`) + `nacho-test-build-2026-12-25-r6.sha256.txt`.

## Previous test build: 2026-12-25-r5 (engine `d6e8a58`, launcher v3.2)

- Engine source: `source/engine/` (test-build repo commit `d6e8a589785e4fb04e48eeab2bccadec185bcbe9` on top of r4 package `6b1243c`:
  + 13 replacement HLSLs and headers under `shaders/replace/` + bit-exact `f16_short` narrowing in
  `crates/larp-shader/src/emit/lower.rs` + unit test in `emit/mod.rs`).
  Built binary: `bin/larp.exe` 16,830,976 bytes SHA-256 `F945471B11F50A3AD4329F306D85BC6F794500BCCDAB37DF281E56FB3E3CC71A`.
- Launcher source: `source/launcher/` (v3.2 unchanged: `-- -skipToIIS` intro skip + low-tier profile
  defaults). Built binary: `Play Nacho Launcher.exe` 97,280 bytes SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`.
- Release source snapshots: `nacho-lume-engine-source-d6e8a58.zip` (17,784,512 bytes, SHA-256 `385CC5AA46EB21F5E4B8B64A654BAD51C445F2020779F40FA1582A6083F6DD47`),
  `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256 `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Release package: `nacho-test-build-2026-12-25-r5.zip` (85,160,558 bytes, SHA-256 `64EB4B10C23864D3D7F855C6CE4A5A9771D24015586801E85D360C719CA85BA4`) + `nacho-test-build-2026-12-25-r5.sha256.txt`. Credit-update re-zip: README/credit files only; binaries/shaders unchanged.

## Previous test build: 2026-12-24-r4 (build 2, engine `9bd596c`)

- Engine source: `source/engine/` (commit `9bd596c7aa99acb45a2baad6a109d3beebce6d65` = r3 `fb30abe` + F10 Sol look port with
  mouse/sliders/default-marked choices/Exit tab/reset warnings + F9 painted performance card).
  Built binary: `bin/larp.exe` 16,831,488 bytes SHA-256 `6522D4AB41106181D2D203ACF6D65E82443B5C1BE90B07EA6BDD63095901E3E6`.
- Launcher source: `source/launcher/` (v3.2 unchanged: `-- -skipToIIS` intro skip + low-tier
  profile defaults). Built binary: `Play Nacho Launcher.exe` 97,280 bytes SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`.
- Release source snapshots: `nacho-lume-engine-source-9bd596c.zip` (17,561,633 bytes, SHA-256 `25C25D0D3A849CA23B2EF46BE6EF1DFD5D2E8E5EC66C64AFD0787B557545B908`),
  `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256 `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).
- Release package: `nacho-test-build-2026-12-24-r4.zip` (84,908,174 bytes, SHA-256 `5F1A7B3D02F1CA47B5A7E97202C2144A4D254482628703D9A34078DB87C26547`) + `nacho-test-build-2026-12-24-r4.sha256.txt`.

**r4 build 2 update:** F9 single-toggle path and card-clock readiness gate (free-model review fixes; engine `9bd596c`).

## Previous test build: 2026-12-22-r3 (engine `fb30abe`, launcher v3.2)

- Engine source: `source/engine/` (commit `fb30abe` = 54d687f + r3 defaults: `LARP_EXPOSURE_LOG`
  and `LARP_AMBIENT_ROOM_SKY` default off). Built binary: `bin/larp.exe` 16,718,848 bytes SHA-256
  `4143FF605D20E61F175C7F899F0962F0C5D88C45A0ED340AD912EBD28E9796AA`.
- Launcher source: `source/launcher/` (v3.2: `-- -skipToIIS` intro skip + low-tier profile defaults:
  texture detail full, draw scale 50%, traffic/crowd density 65%, lod_scale 0.25, tex_lod_scale_* 0.5).
  Built binary: `Play Nacho Launcher.exe` 97,280 bytes SHA-256 `A28D7945DC8BA26F7A976CD78F4BA1AF2DB36CBDE2B98DC6C2AF9FA6BB50E37C`.
- Release source snapshots: `nacho-lume-engine-source-fb30abe.zip` (17,534,000 bytes, SHA-256
  `4D1411DC08892CF3B0B6F4BCF1AF7DC31FBF362B2015815E2B744B35A376C01C`),
  `nacho-launcher-v3-source.zip` (85,119 bytes, SHA-256
  `BCADDDDEB91D2E47B4181D7C005795787E92B017005F616B5FCC208FA2AB0311`).

## Previous test build: 2026-12-22-r2 (engine `54d687f`)

| Part | Source in this repository | Built binary (in the r2 zip) |
| --- | --- | --- |
| Engine `bin\larp.exe` | `source/engine/` - LumeGX 1.0.8 workspace at commit `54d687f` | 16,716,800 bytes, SHA-256 `25B2D403E2CEE7AF07428A1FC9EB54847BCF3DF677CC48F7574BCA3B632E5922` |
| Launcher `Play Nacho Launcher.exe` | `source/launcher/` - Play Nacho Launcher v3 source | 96,768 bytes, SHA-256 `C2168C92426FE1EA2173DD86A8941D98A0CC57EB47531895ACF2F2141EF57176` |

`source/engine/` is the full engine workspace (`apps/`, `crates/`, `shaders/`, `locales/`,
`docs/`, `tools/`, Cargo files, `rust-toolchain.toml`); the upstream `.github/` release workflow
and issue templates are not part of this fork's source tree. `source/launcher/` is the launcher
v3 source (unchanged between the stable build and the test builds). The release source zips
(`nacho-lume-engine-source-54d687f.zip`, `nacho-launcher-v3-source.zip`) are snapshots of the
same source.

### Engine commits on top of LumeGX 1.0.8 (`d9b9e5e`)

| Commit | What it does |
| --- | --- |
| `f760c72` | F5 parallel DXC build pool + F1 AMD unasked graphics-pipeline skip and fill lane (faster warm loads, fewer first-use pipeline hitches). |
| `1954383` | Typed buffer SRV/UAV views get 4 KiB slack inside their host copies. |
| `ae7bd77` | Regression coverage for exact-fill zlib streams (no engine code change). |
| `9a411b6` | Series S implicit swap chain capped at 1920x1080; ambient fill (and its sky share) scaled by the exposure ceiling; traced screen-probe bounce light OFF by default with gain clamp (`LARP_SCREEN_PROBES_TRACE=1` re-enables). |
| `417f963` | Exposure guard pass (log real exposure E, optional rise cap) for the white-out; room-mark sky cut in the ambient fill (`LARP_AMBIENT_ROOM_SKY`, default on non-RT hosts); ambient fill log fix. |
| `54d687f` | Exposure guard follows the pixel draw of `PS_CalculateExposure` (draw, indexed draw, mesh dispatch, execute_indirect graphics/mesh-record paths); capture safety (view bounds check, candidate count, rise refuses more than one candidate or a failed layout check, read-only guard holds the copy). |

### Build

Toolchain pinned by `source/engine/rust-toolchain.toml`: rustc 1.98.1, cargo 1.98.1,
x86_64-pc-windows-msvc (Visual Studio 2022 C++ Build Tools and Windows 10/11 SDK with `dxc.exe`).

```powershell
# Engine (run in source\engine) -> target\release\larp.exe (shipped in the package as bin\larp.exe)
cargo build --release --locked

# Launcher (run in source\launcher) -> dist\Play Nacho Launcher.exe
powershell -NoProfile -ExecutionPolicy Bypass -File build.ps1
```

The engine binary is not bit-reproducible across builds; the hashes above identify the binaries
shipped in the `nacho-test-2026-12-22-r2` release zip. The release zips carry no saves:
`data\7952987A\` is created as a fresh save on first run.

## Older test builds

- `nacho-test-2026-12-22` (withdrawn, engine `417f963`): source zip attached to that release
  (`nacho-lume-engine-source-417f963.zip` = `9a411b6` + `417f963`).
- `nacho-test-2026-12-21` (engine `9a411b6`): the same engine source as the stable build, see
  [Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1) at tag `nacho-v1.0.11`; release
  source zip `nacho-lume-engine-source-9a411b6.zip`.
- `nacho-testing-20261218` (engine before `9a411b6`: LumeGX 1.0.8 `d9b9e5e` + F1/F5 `f760c72`
  + view-slack `1954383` + dstorage test `ae7bd77`): no source zip was attached to that
  release; the stable source snapshot
  [Nacho-RDNA1](https://github.com/halfbak3dnacho/Nacho-RDNA1) at tag `nacho-v1.0.11` contains
  those changes plus `9a411b6`.

## License

GPL-3.0-or-later; see [LICENSE](LICENSE), `source/engine/LICENSE` and
`source/launcher/README.md`. Upstream engine: LumeGX-RDNA1 (LumeGX 1.0.8) by gabztoo and
contributors, https://github.com/gabztoo/LumeGX-RDNA1, commit
`d9b9e5e787613f529fd77745aad0505a9972d2c5` (tag `v1.0.8`). LumeGX 1.0.8 includes SonicRaT's
replacement-shader work (PR #45 / commit `4cd580f`), which this build pulls and
modified/adapted (not an exact merge of upstream). LumeGX is a modified version of
larp-amd / larp / VIctory by Marvisak and contributors
(https://github.com/Marvisak/VIctory, GPL-3.0-or-later); the upstream `LICENSE` and `CHANGELOG.md`
are kept in `source/engine/`. No game files, game code or game assets are included; not
affiliated with Rockstar Games or Take-Two Interactive.

### Credits for the FAST_FP and shader-replacement port

- **VGLALALA/vodka-rdna v0.8.1** (GPL-3.0-or-later): replacement compute shaders
  `0908c3a85098c08c`, `6f225b641c5b0708` (with `water_transmission.hlsli`),
  `a25ed0e3d4d521ba`, `b1317a69b11072be` and `eae3498e6553afa8`, and the `fast_fp`
  optimizer pass adapted as `FAST_FP` (`LARP_SHADER_OPT` bit 512, default-on 40-hash
  `LARP_FAST_FP_HASHES` list). Pulled from the Nacho Cheese high-tier tree, where they were
  adapted to this layer's replacement ABI (`promoted_abi.hlsli`, `t252`/`t253`,
  `ResourceDescriptorHeap`); modified/adapted, not an exact merge of upstream.
- **Tequila v0.6.0** (recompdev/tequila, GPL-3.0-or-later; adapted from VODKA v0.8.1):
  replacement compute shaders `2dc364df5d3278b8`, `940c2635dc1312f4`, `34fb51b8a0312e82`,
  `fd46520032208bed`, `f0c91b4d2578f5bf` and `8cb27ccf2d50c606`, converted to this layer's
  replacement ABI via `promoted_abi.hlsli`. Pulled from the Nacho Cheese high-tier tree;
  adapted, not an exact merge.
- **VGLALALA/vodka-rdna v1.5.0-pre.4** (GPL-3.0-or-later): improved RDNA-oriented replacement
  HLSLs `2dc364df5d3278b8`, `34fb51b8a0312e82`, `940c2635dc1312f4`, `f0c91b4d2578f5bf`
  (compute) and `456f02b52910aabc` (pixel), on the four Tequila computes above; plus hair
  strand visibility-buffer pixel `2d0cace65bc05bb2` (`shaders/replace/`, code unmodified,
  credit header added by Nacho Cheese). Pulled through the high-tier tree; the four computes
  are adapted combinations, not exact merges of upstream.
- **larp-more-better v0.8.1** (GPL-3.0-or-later; `emit/f16native.rs`): bit-exact short
  f32->f16 narrowing (`f16_short` in `crates/larp-shader/src/emit/lower.rs`).
