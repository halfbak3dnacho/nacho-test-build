//! The title's auto exposure on a host without ray tracing: how far it may
//! open.
//!
//! `PS_CalculateExposure` works the frame's exposure out from the scene's
//! measured luminance (two curves of it, blended), clamps it between two
//! bounds (log2, `LIMITS` of its constants: the two first floats), adapts
//! from the frame before and writes it (2^E, E, the target, ...) for the
//! passes after it. On a host without ray queries the light the title's
//! global illumination would bounce into a room is missing, the room
//! measures darker than on the console, and the exposure opens further: a
//! room in daylight blew out white (play43-play45, RX 5700 XT), and two EV
//! less (F10, Exposure -2) put it right, while the street outside, which
//! the sun lights itself, needed nothing.
//!
//! So at each bind of that program the upper bound in its constants, in title
//! memory, can be lowered (`LARP_EXPOSURE_DROP`, EV; the block lies in the fed
//! heap, so the written float is sent up again, `crate::heapfeed::layer_wrote`):
//! the title's own shader
//! then clamps to it, and what it derives from the exposure (the tone curve
//! it blends by it, the adaptation from the frame before) follows. A scene
//! whose exposure stays under the lowered bound (daylight outside) is not
//! touched. `LARP_EXPOSURE_SWEEP=1` steps the drop through [`SWEEP`] every
//! few seconds, shown in the window's title, for finding one by eye; the
//! title's bounds are said every few seconds while either is set.
//!
//! The bound is not one number: 3 EV in the rooms and street of play64, 6 EV
//! in the user's house (1.0.3), where a view with no light in it opened the
//! exposure all the way over the haze alone and the picture went blue. So on
//! a host without ray queries the upper bound is also held to a ceiling
//! (`LARP_EXPOSURE_CEILING`, EV; [`DEFAULT_CEILING`]; `off`: none), whatever
//! the title's own is.
//!
//! The rise of the exposure's value E can also be held on such a host: behind
//! the title's program, a one-thread pass of ours ([`crate::ambient`]
//! `exposure_guard`) reads the state buffer the program just wrote (word 0:
//! 2^E, word 1: E), checks that the two agree, and, with
//! `LARP_EXPOSURE_RISE` set (EV per frame; `0.02` is the tried value; unset
//! or `off`: none, the default), caps the rise of E from the frame before at
//! that much, never under the lower bound and never raising E; falls are left
//! alone. The title's white flashes came with its exposure pumping open in
//! rooms it measured dark (every bounce missing): the cap slows how fast the
//! dark measure can open it. The pass also copies its state out once a frame
//! so the log says the exposure's own values (`LARP_EXPOSURE_LOG`: 1; `0`:
//! off; unset, on a host without ray queries).

use std::sync::Mutex;
use std::sync::OnceLock;
use std::sync::atomic::{AtomicBool, AtomicU32, AtomicU64, Ordering};

use windows::Win32::Graphics::Dxgi::Common::DXGI_FORMAT;

/// `PS_CalculateExposure_396dfccc`.
pub(crate) const CALCULATE: &str = "00fae01469d3945d";

/// The entry of its view table that holds its constants (the program reads
/// the constants view's slot at byte 160 of the table's list).
pub(crate) const ENTRY: u64 = 5;

/// Byte offsets in the constants: the exposure's two bounds (log2) and
/// two more floats; the two curves' factors; their blend.
const LIMITS: u64 = 1056;
const CURVES: u64 = 864;
const BLEND: u64 = 896;
/// The fewest bytes a constants view of the program holds.
const LEAST: u32 = 1072;

/// The ceiling of the upper bound on a host without ray queries, in EV.
const DEFAULT_CEILING: f32 = 3.0;

/// The daylight preset couples the exposure cap and the fill. Keep manual
/// exposure and ambient settings, including sweeps, independent of it.
pub(crate) fn daylight() -> bool {
    static ON: OnceLock<bool> = OnceLock::new();
    *ON.get_or_init(|| {
        std::env::var("LARP_AMBIENT_DAYLIGHT").is_ok_and(|v| v.trim() == "1")
            && !larp_shader::emit::host_ray_queries()
            && !said()
            && std::env::var_os("LARP_EXPOSURE_CEILING").is_none()
            && crate::ambient::uses_default_fill()
    })
}

/// Two coefficients of the adaptation curve in the block logged as `fixed`.
const ADAPTATION: u64 = 1012;
pub(crate) const DAYLIGHT_CAP: f32 = -8.0;

/// A heuristic for the daylight profile measured in the starting house.
/// Its upper bound was 3.0 to 3.36, but the upper bound alone also occurs
/// outdoors. Fade out as the exposure curve or either bound changes.
fn daylight_cap(lower: f32, title: f32, curve: [f32; 2]) -> Option<f32> {
    if ![lower, title, curve[0], curve[1]].iter().all(|v| v.is_finite()) {
        return None;
    }
    let distance = ((title - 3.0).abs() / 0.4)
        .max((lower + 12.9).abs() / 0.2)
        .max((curve[0] - 8.0).abs() / 0.35)
        .max((curve[1] + 4.0).abs() / 0.35);
    if distance >= 3.0 {
        return None;
    }
    let t = ((distance - 1.0) * 0.5).max(0.0);
    let fade = t * t * (3.0 - 2.0 * t);
    Some(DAYLIGHT_CAP + (DEFAULT_CEILING - DAYLIGHT_CAP) * fade)
}

/// The ceiling the upper bound is held to (`LARP_EXPOSURE_CEILING`: EV, or
/// `off`; unset, [`DEFAULT_CEILING`] on a host without ray queries).
fn ceiling() -> Option<f32> {
    static CEILING: OnceLock<Option<f32>> = OnceLock::new();
    *CEILING.get_or_init(|| match std::env::var("LARP_EXPOSURE_CEILING") {
        Ok(v) if v.trim().eq_ignore_ascii_case("off") => None,
        Ok(v) => v.trim().parse::<f32>().ok().filter(|c| c.is_finite()),
        Err(_) => (!larp_shader::emit::host_ray_queries()).then_some(DEFAULT_CEILING),
    })
}

/// The drops a sweep steps through, in EV.
const SWEEP: [f32; 6] = [0.0, 1.0, 2.0, 3.0, 4.0, 5.0];
const SWEEP_SECONDS: u64 = 4;
/// How often the bounds are said.
const SAY_SECONDS: u64 = 5;

fn sweeping() -> bool {
    static ON: OnceLock<bool> = OnceLock::new();
    *ON.get_or_init(|| std::env::var("LARP_EXPOSURE_SWEEP").is_ok_and(|v| v.trim() == "1"))
}

/// The drop asked for (`LARP_EXPOSURE_DROP`, EV; 0 unless set).
fn asked() -> f32 {
    static ASKED: OnceLock<f32> = OnceLock::new();
    *ASKED.get_or_init(|| {
        std::env::var("LARP_EXPOSURE_DROP")
            .ok()
            .and_then(|v| v.trim().parse::<f32>().ok())
            .filter(|d| d.is_finite() && *d >= 0.0)
            .unwrap_or(0.0)
    })
}

/// The upper bound of the exposure (log2) the title's program last ran with,
/// as bits: the title's, or the lowered one written in its place. 3.0 until
/// one is read (the bound of play64's rooms and street).
static UPPER: std::sync::atomic::AtomicU32 = std::sync::atomic::AtomicU32::new(0x4040_0000);

/// The most the title's exposure opens now (log2), for the ambient fill's
/// floor (`crate::ambient`).
pub(crate) fn upper() -> f32 {
    f32::from_bits(UPPER.load(std::sync::atomic::Ordering::Relaxed))
}

/// The lower bound of the exposure (log2) the title's program last ran with,
/// as bits. -12.9 until one is read (the title's bound in play64).
static LOWER: std::sync::atomic::AtomicU32 = std::sync::atomic::AtomicU32::new(0xC14E_6666);

/// The least the title's exposure closes now (log2), the floor of the rise cap.
pub(crate) fn lower() -> f32 {
    f32::from_bits(LOWER.load(std::sync::atomic::Ordering::Relaxed))
}

/// The upper bound the title itself wrote (log2), as bits, before the
/// ceiling or the drop: the guard pass's log says whether E passed it.
static TITLE: std::sync::atomic::AtomicU32 = std::sync::atomic::AtomicU32::new(0x4040_0000);

fn title_upper() -> f32 {
    f32::from_bits(TITLE.load(std::sync::atomic::Ordering::Relaxed))
}

/// How much E may rise in a frame (`LARP_EXPOSURE_RISE`, EV; `0.02` is the
/// tried value; unset or `off`: none). Off by default for the first test
/// build: the guard only reads and logs until the tester's log shows the
/// state buffer is captured and its layout (2^E, E) checks out on the RX 5600
/// XT, since the holding path writes the title's buffer and has not run on a
/// card yet. `LARP_EXPOSURE_RISE=0.02` turns the cap on for the second step.
fn rise() -> Option<f32> {
    static RISE: OnceLock<Option<f32>> = OnceLock::new();
    *RISE.get_or_init(|| match std::env::var("LARP_EXPOSURE_RISE") {
        Ok(v) if v.trim().eq_ignore_ascii_case("off") => None,
        Ok(v) => v.trim().parse::<f32>().ok().filter(|r| r.is_finite() && *r > 0.0),
        Err(_) => None,
    })
}

/// Whether the exposure's values are logged (`LARP_EXPOSURE_LOG`: `1`/`on`
/// on; `0`/`off` off; unset, off). Diagnostics are opt-in: the guard pass only
/// runs when this or `LARP_EXPOSURE_RISE` is set, so a plain play launch does
/// no per-frame guard work and writes no exposure lines.
fn logging() -> bool {
    static LOG: OnceLock<bool> = OnceLock::new();
    *LOG.get_or_init(|| match std::env::var("LARP_EXPOSURE_LOG") {
        Ok(v)
            if v.trim() == "0"
                || v.trim().eq_ignore_ascii_case("off")
                || v.trim().eq_ignore_ascii_case("false") =>
        {
            false
        }
        Ok(v)
            if v.trim() == "1"
                || v.trim().eq_ignore_ascii_case("on")
                || v.trim().eq_ignore_ascii_case("true") =>
        {
            true
        }
        _ => false,
    })
}

/// Whether the exposure's guard pass runs at all: the log, the rise cap, or both.
pub(crate) fn watching() -> bool {
    rise().is_some() || logging()
}

/// The exposure after the rise cap: `e` itself unless the rise is on, a
/// previous value `prev` is known and `e` rose past it; never under `lower`
/// nor over `e`. The shader of the guard pass (`crate::ambient`
/// `EXPOSURE_HOLD`) works the same.
#[cfg(test)]
fn held(prev: Option<f32>, e: f32, rise: f32, lower: f32) -> f32 {
    if rise <= 0.0 || !e.is_finite() {
        return e;
    }
    match prev.filter(|p| p.is_finite() && p.abs() <= 64.0) {
        Some(p) => e.min(p + rise).max(lower).min(e),
        None => e,
    }
}

/// Whether the bounds are lowered or said at all.
fn on() -> bool {
    said() || ceiling().is_some()
}

/// Whether the bounds are said every few seconds: while a drop is tried.
fn said() -> bool {
    sweeping() || asked() > 0.0
}

/// The drop now: the sweep's step, or the one asked for.
fn drop_now() -> f32 {
    if sweeping() {
        static START: OnceLock<std::time::Instant> = OnceLock::new();
        let step = START.get_or_init(std::time::Instant::now).elapsed().as_secs() / SWEEP_SECONDS;
        return SWEEP[(step as usize) % SWEEP.len()];
    }
    asked()
}

/// For the window's title: the drop while sweeping.
pub(crate) fn title() -> String {
    if sweeping() { format!(" | exposição -{}", drop_now()) } else { String::new() }
}

/// Per constants' address: the upper bound the title wrote there and the
/// one written in its place (bits), so that a block the title does not
/// write anew every frame is not lowered again from the lowered bound.
#[derive(Default)]
struct Kept {
    bounds: std::collections::HashMap<u64, (u32, u32)>,
    said: Option<std::time::Instant>,
}

static KEPT: Mutex<Option<Kept>> = Mutex::new(None);

/// What [`bound`] works out of the two bounds it reads.
#[derive(Debug, PartialEq)]
struct Lowered {
    /// Which of the two is the upper one, the lower one, the upper one now.
    upper: usize,
    lower: f32,
    now: f32,
    /// The upper bound the title wrote, and the one to write in its place.
    title: f32,
    want: f32,
}

/// The bounds `limits` as read, `kept` what was kept for their block (the
/// title's upper bound and the one written in its place, as bits), `drop`
/// the drop now, `ceiling` the ceiling if any: the upper bound the title
/// wrote (the kept one where the block still holds the one written), lowered
/// by `drop` and to `ceiling`, but not under the lower bound. The program
/// clamps between the two in either order.
fn lowered(limits: [f32; 2], kept: Option<(u32, u32)>, drop: f32, ceiling: Option<f32>) -> Lowered {
    let upper = usize::from(limits[1] >= limits[0]);
    let lower = limits[1 - upper];
    let now = limits[upper];
    let title = match kept {
        Some((title, ours)) if now.to_bits() == ours => f32::from_bits(title),
        _ => now,
    };
    Lowered { upper, lower, now, title, want: (title - drop).min(ceiling.unwrap_or(f32::INFINITY)).max(lower) }
}

/// A bind of [`CALCULATE`] whose constants view (its table's [`ENTRY`]) is
/// `size` bytes at title address `address`: the upper bound of the
/// exposure there lowered by the drop now, or given back to the title's.
pub(crate) fn bound(address: u64, size: u32) {
    if size < LEAST || address == 0 {
        return;
    }
    let at = (address + LIMITS) as *mut f32;
    // SAFETY: title memory of a constants view of at least `LEAST` bytes,
    // the block the title wrote for this draw (the layer reads constants
    // from title memory the same way).
    let limits = unsafe { [at.read_unaligned(), at.add(1).read_unaligned()] };
    if !limits.iter().all(|l| l.is_finite()) {
        return;
    }
    if !on() {
        // Only what looks like the exposure's bounds (the title's are -12.9 and 3.0): the
        // program's other tables may hold a constants view at the same entry.
        let (low, high) = (limits[0].min(limits[1]), limits[0].max(limits[1]));
        if (-20.0..=0.0).contains(&low) && (0.0..=6.0).contains(&high) {
            UPPER.store(high.to_bits(), std::sync::atomic::Ordering::Relaxed);
            LOWER.store(low.to_bits(), std::sync::atomic::Ordering::Relaxed);
            TITLE.store(high.to_bits(), std::sync::atomic::Ordering::Relaxed);
        }
        return;
    }
    let mut kept = KEPT.lock().unwrap_or_else(|e| e.into_inner());
    let kept = kept.get_or_insert_with(Kept::default);
    let Lowered { upper, lower, now, title, mut want } = lowered(limits, kept.bounds.get(&address).copied(), drop_now(), ceiling());
    TITLE.store(title.to_bits(), std::sync::atomic::Ordering::Relaxed);
    if daylight() {
        // SAFETY: the two floats are within the same LEAST-byte view as LIMITS.
        let curve = unsafe { ((address + ADAPTATION) as *const [f32; 2]).read_unaligned() };
        if let Some(cap) = daylight_cap(lower, title, curve) {
            want = want.min(cap).max(lower);
            static FIRST: std::sync::Once = std::sync::Once::new();
            FIRST.call_once(|| {
                tracing::info!(title, written = want, ?curve, "exposure: daylight fill profile active (LARP_AMBIENT_DAYLIGHT)");
            });
        }
    }
    static HELD: std::sync::atomic::AtomicBool = std::sync::atomic::AtomicBool::new(false);
    if want < title && !said() && !HELD.swap(true, std::sync::atomic::Ordering::Relaxed) {
        tracing::info!(
            title,
            written = want,
            "exposure: the upper bound of the title's exposure (log2) is held to a ceiling from here on (LARP_EXPOSURE_CEILING)"
        );
    }
    UPPER.store(want.to_bits(), std::sync::atomic::Ordering::Relaxed);
    LOWER.store(lower.to_bits(), std::sync::atomic::Ordering::Relaxed);
    if want.to_bits() != now.to_bits() {
        // SAFETY: as above; one float of the same block.
        unsafe { at.add(upper).write_unaligned(want) };
        // The block lies in the fed heap, whose card copy took the title's
        // bytes when it announced them: the written float goes up again ahead
        // of the next submission (play47 wrote title memory alone, and the
        // card read the title's bound).
        crate::heapfeed::layer_wrote((address + LIMITS) as usize + upper * 4, 4);
    }
    if kept.bounds.len() > 64 {
        kept.bounds.clear();
    }
    kept.bounds.insert(address, (title.to_bits(), want.to_bits()));
    if said() && kept.said.is_none_or(|t| t.elapsed().as_secs() >= SAY_SECONDS) {
        kept.said = Some(std::time::Instant::now());
        let read = |offset: u64, n: usize| -> Vec<f32> {
            // SAFETY: as above, within the block's `LEAST` bytes.
            (0..n).map(|i| unsafe { ((address + offset) as *const f32).add(i).read_unaligned() }).collect()
        };
        tracing::info!(
            lower,
            upper = title,
            written = want,
            drop = drop_now(),
            more = ?read(LIMITS + 8, 2),
            curves = ?read(CURVES, 8),
            blend = read(BLEND, 1)[0],
            fixed = ?read(1008, 8),
            manual = read(1040, 1)[0],
            fed = crate::heapfeed::holds(address, u64::from(size)),
            "exposure: the title's bounds of its exposure (log2) and the upper one written (LARP_EXPOSURE_DROP, \
             LARP_EXPOSURE_SWEEP)"
        );
    }
}

/// The guard pass's read-back ring: a slot a frame.
pub(crate) const RING: usize = 4;

/// The magic word the guard pass's state starts with (`EXPH` in memory).
const SAMPLE_MAGIC: u32 = 0x4850_5845;
/// The state's dwords: magic, previous E, status, E, 2^E, E after, flags,
/// frame, upper written, title's upper, lower.
pub(crate) const SAMPLE_WORDS: usize = 16;
/// The bytes of the guard pass's state, and of one read-back slot.
pub(crate) const SAMPLE_BYTES: u32 = (SAMPLE_WORDS * 4) as u32;

/// The state the guard pass copies out, per ring slot (`SAMPLE_WORDS` each),
/// filled by the read-back copies once the lists that wrote them have run
/// (`HostList::defer_read_back`: mapped and copied when the submission has
/// finished). This thread reads the words as atomics: a copy into a slot
/// being read can tear a sample, so a sample is only used when its magic
/// holds, and only frames newer than the last logged one are taken; a torn
/// E / 2^E pair is dropped by the CPU's own layout check.
static SAMPLES: OnceLock<Box<[AtomicU32; RING * SAMPLE_WORDS]>> = OnceLock::new();

fn samples() -> &'static [AtomicU32; RING * SAMPLE_WORDS] {
    SAMPLES.get_or_init(|| Box::new(std::array::from_fn(|_| AtomicU32::new(0))))
}

/// Where the list's read-back copy of the guard pass's state lands (ring
/// `slot`): the bytes the host copies once the submission has run.
pub(crate) fn sample_slot_ptr(slot: usize) -> *mut u8 {
    samples().as_ptr().wrapping_add((slot % RING) * SAMPLE_WORDS) as *mut u8
}

/// A small unordered buffer view bound during [`CALCULATE`]: the exposure's
/// state buffer candidate, with the copy it lives in and the title address
/// and bytes of the view.
#[derive(Clone)]
struct Captured {
    shadow: std::sync::Arc<crate::shadow::Shadow>,
    address: u64,
    len: u64,
    format: DXGI_FORMAT,
}

static CAPTURED: Mutex<Vec<Captured>> = Mutex::new(Vec::new());
/// Whether the captured view of the current [`CALCULATE`] bind was already
/// taken by a guard pass (a second draw under one bind): set by
/// [`dispatched`], cleared at each bind.
static CONSUMED: AtomicBool = AtomicBool::new(false);
/// The most candidates kept of one bind.
const CAPTURED_MOST: usize = 4;
/// Bytes: the exposure's state buffer is a handful of dwords.
const STATE_BYTES_MOST: u64 = 256;

/// A bind of program `hash` starts (`crate::ambient::binding`): a bind of
/// [`CALCULATE`] drops what the last one captured (a bind with no small
/// unordered buffer leaves none for the dispatch that follows).
pub(crate) fn binding(hash: &str) {
    if hash == CALCULATE {
        CAPTURED.lock().unwrap_or_else(|e| e.into_inner()).clear();
        CONSUMED.store(false, Ordering::Relaxed);
    }
}

/// A buffer view bound as unordered access (`crate::draw` `readable`): kept
/// when the stage being bound is [`CALCULATE`] and the view is small (the
/// ones said once in the log, to confirm the capture).
pub(crate) fn seen_buffer(shadow: &std::sync::Arc<crate::shadow::Shadow>, address: u64, len: u64, format: DXGI_FORMAT) {
    if !watching() || !(8..=STATE_BYTES_MOST).contains(&len) || !len.is_multiple_of(4) {
        return;
    }
    let mut captured = CAPTURED.lock().unwrap_or_else(|e| e.into_inner());
    if captured.len() >= CAPTURED_MOST
        || captured.iter().any(|c| c.address == address && std::sync::Arc::ptr_eq(&c.shadow, shadow))
    {
        return;
    }
    static SAID: AtomicU64 = AtomicU64::new(0);
    if SAID.fetch_add(1, Ordering::Relaxed) < 8 {
        tracing::info!(
            address = format!("{address:#x}"),
            bytes = len,
            format = format.0,
            owned = shadow.owned(),
            stays = shadow.writes_stay(),
            held = shadow.only_held(),
            "exposure: a small buffer view PS_CalculateExposure writes"
        );
    }
    captured.push(Captured { shadow: shadow.clone(), address, len, format });
}

/// Per target (copy, address, bytes): the last buffer the guard pass ran on,
/// so a new one starts its rise cap from the exposure it holds. A weak handle:
/// a freed copy's address can be taken again by another.
type Target = (std::sync::Weak<crate::shadow::Shadow>, u64, u64);

static LAST_TARGET: Mutex<Option<Target>> = Mutex::new(None);

/// Whether a sample the log read failed its `(2^E, E)` layout check: once
/// set, `LARP_EXPOSURE_RISE` never writes a captured buffer this run (a
/// wrong candidate must not be written: Step 2 is refused after a failed
/// check).
static LAYOUT_BAD: AtomicBool = AtomicBool::new(false);

/// The last sample logged: its frame (0: none yet).
static LAST_LOGGED: AtomicU32 = AtomicU32::new(0);

/// What the log has seen since its last line: samples, samples whose E the
/// cap held down, samples whose E was past the upper bound written (and the
/// title's own), the most and least E, the last status, and the last line's
/// time and frame (for the frame rate).
struct Seen {
    frames: u64,
    clamped: u64,
    over: u64,
    most: f32,
    least: f32,
    status: u32,
    said: Option<std::time::Instant>,
    said_frame: u32,
}

static SEEN: Mutex<Option<Seen>> = Mutex::new(None);

/// A dispatch of [`CALCULATE`] was recorded into `list`
/// (`crate::ambient::dispatched`): logs the last state copied out, and behind
/// the title's dispatch records the guard pass on the state buffer the bind
/// captured (one guard a bind: the capture is taken by this dispatch, so a
/// second dispatch after one bind does not run the guard again or count as
/// another frame of the cap).
pub(crate) fn dispatched(list: &crate::host::HostList, state: &mut crate::draw::State) {
    log_samples();
    if !watching() {
        return;
    }
    let (taken, candidates) = {
        let mut captured = CAPTURED.lock().unwrap_or_else(|e| e.into_inner());
        let n = captured.len();
        if n == 0 {
            (None, 0)
        } else {
            CONSUMED.store(true, Ordering::Relaxed);
            (Some(captured.remove(0)), n)
        }
    };
    let Some(c) = taken else {
        if CONSUMED.load(Ordering::Relaxed) {
            // A later draw of the program under the same bind: the one guard
            // a bind already ran behind the first.
            static SAID: AtomicBool = AtomicBool::new(false);
            if !SAID.swap(true, Ordering::Relaxed) {
                tracing::warn!(
                    "exposure: another draw of PS_CalculateExposure under the same bind: the guard pass \
                     already followed the first draw (one guard a bind)"
                );
            }
        } else {
            static SAID: AtomicBool = AtomicBool::new(false);
            if !SAID.swap(true, Ordering::Relaxed) {
                tracing::warn!(
                    "exposure: PS_CalculateExposure ran and no small unordered buffer view was bound: \
                     its exposure is not logged or held"
                );
            }
        }
        return;
    };
    let reset = {
        let mut last = LAST_TARGET.lock().unwrap_or_else(|e| e.into_inner());
        let same = last.as_ref().is_some_and(|(w, a, l)| {
            *a == c.address && *l == c.len && w.upgrade().is_some_and(|s| std::sync::Arc::ptr_eq(&s, &c.shadow))
        });
        if !same {
            *last = Some((std::sync::Arc::downgrade(&c.shadow), c.address, c.len));
        }
        !same
    };
    if reset {
        // A new state buffer starts clean: an old target's failed layout check
        // does not hold its rise back.
        LAYOUT_BAD.store(false, Ordering::Relaxed);
        tracing::info!(
            address = format!("{:#x}", c.address),
            bytes = c.len,
            format = c.format.0,
            candidates,
            rise = rise().unwrap_or(0.0),
            lower = lower(),
            upper = upper(),
            title_upper = title_upper(),
            "exposure: the guard pass follows PS_CalculateExposure's state buffer \
             (rise cap LARP_EXPOSURE_RISE, log LARP_EXPOSURE_LOG)"
        );
    }
    let ring = NEXT_SLOT.fetch_add(1, Ordering::Relaxed) as usize % RING;
    let frame = crate::frame::current() as u32;
    let mut hold = rise().unwrap_or(0.0);
    if hold > 0.0 && (candidates > 1 || LAYOUT_BAD.load(Ordering::Relaxed)) {
        static SAID: AtomicBool = AtomicBool::new(false);
        if !SAID.swap(true, Ordering::Relaxed) {
            tracing::warn!(
                candidates,
                rise = hold,
                layout_failed = LAYOUT_BAD.load(Ordering::Relaxed),
                "exposure: the rise cap does not write: more than one small unordered buffer view was bound to \
                 PS_CalculateExposure, or an earlier state buffer failed the (2^E, E) layout check"
            );
        }
        hold = 0.0;
    }
    crate::ambient::exposure_guard(
        list,
        state,
        &c.shadow,
        c.address,
        c.len,
        hold,
        lower(),
        upper(),
        title_upper(),
        reset,
        frame,
        ring,
    );
}

/// The ring slot the next guard pass copies its state into.
static NEXT_SLOT: AtomicU64 = AtomicU64::new(0);

/// Logs the newest state the guard pass copied out, at most a line every
/// five seconds (the first sample and a change of status at once).
fn log_samples() {
    if !logging() {
        return;
    }
    let all = samples();
    let last = LAST_LOGGED.load(Ordering::Relaxed);
    let mut best: Option<(u32, usize)> = None;
    for slot in 0..RING {
        let w = &all[slot * SAMPLE_WORDS..slot * SAMPLE_WORDS + SAMPLE_WORDS];
        if w[0].load(Ordering::Relaxed) != SAMPLE_MAGIC {
            continue;
        }
        let frame = w[7].load(Ordering::Relaxed);
        if frame == 0 || frame.wrapping_sub(last) >= 0x8000_0000 {
            continue;
        }
        if best.is_none_or(|(f, _)| frame.wrapping_sub(f) < 0x8000_0000) {
            best = Some((frame, slot));
        }
    }
    let Some((frame, slot)) = best else { return };
    LAST_LOGGED.store(frame, Ordering::Relaxed);
    let w = &all[slot * SAMPLE_WORDS..slot * SAMPLE_WORDS + SAMPLE_WORDS];
    let status = w[2].load(Ordering::Relaxed);
    if status != 0 && !LAYOUT_BAD.swap(true, Ordering::Relaxed) {
        tracing::warn!(
            status,
            frame,
            "exposure: a state buffer failed the (2^E, E) layout check; the rise cap will not write \
             until a valid sample or a new target"
        );
    }
    let e = f32::from_bits(w[3].load(Ordering::Relaxed));
    let two = f32::from_bits(w[4].load(Ordering::Relaxed));
    let after = f32::from_bits(w[5].load(Ordering::Relaxed));
    let flags = w[6].load(Ordering::Relaxed);
    let up = f32::from_bits(w[8].load(Ordering::Relaxed));
    let title = f32::from_bits(w[9].load(Ordering::Relaxed));
    let low = f32::from_bits(w[10].load(Ordering::Relaxed));
    let clamped = flags & 1 != 0;
    let reset = flags & 2 != 0;
    let over = flags & 4 != 0;
    if status == 0
        && !(e.is_finite()
            && two.is_finite()
            && after.is_finite()
            && (two - e.exp2()).abs() <= 1e-3 * two.abs().max(1.0))
    {
        // A sample torn by a copy into the slot while it was read: dropped.
        return;
    }
    if status == 0 {
        // A consistent (2^E, E) sample: the state buffer is the exposure's.
        LAYOUT_BAD.store(false, Ordering::Relaxed);
    }
    let rise = rise().unwrap_or(0.0);
    let mut seen = SEEN.lock().unwrap_or_else(|e| e.into_inner());
    let st = seen.get_or_insert_with(|| Seen {
        frames: 0,
        clamped: 0,
        over: 0,
        most: f32::NEG_INFINITY,
        least: f32::INFINITY,
        status,
        said: None,
        said_frame: frame,
    });
    st.frames += 1;
    st.clamped += u64::from(clamped);
    st.over += u64::from(over);
    if e.is_finite() {
        st.most = st.most.max(e);
        st.least = st.least.min(e);
    }
    let status_changed = st.status != status;
    st.status = status;
    let now = std::time::Instant::now();
    let due = st.said.is_none_or(|t| now.duration_since(t).as_secs() >= 5);
    if !(st.frames == 1 || status_changed || due) {
        return;
    }
    let fps = st.said.and_then(|t| {
        let dt = now.duration_since(t).as_secs_f32();
        (dt >= 0.2).then(|| frame.wrapping_sub(st.said_frame) as f32 / dt)
    });
    st.said = Some(now);
    st.said_frame = frame;
    let (frames, clamped_frames, over_frames, most, least) = (st.frames, st.clamped, st.over, st.most, st.least);
    drop(seen);
    if status != 0 {
        tracing::warn!(
            status,
            e,
            two,
            frame,
            "exposure: the state buffer read does not look like (2^E, E): not held (layout check failed)"
        );
    } else {
        let fps = fps.unwrap_or(0.0);
        tracing::info!(
            e,
            two,
            e_after = after,
            held = clamped,
            reset,
            over_upper = over,
            lower = low,
            upper = up,
            title_upper = title,
            rise,
            fps,
            ev_per_s = rise * fps,
            frames,
            held_frames = clamped_frames,
            over_frames,
            e_most = most,
            e_least = least,
            frame,
            "exposure: PS_CalculateExposure's exposure E and 2^E (state buffer words 1 and 0), \
             with the rise held (LARP_EXPOSURE_RISE, LARP_EXPOSURE_CEILING)"
        );
    }
}

#[cfg(test)]
mod tests {
    use super::{Lowered, lowered};

    #[test]
    fn daylight_matches_the_room_and_fades_back_to_the_normal_cap() {
        use super::{DAYLIGHT_CAP, daylight_cap};
        let curve = [7.9596, -4.0712];
        assert_eq!(daylight_cap(-12.9, 3.0536, curve), Some(DAYLIGHT_CAP));
        assert_eq!(daylight_cap(-12.9, 3.3556, [7.86, -4.166]), Some(DAYLIGHT_CAP));
        assert_eq!(daylight_cap(-12.9, 5.981, [7.15, -5.05]), None);
        assert_eq!(daylight_cap(-12.9, 3.791, [12.57, -6.16]), None);
        assert_eq!(daylight_cap(-12.9, 3.0, [f32::NAN, -4.0]), None);
        assert_eq!(daylight_cap(-2.0, 3.0, curve), None);
        assert_eq!(daylight_cap(-12.9, 0.0, curve), None);
        let mut last = DAYLIGHT_CAP;
        // Smoothstep has peak slope 1.5 over the 0.8-wide transition.
        let max_step = (3.0 - DAYLIGHT_CAP) * 1.5 * 0.01 / 0.8;
        for i in 0..=150 {
            let cap = daylight_cap(-12.9, 3.0 + i as f32 * 0.01, curve).unwrap_or(3.0);
            assert!(cap >= last && cap - last <= max_step + 1e-5);
            last = cap;
        }
        assert_eq!(last, 3.0);
    }

    #[test]
    fn the_rise_cap_holds_rises_and_leaves_falls_and_bounds_alone() {
        use super::held;
        // A rise past prev + rise is held to it; a smaller rise and any fall pass.
        assert_eq!(held(Some(1.0), 1.5, 0.02, -12.9), 1.02);
        assert_eq!(held(Some(1.0), 1.01, 0.02, -12.9), 1.01);
        assert_eq!(held(Some(1.0), 0.2, 0.02, -12.9), 0.2);
        // No previous value (first frame, or a new buffer): left as the title has it.
        assert_eq!(held(None, 2.0, 0.02, -12.9), 2.0);
        // Never under the lower bound; never over E.
        assert_eq!(held(Some(-12.95), -12.9, 0.02, -12.9), -12.9);
        assert_eq!(held(Some(-13.0), -12.5, 0.02, -12.9), -12.9);
        assert_eq!(held(Some(3.0), 5.0, 0.02, -12.9), 3.02);
        // Off, or a value that is not a number: nothing changed.
        assert_eq!(held(Some(1.0), 5.0, 0.0, -12.9), 5.0);
        assert!(held(Some(1.0), f32::NAN, 0.02, -12.9).is_nan());
        assert_eq!(held(Some(f32::NAN), 2.0, 0.02, -12.9), 2.0);
    }

    #[test]
    fn the_upper_bound_is_lowered_once_and_given_back() {
        // The title's bounds, in either order: the upper one lowered by the drop.
        assert_eq!(lowered([-4.0, 10.0], None, 2.0, None), Lowered { upper: 1, lower: -4.0, now: 10.0, title: 10.0, want: 8.0 });
        assert_eq!(lowered([10.0, -4.0], None, 2.0, None).upper, 0);
        // Read again as written: lowered from the title's, not again.
        let kept = Some((10.0f32.to_bits(), 8.0f32.to_bits()));
        assert_eq!(lowered([-4.0, 8.0], kept, 2.0, None).want, 8.0);
        assert_eq!(lowered([-4.0, 8.0], kept, 3.0, None).want, 7.0);
        // No drop: the title's own given back.
        assert_eq!(lowered([-4.0, 8.0], kept, 0.0, None).want, 10.0);
        // A bound the title wrote anew is its own.
        assert_eq!(lowered([-4.0, 12.0], kept, 2.0, None).want, 10.0);
        // A ceiling holds the title's bound down, a bound under it is left, and a drop still counts.
        assert_eq!(lowered([-12.9, 6.0], None, 0.0, Some(3.0)).want, 3.0);
        assert_eq!(lowered([-12.9, 2.0], None, 0.0, Some(3.0)).want, 2.0);
        assert_eq!(lowered([-12.9, 6.0], None, 4.0, Some(3.0)).want, 2.0);
        assert_eq!(lowered([-12.9, 3.0], Some((6.0f32.to_bits(), 3.0f32.to_bits())), 0.0, Some(3.0)).title, 6.0);
        // Never under the lower bound.
        assert_eq!(lowered([5.0, 6.0], None, 3.0, None).want, 5.0);
    }
}
