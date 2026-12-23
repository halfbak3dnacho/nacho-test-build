// Play Nacho Launcher - custom Nacho launcher, launcher v3 (Style B: Nacho Medianoche).
//
// This is our own C# WinForms launcher for the RDNA 1 (RX 5000 series) low-tier package.
// It keeps the same engine launch contract as the original Play Nacho launcher:
//   - same required-file checks, first-run launcher.ini defaults and updates
//   - same controls.ini classic-keyboard cleanup, data/cache/logs folders, optional
//     title-id settings.ini and desktop shortcut
//   - same LARP_* environment, user.env override handling, forced frame generation off
//   - same bin\larp.exe command line, console series-s and stream budget 2500,
//     plus `-- -skipToIIS` for the title's intro-video skip (v3.1)
//
// Branding-only additions (no engine, shader, gameplay or profile changes):
//   - custom drawn dark UI with Nacho chip mark, wordmark and theme tokens
//   - Saves / Logs / Backup / Theme / Options / About actions; GPU row auto-detects the adapter
//   - Options overlay cycles frame rate (via user.env), stream budget (launcher.ini) and
//     controls/prompts (via user.env); frame generation stays forced off
//   - theme is stored in nacho-theme.ini, not in launcher.ini, so first-run profile
//     writing and the upstream LumeGX Launcher.exe are unaffected
//   - the selected theme is passed to the engine as the additive LARP_NACHO_THEME
//     variable; older engines ignore it, themed engines use it for F10/F9 colours.
//
// Built with the .NET Framework csc.exe (C# 5 syntax only), see build.ps1.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Management;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("Play Nacho Launcher")]
[assembly: AssemblyDescription("Play Nacho Launcher - RDNA 1 (RX 5000 series) low-tier package (Style B: Nacho Medianoche)")]
[assembly: AssemblyProduct("nacho")]
[assembly: AssemblyCompany("nacho community package")]
[assembly: AssemblyCopyright("GPL-3.0-or-later")]
[assembly: AssemblyVersion("3.0.0.0")]
[assembly: AssemblyFileVersion("3.0.0.0")]

internal sealed class NachoTheme
{
    public string Id;
    public string Name;
    public bool Light;
    public int Radius;
    public bool OutlinedPlay;
    public Color Background, TitleBar, Panel, Card, Line, Text, Muted, Accent, AccentText, OnAccent, Accent2, Fixed, Live;

    public static readonly NachoTheme[] All = new NachoTheme[]
    {
        new NachoTheme
        {
            Id = "medianoche", Name = "Medianoche", Light = false, Radius = 6, OutlinedPlay = true,
            Background = Color.FromArgb(0x0D, 0x0F, 0x12), TitleBar = Color.FromArgb(0x0B, 0x0D, 0x10),
            Panel = Color.FromArgb(0x12, 0x15, 0x1A), Card = Color.FromArgb(0x17, 0x1B, 0x21),
            Line = Color.FromArgb(0x2A, 0x30, 0x38), Text = Color.FromArgb(0xF2, 0xEF, 0xE7),
            Muted = Color.FromArgb(0x8C, 0x96, 0xA3), Accent = Color.FromArgb(0xB8, 0xFF, 0x3D), AccentText = Color.FromArgb(0xB8, 0xFF, 0x3D),
            OnAccent = Color.FromArgb(0x0D, 0x0F, 0x12), Accent2 = Color.FromArgb(0xFF, 0x4D, 0x8D),
            Fixed = Color.FromArgb(0xFF, 0x6E, 0x9C), Live = Color.FromArgb(0xB8, 0xFF, 0x3D)
        },
        new NachoTheme
        {
            Id = "sol", Name = "Sol", Light = false, Radius = 12, OutlinedPlay = false,
            Background = Color.FromArgb(0x1B, 0x15, 0x12), TitleBar = Color.FromArgb(0x17, 0x11, 0x0D),
            Panel = Color.FromArgb(0x22, 0x1A, 0x15), Card = Color.FromArgb(0x2A, 0x20, 0x18),
            Line = Color.FromArgb(0x4A, 0x38, 0x27), Text = Color.FromArgb(0xFF, 0xF3, 0xDC),
            Muted = Color.FromArgb(0xC7, 0xB6, 0x9A), Accent = Color.FromArgb(0xF6, 0xB5, 0x3C), AccentText = Color.FromArgb(0xF6, 0xB5, 0x3C),
            OnAccent = Color.FromArgb(0x1B, 0x15, 0x12), Accent2 = Color.FromArgb(0xE5, 0x48, 0x3F),
            Fixed = Color.FromArgb(0xFF, 0x7A, 0x6E), Live = Color.FromArgb(0x7B, 0xDA, 0x85)
        },
        new NachoTheme
        {
            Id = "comal", Name = "Comal", Light = false, Radius = 2, OutlinedPlay = false,
            Background = Color.FromArgb(0x12, 0x10, 0x0E), TitleBar = Color.FromArgb(0x10, 0x0E, 0x0C),
            Panel = Color.FromArgb(0x1A, 0x17, 0x14), Card = Color.FromArgb(0x20, 0x1C, 0x18),
            Line = Color.FromArgb(0x3A, 0x34, 0x2C), Text = Color.FromArgb(0xF4, 0xE3, 0xBD),
            Muted = Color.FromArgb(0xA7, 0x9F, 0x91), Accent = Color.FromArgb(0xF6, 0xB5, 0x3C), AccentText = Color.FromArgb(0xF6, 0xB5, 0x3C),
            OnAccent = Color.FromArgb(0x12, 0x10, 0x0E), Accent2 = Color.FromArgb(0xD7, 0x26, 0x3D),
            Fixed = Color.FromArgb(0xFF, 0x8B, 0x7A), Live = Color.FromArgb(0xB9, 0xE3, 0x6B)
        },
        new NachoTheme
        {
            Id = "clasico", Name = "Cl\u00e1sico", Light = true, Radius = 10, OutlinedPlay = false,
            Background = Color.FromArgb(0xF7, 0xEA, 0xD2), TitleBar = Color.FromArgb(0xEF, 0xE0, 0xC4),
            Panel = Color.FromArgb(0xFF, 0xF8, 0xE9), Card = Color.FromArgb(0xF1, 0xE1, 0xC4),
            Line = Color.FromArgb(0xD9, 0xC7, 0xA7), Text = Color.FromArgb(0x2A, 0x23, 0x20),
            Muted = Color.FromArgb(0x5F, 0x53, 0x44), Accent = Color.FromArgb(0xB7, 0x45, 0x22), AccentText = Color.FromArgb(0xB7, 0x45, 0x22),
            OnAccent = Color.FromArgb(0xFF, 0xF8, 0xEC), Accent2 = Color.FromArgb(0x6E, 0x9C, 0x4F),
            Fixed = Color.FromArgb(0x9C, 0x35, 0x22), Live = Color.FromArgb(0x3C, 0x6A, 0x22)
        }
    };

    public static NachoTheme Find(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            foreach (NachoTheme t in All)
                if (string.Equals(t.Id, id.Trim(), StringComparison.OrdinalIgnoreCase)) return t;
        }
        return All[0];
    }

    public static NachoTheme Next(string id)
    {
        for (int i = 0; i < All.Length; i++)
        {
            if (string.Equals(All[i].Id, id, StringComparison.OrdinalIgnoreCase))
                return All[(i + 1) % All.Length];
        }
        return All[0];
    }
}

internal sealed class ProfileRow
{
    public string Label, Value;
    public int Kind; // 0 normal, 1 live, 2 fixed/off
    public ProfileRow(string label, string value, int kind) { Label = label; Value = value; Kind = kind; }
}

internal sealed class QuickItem
{
    public string Id, Label;
    public QuickItem(string id, string label) { Id = id; Label = label; }
}

internal sealed class OptionItem
{
    public string Id, Label, Value;
    public OptionItem(string id, string label, string value) { Id = id; Label = label; Value = value; }
}

internal sealed class ViewState
{
    public NachoTheme Theme;
    public List<ProfileRow> Rows = new List<ProfileRow>();
    public List<QuickItem> Quick = new List<QuickItem>();
    public List<OptionItem> Options = new List<OptionItem>();
    public string PlayLabel = "PLAY";
    public string TaglineSuffix = "ready to play";
    public string StatusLeft = "READY \u00b7 saves in data\\7952987A \u00b7 cache warm";
    public int StatusKind = 1; // 0 accent, 1 live/ready, 2 error/fixed
    public string Overlay = "none"; // none | about | notice
    public string NoticeTitle = "";
    public string NoticeBody = "";
    public bool NoticeError = false;
    public string HoverId = "";
    public string PressedId = "";
}

internal static class LauncherLayout
{
    public const float W = 900f;
    public const float H = 560f;
    public const float TitleH = 36f;
    public static readonly RectangleF Profile = new RectangleF(34f, 185f, 455f, 270f);
    public static readonly RectangleF Play = new RectangleF(513f, 185f, 353f, 116f);
    public static readonly RectangleF Close = new RectangleF(860f, 0f, 40f, 36f);
    public static readonly RectangleF Minimize = new RectangleF(820f, 0f, 40f, 36f);
    public static readonly RectangleF OverlayBack = new RectangleF(746f, 498f, 120f, 36f);
    public static readonly RectangleF NoticePanel = new RectangleF(160f, 168f, 580f, 264f);
    public static readonly RectangleF NoticeOk = new RectangleF(596f, 378f, 112f, 36f);

    public static RectangleF Quick(int index)
    {
        int col = index % 2;
        int row = index / 2;
        float bw = (353f - 8f) / 2f;
        return new RectangleF(513f + col * (bw + 8f), 313f + row * 44f, bw, 36f);
    }

    public static RectangleF Option(int index)
    {
        return new RectangleF(64f, 186f + index * 62f, 772f, 50f);
    }
}

internal static class LauncherRenderer
{
    static readonly Color Transparent = Color.FromArgb(0, 0, 0, 0);

    static Font MakeFont(string family, float size, FontStyle style)
    {
        try { return new Font(family, size, style, GraphicsUnit.Point); }
        catch { return new Font("Segoe UI", size, style, GraphicsUnit.Point); }
    }

    static Font Body(float size) { return MakeFont("Segoe UI", size, FontStyle.Regular); }
    static Font Semi(float size) { return MakeFont("Segoe UI Semibold", size, FontStyle.Regular); }
    static Font Mono(float size, bool bold) { return MakeFont("Consolas", size, bold ? FontStyle.Bold : FontStyle.Regular); }

    static StringFormat Sf(StringAlignment align, bool wrap)
    {
        StringFormat sf = new StringFormat(StringFormat.GenericTypographic);
        sf.Alignment = align;
        sf.LineAlignment = wrap ? StringAlignment.Near : StringAlignment.Center;
        if (wrap)
        {
            sf.FormatFlags = (sf.FormatFlags & ~StringFormatFlags.NoWrap) & ~StringFormatFlags.NoClip;
            sf.Trimming = StringTrimming.None;
        }
        else
        {
            sf.FormatFlags |= StringFormatFlags.NoWrap;
            sf.Trimming = StringTrimming.EllipsisCharacter;
        }
        return sf;
    }

    static void Text(Graphics g, string value, Font font, Color color, RectangleF rect, StringAlignment align)
    {
        using (SolidBrush b = new SolidBrush(color))
        using (StringFormat sf = Sf(align, false))
            g.DrawString(value, font, b, rect, sf);
    }

    static float TextWidth(Graphics g, string value, Font font)
    {
        using (StringFormat sf = Sf(StringAlignment.Near, false))
            return g.MeasureString(value, font, 10000, sf).Width;
    }

    static float SpaceWidth(Graphics g, Font font)
    {
        using (StringFormat sf = Sf(StringAlignment.Near, false))
        {
            float withSpace = g.MeasureString("A A", font, 10000, sf).Width;
            float without = g.MeasureString("AA", font, 10000, sf).Width;
            float w = withSpace - without;
            if (w > 0.2f) return w;
            return Math.Max(1f, font.Size * 0.42f);
        }
    }

    static float DrawSpaced(Graphics g, string value, Font font, Color color, float x, float centerY, float spacing)
    {
        float space = SpaceWidth(g, font);
        using (SolidBrush b = new SolidBrush(color))
        using (StringFormat sf = Sf(StringAlignment.Near, false))
        {
            float cx = x;
            foreach (char ch in value)
            {
                if (ch == ' ')
                {
                    cx += space + spacing;
                    continue;
                }
                string part = ch.ToString();
                float cw = g.MeasureString(part, font, 10000, sf).Width;
                g.DrawString(part, font, b, new RectangleF(cx, centerY - 70f, cw + 8f, 140f), sf);
                cx += cw + spacing;
            }
            return cx - spacing - x;
        }
    }

    static float MeasureSpaced(Graphics g, string value, Font font, float spacing)
    {
        float space = SpaceWidth(g, font);
        using (StringFormat sf = Sf(StringAlignment.Near, false))
        {
            float total = 0f;
            foreach (char ch in value)
                total += (ch == ' ' ? space : g.MeasureString(ch.ToString(), font, 10000, sf).Width) + spacing;
            return Math.Max(0f, total - spacing);
        }
    }

    static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        GraphicsPath p = new GraphicsPath();
        if (radius <= 0.01f) { p.AddRectangle(r); return p; }
        float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180f, 90f);
        p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
        p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
        p.CloseFigure();
        return p;
    }

    static Color Blend(Color a, Color b, float amountB)
    {
        return Color.FromArgb(a.A, (int)(a.R + (b.R - a.R) * amountB), (int)(a.G + (b.G - a.G) * amountB), (int)(a.B + (b.B - a.B) * amountB));
    }

    static GraphicsPath ChipPath(RectangleF r)
    {
        float x = r.X, y = r.Y, w = r.Width, h = r.Height;
        GraphicsPath p = new GraphicsPath();
        p.StartFigure();
        p.AddLine(x + 0.50f * w, y + 0.05f * h, x + 0.93f * w, y + 0.85f * h);
        p.AddBezier(x + 0.93f * w, y + 0.85f * h, x + 0.98f * w, y + 0.95f * h, x + 0.94f * w, y + 0.96f * h, x + 0.85f * w, y + 0.96f * h);
        p.AddLine(x + 0.85f * w, y + 0.96f * h, x + 0.15f * w, y + 0.96f * h);
        p.AddBezier(x + 0.15f * w, y + 0.96f * h, x + 0.06f * w, y + 0.96f * h, x + 0.02f * w, y + 0.95f * h, x + 0.07f * w, y + 0.85f * h);
        p.CloseFigure();
        return p;
    }

    static void DrawChip(Graphics g, RectangleF r, NachoTheme t, bool withN)
    {
        using (GraphicsPath cp = ChipPath(r))
        using (SolidBrush accent = new SolidBrush(t.Accent))
        using (SolidBrush facet = new SolidBrush(Color.FromArgb(118, t.Accent2)))
        using (SolidBrush seed = new SolidBrush(Color.FromArgb(78, t.OnAccent)))
        using (Pen edge = new Pen(Color.FromArgb(120, t.Line), Math.Max(1f, r.Width * 0.025f)))
        {
            g.FillPath(accent, cp);
            GraphicsState saved = g.Save();
            g.SetClip(cp);
            PointF[] pts = new PointF[]
            {
                new PointF(r.X + 0.50f * r.Width, r.Y),
                new PointF(r.Right, r.Y),
                new PointF(r.Right, r.Bottom),
                new PointF(r.X + 0.68f * r.Width, r.Bottom)
            };
            g.FillPolygon(facet, pts);
            float s1 = r.Width * 0.085f;
            g.FillEllipse(seed, r.X + 0.30f * r.Width, r.Y + 0.66f * r.Height, s1, s1);
            float s2 = r.Width * 0.06f;
            g.FillEllipse(seed, r.X + 0.61f * r.Width, r.Y + 0.58f * r.Height, s2, s2);
            float s3 = r.Width * 0.05f;
            g.FillEllipse(seed, r.X + 0.47f * r.Width, r.Y + 0.80f * r.Height, s3, s3);
            g.Restore(saved);
            g.DrawPath(edge, cp);
        }
        if (withN)
        {
            using (Font nf = new Font("Segoe UI", r.Height * 0.42f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush nb = new SolidBrush(t.OnAccent))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                RectangleF nr = new RectangleF(r.X - 2f, r.Y + r.Height * 0.17f, r.Width + 4f, r.Height * 0.82f);
                g.DrawString("N", nf, nb, nr, sf);
            }
        }
    }

    static void DrawGlow(Graphics g, NachoTheme t)
    {
        RectangleF glowRect = new RectangleF(500f, -230f, 640f, 460f);
        using (GraphicsPath gp = new GraphicsPath())
        {
            gp.AddEllipse(glowRect);
            using (PathGradientBrush pgb = new PathGradientBrush(gp))
            {
                pgb.CenterColor = Color.FromArgb(t.Light ? 30 : 34, t.Accent);
                pgb.SurroundColors = new Color[] { Transparent };
                g.FillPath(pgb, gp);
            }
        }
    }

    public static void Render(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using (SolidBrush bg = new SolidBrush(t.Background))
            g.FillRectangle(bg, 0f, 0f, LauncherLayout.W, LauncherLayout.H);

        DrawGlow(g, t);
        DrawTitleBar(g, s);
        DrawBrand(g, s);
        DrawProfile(g, s);
        DrawPlay(g, s);
        DrawQuick(g, s);
        DrawStatus(g, s);

        if (s.Overlay == "about") DrawAbout(g, s);
        else if (s.Overlay == "options") DrawOptions(g, s);
        else if (s.Overlay == "notice") DrawNotice(g, s);

        using (Pen edge = new Pen(t.Line, 1f))
            g.DrawRectangle(edge, 0.5f, 0.5f, LauncherLayout.W - 1f, LauncherLayout.H - 1f);
    }

    static void DrawTitleBar(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        using (SolidBrush bar = new SolidBrush(t.TitleBar))
            g.FillRectangle(bar, 0f, 0f, LauncherLayout.W, LauncherLayout.TitleH);
        using (Pen line = new Pen(t.Line, 1f))
            g.DrawLine(line, 0f, LauncherLayout.TitleH - 0.5f, LauncherLayout.W, LauncherLayout.TitleH - 0.5f);

        DrawChip(g, new RectangleF(18f, 10f, 16f, 16f), t, false);
        using (Font f = Mono(8f, false))
            DrawSpaced(g, "PLAY NACHO LAUNCHER", f, t.Muted, 44f, 18f, 1.1f);

        bool darkScrim = !t.Light;
        for (int i = 0; i < 2; i++)
        {
            bool close = i == 0;
            RectangleF r = close ? LauncherLayout.Close : LauncherLayout.Minimize;
            string id = close ? "title-close" : "title-min";
            bool hot = s.HoverId == id;
            bool down = s.PressedId == id;
            if (hot || down)
            {
                using (SolidBrush hb = new SolidBrush(close ? Color.FromArgb(down ? 78 : 58, t.Fixed) : Color.FromArgb(down ? 40 : 24, t.Text)))
                using (GraphicsPath hp = RoundRect(new RectangleF(r.X + 5f, r.Y + 5f, r.Width - 10f, r.Height - 10f), 4f))
                    g.FillPath(hb, hp);
            }
            Color glyph = close && hot ? t.Fixed : (hot ? t.Text : t.Muted);
            using (Pen p = new Pen(glyph, 1.6f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                if (close)
                {
                    g.DrawLine(p, r.X + 15f, r.Y + 14f, r.X + 25f, r.Y + 22f);
                    g.DrawLine(p, r.X + 25f, r.Y + 14f, r.X + 15f, r.Y + 22f);
                }
                else
                {
                    g.DrawLine(p, r.X + 14f, r.Y + 18f, r.X + 26f, r.Y + 18f);
                }
            }
        }
    }

    static void DrawBrand(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        DrawChip(g, new RectangleF(34f, 58f, 58f, 58f), t, true);

        bool thinWordmark = t.Id == "medianoche";
        using (Font wf = MakeFont(thinWordmark ? "Segoe UI Light" : "Segoe UI", thinWordmark ? 37f : 35f, thinWordmark ? FontStyle.Regular : FontStyle.Bold))
            DrawSpaced(g, "NACHO", wf, t.Text, 108f, 78f, thinWordmark ? 4.0f : 1.5f);

        using (Font sm = Semi(8.2f))
        {
            string sub = "RX 5000 \u00b7 RDNA 1";
            float tw = MeasureSpaced(g, sub, sm, 1.35f);
            RectangleF pill = new RectangleF(109f, 105f, tw + 20f, 19f);
            using (GraphicsPath pp = RoundRect(pill, Math.Min(9.5f, t.Radius * 0.8f)))
            using (SolidBrush ab = new SolidBrush(t.Accent))
                g.FillPath(ab, pp);
            DrawSpaced(g, sub, sm, t.OnAccent, pill.X + 10f, pill.Y + pill.Height / 2f, 1.35f);
        }

        // tagline
        using (Font bold = Semi(9.2f))
        using (Font normal = Body(9.2f))
        using (SolidBrush tb = new SolidBrush(t.Text))
        using (SolidBrush mb = new SolidBrush(t.Muted))
        using (StringFormat sf = Sf(StringAlignment.Near, false))
        {
            float x = 34f;
            float cy = 153f;
            string a = "Play Nacho Launcher";
            g.DrawString(a, bold, tb, new RectangleF(x, cy - 30f, 200f, 60f), sf);
            x += g.MeasureString(a, bold, 10000, sf).Width + 2f;
            string b = "  \u00b7  LumeGX 1.0.8 base  \u00b7  " + s.TaglineSuffix;
            g.DrawString(b, normal, mb, new RectangleF(x, cy - 30f, 760f, 60f), sf);
        }
    }

    static void DrawProfile(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        RectangleF r = LauncherLayout.Profile;
        using (GraphicsPath p = RoundRect(r, t.Radius))
        using (SolidBrush fill = new SolidBrush(t.Card))
        using (Pen border = new Pen(t.Line, 1f))
        {
            g.FillPath(fill, p);
            g.DrawPath(border, p);
        }

        using (Font head = Mono(7.9f, true))
        using (Font sub = Mono(7.2f, false))
        {
            DrawSpaced(g, "RDNA 1 PROFILE", head, t.Muted, r.X + 18f, r.Y + 21f, 1.25f);
            Text(g, "LOW TIER \u00b7 RDNA 1", sub, Color.FromArgb(170, t.Muted), new RectangleF(r.X + 260f, r.Y + 11f, r.Width - 278f, 20f), StringAlignment.Far);
        }
        using (Pen sep = new Pen(t.Line, 1f))
            g.DrawLine(sep, r.X + 18f, r.Y + 40f, r.Right - 18f, r.Y + 40f);

        float rowTop = r.Y + 48f;
        float rowH = (r.Height - 48f - 10f) / Math.Max(1, s.Rows.Count);
        using (Font lf = Mono(7.7f, false))
        using (Font vf = Semi(9.1f))
        {
            for (int i = 0; i < s.Rows.Count; i++)
            {
                ProfileRow row = s.Rows[i];
                float cy = rowTop + (i + 0.5f) * rowH;
                Color vc = row.Kind == 1 ? t.Live : (row.Kind == 2 ? t.Fixed : t.Text);
                Text(g, row.Label, lf, t.Muted, new RectangleF(r.X + 18f, cy - 14f, 190f, 28f), StringAlignment.Near);
                Text(g, row.Value, vf, vc, new RectangleF(r.X + 200f, cy - 14f, r.Width - 200f - 18f, 28f), StringAlignment.Far);
                if (i < s.Rows.Count - 1)
                {
                    using (Pen dash = new Pen(Color.FromArgb(120, t.Line), 1f))
                    {
                        dash.DashStyle = DashStyle.Dot;
                        g.DrawLine(dash, r.X + 18f, rowTop + (i + 1) * rowH, r.Right - 18f, rowTop + (i + 1) * rowH);
                    }
                }
            }
        }
    }

    static bool Hot(ViewState s, string id)
    {
        return s.Overlay == "none" && (s.HoverId == id || s.PressedId == id);
    }

    static void DrawPlay(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        RectangleF r = LauncherLayout.Play;
        bool hot = Hot(s, "play");
        bool down = s.Overlay == "none" && s.PressedId == "play";
        Color fillColor, textColor, borderColor;
        if (t.OutlinedPlay)
        {
            if (hot)
            {
                fillColor = Blend(t.Accent, Color.Black, down ? 0.08f : 0f);
                textColor = t.OnAccent;
                borderColor = fillColor;
            }
            else
            {
                fillColor = Color.FromArgb(14, t.Accent);
                textColor = t.Accent;
                borderColor = t.Accent;
            }
        }
        else
        {
            fillColor = hot ? (t.Light ? Blend(t.Accent, Color.Black, 0.08f) : Blend(t.Accent, Color.White, 0.10f)) : t.Accent;
            textColor = t.OnAccent;
            borderColor = fillColor;
        }

        using (GraphicsPath p = RoundRect(r, t.Radius))
        using (SolidBrush fb = new SolidBrush(fillColor))
        using (Pen bp = new Pen(borderColor, 2f))
        {
            g.FillPath(fb, p);
            g.DrawPath(bp, p);
        }

        bool isPlay = s.PlayLabel == "PLAY";
        if (isPlay)
        {
            using (Font pf = Semi(21.5f))
            using (SolidBrush tb = new SolidBrush(textColor))
            {
                float spacing = 2.6f;
                float tw = MeasureSpaced(g, "PLAY", pf, spacing);
                float triW = 15f, gap = 14f;
                float total = triW + gap + tw;
                float x = r.X + (r.Width - total) / 2f;
                float cy = r.Y + r.Height / 2f;
                PointF[] tri = new PointF[]
                {
                    new PointF(x, cy - 10f), new PointF(x + triW, cy), new PointF(x, cy + 10f)
                };
                g.FillPolygon(tb, tri);
                DrawSpaced(g, "PLAY", pf, textColor, x + triW + gap, cy, spacing);
            }
        }
        else
        {
            using (Font sfnt = Semi(13.5f))
                Text(g, s.PlayLabel, sfnt, textColor, r, StringAlignment.Center);
        }
    }

    static void DrawQuickButton(Graphics g, ViewState s, RectangleF r, string label, string id, bool primary)
    {
        NachoTheme t = s.Theme;
        bool hot = s.Overlay == "none" && (s.HoverId == id || s.PressedId == id);
        bool down = s.Overlay == "none" && s.PressedId == id;
        Color fillColor = t.Card;
        Color textColor = primary ? t.OnAccent : t.Text;
        Color borderColor = t.Line;
        if (hot)
        {
            if (down)
            {
                fillColor = t.Accent;
                textColor = t.OnAccent;
                borderColor = t.Accent;
            }
            else
            {
                fillColor = t.Light ? Blend(t.Card, Color.White, 0.28f) : Blend(t.Card, t.Text, 0.07f);
                textColor = t.Light ? t.Text : t.Accent;
                borderColor = t.Accent;
            }
        }
        using (GraphicsPath p = RoundRect(r, Math.Min(t.Radius, 8f)))
        using (SolidBrush fb = new SolidBrush(fillColor))
        using (Pen bp = new Pen(borderColor, hot ? 1.6f : 1f))
        {
            g.FillPath(fb, p);
            g.DrawPath(bp, p);
        }
        using (Font qf = Semi(8.8f))
        {
            if (id == "theme")
            {
                float tw = TextWidth(g, label, qf);
                float total = 9f + 8f + tw;
                float x = r.X + (r.Width - total) / 2f;
                using (SolidBrush dot = new SolidBrush(hot && !down ? t.Accent : (down ? t.OnAccent : t.Accent)))
                    g.FillEllipse(dot, x, r.Y + r.Height / 2f - 4f, 8f, 8f);
                Text(g, label, qf, textColor, new RectangleF(x + 17f, r.Y, tw + 20f, r.Height), StringAlignment.Near);
            }
            else
            {
                Text(g, label, qf, textColor, r, StringAlignment.Center);
            }
        }
    }

    static void DrawQuick(Graphics g, ViewState s)
    {
        for (int i = 0; i < s.Quick.Count && i < 6; i++)
            DrawQuickButton(g, s, LauncherLayout.Quick(i), s.Quick[i].Label, s.Quick[i].Id, false);
    }

    static void DrawStatus(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        using (Pen line = new Pen(t.Line, 1f))
            g.DrawLine(line, 34f, 484f, 866f, 484f);

        Color dotColor = s.StatusKind == 1 ? t.Live : (s.StatusKind == 2 ? t.Fixed : t.AccentText);
        using (SolidBrush db = new SolidBrush(dotColor))
            g.FillEllipse(db, 34f, 499f, 8f, 8f);

        using (Font sm = Mono(7.9f, false))
        using (StringFormat sf = Sf(StringAlignment.Near, false))
        {
            string left = s.StatusLeft;
            int cut = left.IndexOf(" \u00b7 ");
            if (cut < 0) cut = left.Length;
            string first = left.Substring(0, cut);
            string rest = cut < left.Length ? left.Substring(cut) : "";
            float x = 49f;
            float cy = 503f;
            using (SolidBrush fb = new SolidBrush(dotColor))
                g.DrawString(first, sm, fb, new RectangleF(x, cy - 20f, 700f, 40f), sf);
            x += g.MeasureString(first, sm, 10000, sf).Width;
            if (rest.Length > 0)
            {
                using (SolidBrush mb = new SolidBrush(t.Muted))
                    g.DrawString(rest, sm, mb, new RectangleF(x, cy - 20f, 700f, 40f), sf);
            }
        }

        using (Font sm = Mono(7.9f, false))
        using (Font tiny = Mono(6.9f, false))
        {
            Text(g, "PLAY NACHO LAUNCHER \u00b7 V3", sm, t.Muted, new RectangleF(580f, 493f, 286f, 20f), StringAlignment.Far);
            Text(g, "LumeGX 1.0.8 base \u00b7 GPL-3.0-or-later", tiny, Color.FromArgb(190, t.Muted), new RectangleF(580f, 518f, 286f, 20f), StringAlignment.Far);
            Text(g, "No game files included \u00b7 not affiliated with Rockstar Games or Take-Two Interactive", tiny, Color.FromArgb(180, t.Muted), new RectangleF(34f, 518f, 540f, 20f), StringAlignment.Near);
        }
    }

    static void DrawBlock(Graphics g, ref float y, string label, string body, NachoTheme t)
    {
        using (Font lf = Mono(7.8f, true))
        using (Font bf = Body(9.2f))
        using (StringFormat sf = Sf(StringAlignment.Near, true))
        using (SolidBrush lb = new SolidBrush(t.AccentText))
        using (SolidBrush tb = new SolidBrush(t.Text))
        {
            DrawSpaced(g, label, lf, t.AccentText, 62f, y + 7f, 1.2f);
            y += 22f;
            SizeF size = g.MeasureString(body, bf, new SizeF(776f, 1000f), sf);
            RectangleF br = new RectangleF(62f, y, 776f, size.Height + 6f);
            g.DrawString(body, bf, tb, br, sf);
            y += size.Height + 20f;
        }
    }

    static void DrawOverlayButton(Graphics g, ViewState s, RectangleF r, string label)
    {
        bool hot = s.HoverId == "overlay-ok" || s.PressedId == "overlay-ok";
        bool down = s.PressedId == "overlay-ok";
        NachoTheme t = s.Theme;
        Color fill = down ? t.Accent : (hot ? Color.FromArgb(20, t.Accent) : t.Card);
        Color text = down ? t.OnAccent : (hot ? t.AccentText : t.Text);
        using (GraphicsPath p = RoundRect(r, Math.Min(t.Radius, 8f)))
        using (SolidBrush fb = new SolidBrush(fill))
        using (Pen bp = new Pen(hot ? t.Accent : t.Line, hot ? 1.6f : 1f))
        {
            g.FillPath(fb, p);
            g.DrawPath(bp, p);
        }
        using (Font f = Semi(9.0f))
            Text(g, label, f, text, r, StringAlignment.Center);
    }

    static void DrawAbout(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        using (SolidBrush bg = new SolidBrush(t.Background))
            g.FillRectangle(bg, 0f, LauncherLayout.TitleH, LauncherLayout.W, LauncherLayout.H - LauncherLayout.TitleH);
        // short accent rail
        using (SolidBrush rail = new SolidBrush(t.Accent))
            g.FillRectangle(rail, 34f, 58f, 4f, 68f);

        using (Font cap = Mono(7.8f, true))
            DrawSpaced(g, "ABOUT", cap, t.AccentText, 52f, 64f, 1.3f);
        using (Font hf = Semi(21f))
            Text(g, "NACHO LAUNCHER", hf, t.Text, new RectangleF(52f, 74f, 600f, 38f), StringAlignment.Near);
        using (Font sub = Mono(7.7f, false))
            Text(g, "LAUNCHER V3  \u00b7  STYLE B \u2014 NACHO MEDIANOCHE  \u00b7  RDNA 1 / RX 5000 SERIES", sub, t.Muted, new RectangleF(250f, 86f, 590f, 20f), StringAlignment.Far);
        using (Pen line = new Pen(t.Line, 1f))
            g.DrawLine(line, 62f, 132f, 838f, 132f);

        float y = 148f;
        DrawBlock(g, ref y, "THE LAUNCHER",
            "Custom Nacho launcher for the RDNA 1 (RX 5000 series) low-tier package. It keeps the same Series S low-tier profile, first-run defaults, user.env handling and engine launch contract as the earlier launcher. No game files are included. Not affiliated with Rockstar Games or Take-Two Interactive.", t);
        DrawBlock(g, ref y, "ENGINE & CREDITS",
            "Engine: LumeGX 1.0.8 base (GPL-3.0-or-later), official release binary unchanged. LumeGX-RDNA1 by gabztoo. The upstream LumeGX Vista launcher by dgm21 is bundled unchanged and can still be started from the package. Community credits: iceboerg00/larp-amd, LARP, Microsoft Agility SDK, AMD FidelityFX and SDL3. Licence and source details are in LICENSE.", t);
        DrawBlock(g, ref y, "THEME & PRIVACY",
            "Medianoche uses off-black, parchment and electric lime. Theme choice is saved locally in nacho-theme.ini. Branding changes no shader, renderer, profile or gameplay setting and makes no network request.", t);

        DrawOverlayButton(g, s, LauncherLayout.OverlayBack, "Back");
    }

    static void DrawOptions(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        using (SolidBrush bg = new SolidBrush(t.Background))
            g.FillRectangle(bg, 0f, LauncherLayout.TitleH, LauncherLayout.W, LauncherLayout.H - LauncherLayout.TitleH);
        using (SolidBrush rail = new SolidBrush(t.Accent))
            g.FillRectangle(rail, 34f, 58f, 4f, 68f);

        using (Font cap = Mono(7.8f, true))
            DrawSpaced(g, "OPTIONS", cap, t.AccentText, 52f, 64f, 1.3f);
        using (Font hf = Semi(21f))
            Text(g, "NACHO OPTIONS", hf, t.Text, new RectangleF(52f, 74f, 600f, 38f), StringAlignment.Near);
        using (Font sub = Mono(7.7f, false))
            Text(g, "CLICK A ROW TO CHANGE  \u00b7  SAVED IMMEDIATELY", sub, t.Muted, new RectangleF(380f, 86f, 460f, 20f), StringAlignment.Far);
        using (Pen line = new Pen(t.Line, 1f))
            g.DrawLine(line, 62f, 132f, 838f, 132f);

        using (Font lf = Mono(8.4f, true))
        using (Font vf = Semi(12.5f))
        {
            for (int i = 0; i < s.Options.Count; i++)
            {
                OptionItem item = s.Options[i];
                RectangleF r = LauncherLayout.Option(i);
                string id = "opt" + i;
                bool hot = s.HoverId == id || s.PressedId == id;
                using (GraphicsPath p = RoundRect(r, t.Radius))
                using (SolidBrush fill = new SolidBrush(hot ? t.Accent : t.Card))
                using (Pen border = new Pen(hot ? t.Accent : t.Line, 1f))
                {
                    g.FillPath(fill, p);
                    g.DrawPath(border, p);
                }
                Color lc = hot ? t.OnAccent : t.Text;
                Color vc = hot ? t.OnAccent : t.AccentText;
                Text(g, item.Label, lf, lc, new RectangleF(r.X + 18f, r.Y, 390f, r.Height), StringAlignment.Near);
                Text(g, item.Value, vf, vc, new RectangleF(r.X + 400f, r.Y, r.Width - 418f, r.Height), StringAlignment.Far);
            }
        }
        using (Font hint = Mono(6.9f, false))
        {
            Text(g, "FRAME RATE: 30 / 40 / 60 (OPTIONS.INI; UPDATES AN EXISTING USER.ENV OVERRIDE)", hint, t.Muted, new RectangleF(64f, 378f, 780f, 18f), StringAlignment.Near);
            Text(g, "CONTROLS: AUTO / XBOX PAD / PLAYSTATION PAD / KEYBOARD + MOUSE (USER.ENV)", hint, t.Muted, new RectangleF(64f, 396f, 780f, 18f), StringAlignment.Near);
            Text(g, "STREAM BUDGET: 2500 MB DEFAULT FOR RDNA 1  \u00b7  2000 MB LOWERS STREAMING (TEXTURES MAY POP IN)", hint, t.Muted, new RectangleF(64f, 414f, 780f, 18f), StringAlignment.Near);
            Text(g, "OPTIONS.INI STREAM_BUDGET=DEFAULT MEANS 2500 MB EXPLICIT  \u00b7  FRAME GENERATION STAYS FORCED OFF", hint, t.Muted, new RectangleF(64f, 432f, 780f, 18f), StringAlignment.Near);
        }

        DrawOverlayButton(g, s, LauncherLayout.OverlayBack, "Back");
    }

    static void DrawNotice(Graphics g, ViewState s)
    {
        NachoTheme t = s.Theme;
        using (SolidBrush scrim = new SolidBrush(t.Light ? Color.FromArgb(150, 35, 30, 25) : Color.FromArgb(185, 0, 0, 0)))
            g.FillRectangle(scrim, 0f, LauncherLayout.TitleH, LauncherLayout.W, LauncherLayout.H - LauncherLayout.TitleH);

        RectangleF r = LauncherLayout.NoticePanel;
        using (GraphicsPath p = RoundRect(r, t.Radius))
        using (SolidBrush fill = new SolidBrush(t.Panel))
        using (Pen border = new Pen(t.Line, 1f))
        {
            g.FillPath(fill, p);
            g.DrawPath(border, p);
        }
        Color capColor = s.NoticeError ? t.Fixed : t.AccentText;
        using (SolidBrush rail = new SolidBrush(capColor))
            g.FillRectangle(rail, r.X + 28f, r.Y + 26f, 4f, 16f);
        using (Font cap = Mono(7.8f, true))
            DrawSpaced(g, s.NoticeError ? "ERROR" : "NOTICE", cap, capColor, r.X + 42f, r.Y + 34f, 1.4f);
        using (Font hf = Semi(15.5f))
            Text(g, s.NoticeTitle, hf, t.Text, new RectangleF(r.X + 28f, r.Y + 52f, r.Width - 56f, 44f), StringAlignment.Near);
        using (Font bf = Body(9.1f))
        using (StringFormat sf = Sf(StringAlignment.Near, true))
        using (SolidBrush tb = new SolidBrush(t.Text))
        {
            // Keep the body clear of the OK button (y=378): four lines fit and longer text clips.
            RectangleF br = new RectangleF(r.X + 28f, r.Y + 94f, r.Width - 56f, 84f);
            g.DrawString(s.NoticeBody, bf, tb, br, sf);
        }
        DrawOverlayButton(g, s, LauncherLayout.NoticeOk, "OK");
    }
}

internal sealed class LauncherForm : Form
{
    readonly string _root;
    readonly string _iniPath;
    string _gameDir = "";
    bool _packageOk = false;
    string _packageError = "";
    bool _gameReady = false;
    NachoTheme _theme;
    string _overlay = "none";
    string _noticeTitle = "";
    string _noticeBody = "";
    bool _noticeError = false;
    string _hover = "";
    string _pressed = "";
    string _statusOverride = "";
    int _statusKindOverride = -1;
    string _frameRate = "30";
    string _streamBudget = "2500";
    string _controlsPreset = "auto";
    string _controlsDetail = "Auto (follow device)";
    volatile string _gpuName = "GPU not detected";
    bool _gpuStarted = false;
    System.Windows.Forms.Timer _statusTimer;
    float _scale = 1f;
    bool _dragging = false;
    Point _dragOffset;
    bool _autoPrompted = false;

    public LauncherForm(string root)
    {
        _root = root;
        _iniPath = Path.Combine(root, "launcher.ini");
        _theme = NachoTheme.Find(Program.ReadTheme(_root));
        _gpuName = "Detecting GPU...";

        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = true;
        Text = "Play Nacho Launcher";
        KeyPreview = true;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        try
        {
            Icon ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (ico != null) Icon = ico;
        }
        catch { }

        _statusTimer = new System.Windows.Forms.Timer();
        _statusTimer.Interval = 9000;
        _statusTimer.Tick += delegate
        {
            _statusTimer.Stop();
            _statusOverride = "";
            _statusKindOverride = -1;
            Invalidate();
        };

        LoadState();
    }

    void LoadState()
    {
        Dictionary<string, string> ini = Program.ReadIni(_iniPath);
        _gameDir = Program.Get(ini, "game_dir", "").Trim();
        _gameReady = Program.IsGame(_gameDir);
        EvaluatePackage();
        LoadOptions(ini);
    }

    void LoadOptions(Dictionary<string, string> ini)
    {
        string iniFrame = Program.Get(ini, "frame_rate", "30").Trim().ToLowerInvariant();
        if (iniFrame != "30" && iniFrame != "40" && iniFrame != "60") iniFrame = "30";
        string envFrame = Program.ReadEffectiveEnv(_root, "LARP_FRAME_RATE", "").Trim().ToLowerInvariant();
        string optionsFrame = Program.ReadOptionsIniValue(_root, "frame_rate", "").Trim().ToLowerInvariant();
        if (envFrame.Length > 0) _frameRate = envFrame;
        else if (optionsFrame.Length > 0) _frameRate = optionsFrame;
        else _frameRate = iniFrame;
        if (_frameRate.Length == 0) _frameRate = "30";
        string optionsBudget = Program.ReadOptionsIniValue(_root, "stream_budget", "").Trim();
        if (Program.ValidBudget(optionsBudget)) _streamBudget = optionsBudget;
        else
        {
            _streamBudget = Program.Get(ini, "stream_budget", "2500").Trim();
            if (!Program.ValidBudget(_streamBudget)) _streamBudget = "2500";
        }
        string controls = Program.ReadEffectiveEnv(_root, "LARP_CONTROLS", "auto").ToLowerInvariant();
        string prompts = Program.ReadEffectiveEnv(_root, "LARP_PROMPTS", "auto").ToLowerInvariant();
        bool ctrlAuto = controls.Length == 0 || controls == "auto";
        bool promptAuto = prompts.Length == 0 || prompts == "auto";
        if (ctrlAuto && promptAuto) _controlsPreset = "auto";
        else if (controls == "pad" && prompts == "xbox") _controlsPreset = "xbox";
        else if (controls == "pad" && prompts == "playstation") _controlsPreset = "playstation";
        else if (controls == "mnk" && (prompts == "keys" || promptAuto)) _controlsPreset = "keyboard";
        else
        {
            _controlsPreset = "custom";
            string c = ctrlAuto ? "Auto controls" : (controls == "pad" ? "Pad" : (controls == "mnk" ? "Keyboard + mouse" : controls));
            string p = promptAuto ? "auto prompts" : (prompts == "playstation" ? "PlayStation prompts" : (prompts == "keys" ? "key prompts" : (prompts == "xbox" ? "Xbox prompts" : prompts)));
            _controlsDetail = c + " \u00b7 " + p;
        }
    }

    string ControlsLabel()
    {
        if (_controlsPreset == "auto") return "Auto (follow device)";
        if (_controlsPreset == "keyboard") return "Keyboard + mouse";
        if (_controlsPreset == "playstation") return "PlayStation pad";
        if (_controlsPreset == "custom") return _controlsDetail;
        return "Xbox pad";
    }

    bool SaveControls()
    {
        Dictionary<string, string> env = new Dictionary<string, string>();
        if (_controlsPreset == "auto")
        {
            env["LARP_CONTROLS"] = "auto";
            env["LARP_PROMPTS"] = "auto";
        }
        else if (_controlsPreset == "keyboard")
        {
            env["LARP_CONTROLS"] = "mnk";
            env["LARP_PROMPTS"] = "keys";
        }
        else if (_controlsPreset == "playstation")
        {
            env["LARP_CONTROLS"] = "pad";
            env["LARP_PROMPTS"] = "playstation";
        }
        else
        {
            env["LARP_CONTROLS"] = "pad";
            env["LARP_PROMPTS"] = "xbox";
        }
        return Program.WriteUserEnv(_root, env);
    }

    void CycleOption(string id)
    {
        if (id == "opt0")
        {
            string[] values = new string[] { "30", "40", "60" };
            int i = Array.IndexOf(values, _frameRate);
            string next = values[(i + 1) % values.Length];
            bool hadOverride = Program.ReadEffectiveEnv(_root, "LARP_FRAME_RATE", "").Trim().Length > 0;
            bool ok = Program.WriteOptionsIniValue(_root, "frame_rate", next);
            if (ok && hadOverride)
            {
                Dictionary<string, string> env = new Dictionary<string, string>();
                env["LARP_FRAME_RATE"] = next;
                ok = Program.WriteUserEnv(_root, env);
            }
            if (ok)
            {
                Program.WriteLauncherIniValue(_root, "frame_rate", next);
                _frameRate = next;
                SetStatus("Saved frame rate: " + _frameRate + " fps (options.ini)", 1);
            }
            else
                ShowNotice("Could not save frame rate", "The launcher could not write options.ini / user.env in this package folder.", true);
        }
        else if (id == "opt1")
        {
            string[] values = new string[] { "2500", "2000" };
            int i = Array.IndexOf(values, _streamBudget);
            string next = values[(i + 1) % values.Length];
            if (Program.WriteOptionsIniValue(_root, "stream_budget", next))
            {
                Program.WriteLauncherIniValue(_root, "stream_budget", next);
                _streamBudget = next;
                SetStatus("Saved stream budget: " + _streamBudget + " MB (options.ini)", 1);
            }
            else
                ShowNotice("Could not save stream budget", "The launcher could not write options.ini in this package folder.", true);
        }
        else if (id == "opt2")
        {
            string[] presets = new string[] { "auto", "xbox", "playstation", "keyboard" };
            int i = Array.IndexOf(presets, _controlsPreset);
            string previous = _controlsPreset;
            string previousDetail = _controlsDetail;
            string next = presets[(i + 1) % presets.Length];
            _controlsPreset = next;
            _controlsDetail = ControlsLabel();
            if (!SaveControls())
            {
                _controlsPreset = previous;
                _controlsDetail = previousDetail;
                ShowNotice("Could not save controls", "The launcher could not write user.env in this package folder.", true);
            }
            else if (_overlay == "options")
                SetStatus("Saved controls: " + ControlsLabel() + " (user.env)", 1);
        }
        Invalidate();
    }

    void EvaluatePackage()
    {
        string larpExe = Path.Combine(_root, @"bin\larp.exe");
        if (!File.Exists(larpExe))
        {
            _packageOk = false;
            _packageError = "bin\\larp.exe is missing.\n\nExtract the whole nacho package again.";
            return;
        }
        if (!File.Exists(Path.Combine(_root, @"bin\fsr\amd_fidelityfx_loader_dx12.dll")) ||
            !File.Exists(Path.Combine(_root, @"bin\D3D12\D3D12Core.dll")))
        {
            _packageOk = false;
            _packageError = "The Agility SDK or FSR files are missing.\n\nExtract the whole nacho package again.";
            return;
        }
        _packageOk = true;
        _packageError = "";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        using (Graphics g = CreateGraphics())
        {
            float dpi = 96f;
            try { dpi = g.DpiX; } catch { }
            _scale = Math.Max(1f, dpi / 96f);
        }
        Rectangle wa = Screen.PrimaryScreen.WorkingArea;
        float fit = Math.Min(wa.Width / LauncherLayout.W, wa.Height / LauncherLayout.H);
        if (_scale > fit) _scale = Math.Max(0.65f, fit);
        ClientSize = new Size((int)Math.Round(LauncherLayout.W * _scale), (int)Math.Round(LauncherLayout.H * _scale));
        Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        StartGpuDetection();
        if (!_autoPrompted)
        {
            _autoPrompted = true;
            if (_packageOk && !_gameReady)
            {
                BeginInvoke((MethodInvoker)delegate { PromptForGameDir(); });
            }
        }
    }

    void StartGpuDetection()
    {
        if (_gpuStarted) return;
        _gpuStarted = true;
        System.Threading.ThreadPool.QueueUserWorkItem(delegate
        {
            string gpu = Program.DetectGpu();
            try
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (IsDisposed) return;
                        _gpuName = gpu;
                        Invalidate();
                    });
                }
                else
                {
                    _gpuName = gpu;
                }
            }
            catch
            {
                _gpuName = gpu;
            }
        });
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        try { _statusTimer.Stop(); _statusTimer.Dispose(); } catch { }
        base.OnFormClosed(e);
    }

    bool CacheWarm()
    {
        try
        {
            string cache = Path.Combine(_root, "cache");
            return Directory.Exists(cache) && Directory.GetFileSystemEntries(cache).Length > 0;
        }
        catch { return false; }
    }

    string TitleFolder()
    {
        return Program.FindTitleFolder(_root, _gameDir);
    }

    ViewState BuildState()
    {
        ViewState s = new ViewState();
        s.Theme = _theme;
        s.Rows.Add(new ProfileRow("GPU / TIER", _gpuName, 0));
        s.Rows.Add(new ProfileRow("CONSOLE / OUTPUT", "Series S \u00b7 1080p \u00b7 borderless", 0));
        s.Rows.Add(new ProfileRow("FRAME RATE / UPSCALER", _frameRate + " fps \u00b7 FSR Balanced", 0));
        s.Rows.Add(new ProfileRow("STREAM BUDGET", _streamBudget + " MB", 0));
        s.Rows.Add(new ProfileRow("CONTROLS / PROMPTS", ControlsLabel(), 0));
        s.Rows.Add(new ProfileRow("FRAME GENERATION", "OFF \u00b7 fixed", 2));
        s.Options.Add(new OptionItem("frame_rate", "FRAME RATE", _frameRate + " fps"));
        s.Options.Add(new OptionItem("stream_budget", "STREAM BUDGET", _streamBudget + " MB"));
        s.Options.Add(new OptionItem("controls", "CONTROLS / PROMPTS", ControlsLabel()));
        s.Quick.Add(new QuickItem("saves", "Saves"));
        s.Quick.Add(new QuickItem("logs", "Open logs"));
        s.Quick.Add(new QuickItem("backup", "Backup"));
        s.Quick.Add(new QuickItem("theme", "Theme: " + _theme.Name));
        s.Quick.Add(new QuickItem("options", "Options"));
        s.Quick.Add(new QuickItem("about", "About"));

        if (!_packageOk)
        {
            s.PlayLabel = "PLAY";
            s.TaglineSuffix = "package incomplete";
            string first = _packageError.Split('\n')[0];
            s.StatusLeft = "PACKAGE INCOMPLETE \u00b7 " + first;
            s.StatusKind = 2;
        }
        else if (!_gameReady)
        {
            s.PlayLabel = "SELECT GAME FOLDER";
            s.TaglineSuffix = "choose game folder";
            s.StatusLeft = "SETUP NEEDED \u00b7 select the folder containing game_scarlett_master.exe";
            s.StatusKind = 0;
        }
        else
        {
            s.PlayLabel = "PLAY";
            s.TaglineSuffix = "ready to play";
            string folder = TitleFolder();
            string rel = folder.Length > 0 ? ("data\\" + folder) : "data";
            string cache = CacheWarm() ? "cache warm" : "cache not built yet";
            s.StatusLeft = "READY \u00b7 saves in " + rel + " \u00b7 " + cache;
            s.StatusKind = 1;
        }

        if (!string.IsNullOrEmpty(_statusOverride))
        {
            s.StatusLeft = _statusOverride;
            s.StatusKind = _statusKindOverride >= 0 ? _statusKindOverride : 0;
        }
        s.Overlay = _overlay;
        s.NoticeTitle = _noticeTitle;
        s.NoticeBody = _noticeBody;
        s.NoticeError = _noticeError;
        s.HoverId = _hover;
        s.PressedId = _pressed;
        return s;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.ResetTransform();
        g.ScaleTransform(_scale, _scale);
        LauncherRenderer.Render(g, BuildState());
    }

    void SetStatus(string text, int kind)
    {
        _statusOverride = text;
        _statusKindOverride = kind;
        _statusTimer.Stop();
        _statusTimer.Start();
        Invalidate();
    }

    void ShowNotice(string title, string body, bool error)
    {
        _overlay = "notice";
        _noticeTitle = title;
        _noticeBody = body;
        _noticeError = error;
        _hover = "";
        _pressed = "";
        Invalidate();
    }

    void CloseOverlay()
    {
        _overlay = "none";
        _hover = "";
        _pressed = "";
        Invalidate();
    }

    string HitTest(float x, float y)
    {
        PointF p = new PointF(x, y);
        if (LauncherLayout.Close.Contains(p)) return "title-close";
        if (LauncherLayout.Minimize.Contains(p)) return "title-min";
        if (_overlay == "about")
            return LauncherLayout.OverlayBack.Contains(p) ? "overlay-ok" : "";
        if (_overlay == "options")
        {
            if (LauncherLayout.OverlayBack.Contains(p)) return "overlay-ok";
            for (int i = 0; i < 3; i++)
                if (LauncherLayout.Option(i).Contains(p)) return "opt" + i;
            return "";
        }
        if (_overlay == "notice")
            return LauncherLayout.NoticeOk.Contains(p) ? "overlay-ok" : "";
        if (LauncherLayout.Play.Contains(p)) return "play";
        // Keep in sync with the six quick actions in BuildState().
        for (int i = 0; i < 6; i++)
            if (LauncherLayout.Quick(i).Contains(p)) return "q" + i;
        return "";
    }

    string QuickId(string hit)
    {
        if (hit == "q0") return "saves";
        if (hit == "q1") return "logs";
        if (hit == "q2") return "backup";
        if (hit == "q3") return "theme";
        if (hit == "q4") return "options";
        if (hit == "q5") return "about";
        return "";
    }

    string LogicalHit(string hit)
    {
        string q = QuickId(hit);
        return q.Length > 0 ? q : hit;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool dragging = _dragging && Capture;
        if (dragging && e.Button == MouseButtons.Left)
        {
            Point cp = Cursor.Position;
            Location = new Point(cp.X - _dragOffset.X, cp.Y - _dragOffset.Y);
            return;
        }
        string h = LogicalHit(HitTest(e.X / _scale, e.Y / _scale));
        if (h != _hover)
        {
            _hover = h;
            Cursor = h.Length > 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!_dragging && _hover.Length > 0)
        {
            _hover = "";
            Invalidate();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        // A lost mouse-up (for example Alt-Tab mid-drag) must not leave a drag armed.
        if (_dragging) { _dragging = false; Capture = false; }
        float lx = e.X / _scale, ly = e.Y / _scale;
        string hit = HitTest(lx, ly);
        if (hit.Length == 0 || (hit != "title-close" && hit != "title-min" && ly < LauncherLayout.TitleH))
        {
            // Drag by the title bar (outside its two buttons).
            if (ly < LauncherLayout.TitleH)
            {
                _dragging = true;
                _dragOffset = new Point(Cursor.Position.X - Location.X, Cursor.Position.Y - Location.Y);
                Capture = true;
            }
            return;
        }
        _pressed = LogicalHit(hit);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        if (_dragging)
        {
            _dragging = false;
            Capture = false;
            return;
        }
        if (_pressed.Length == 0) return;
        string was = _pressed;
        string now = LogicalHit(HitTest(e.X / _scale, e.Y / _scale));
        _pressed = "";
        Invalidate();
        if (was == now) Activate(was);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
        {
            if (_overlay != "none") CloseOverlay(); else Close();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
        {
            if (_overlay != "none") CloseOverlay(); else OnPlay();
            e.Handled = true;
        }
    }

    void Activate(string id)
    {
        if (id == "title-close") { Close(); return; }
        if (id == "title-min") { WindowState = FormWindowState.Minimized; _pressed = ""; _hover = ""; Invalidate(); return; }
        if (id == "overlay-ok") { CloseOverlay(); return; }
        if (_overlay == "options" && id.StartsWith("opt")) { CycleOption(id); return; }
        if (_overlay != "none") return;
        if (id == "play") OnPlay();
        else if (id == "saves") OpenSaves();
        else if (id == "logs") OpenLogs();
        else if (id == "backup") DoBackup();
        else if (id == "theme") CycleTheme();
        else if (id == "options")
        {
            _overlay = "options";
            _hover = "";
            _pressed = "";
            Invalidate();
        }
        else if (id == "about")
        {
            _overlay = "about";
            _hover = "";
            _pressed = "";
            Invalidate();
        }
    }

    bool PromptForGameDir()
    {
        using (FolderBrowserDialog dlg = new FolderBrowserDialog())
        {
            dlg.Description = "Select the folder that contains game_scarlett_master.exe (your GTA VI game folder, not the nacho folder).";
            dlg.ShowNewFolderButton = false;
            if (dlg.ShowDialog(this) != DialogResult.OK) return false;
            string dir = dlg.SelectedPath;
            if (!Program.IsGame(dir))
            {
                ShowNotice("Invalid game folder", "That folder does not contain game_scarlett_master.exe.\n\nPick the folder that holds the game, not the nacho folder.", true);
                return false;
            }
            _gameDir = dir;
            _gameReady = true;
            _statusOverride = "";
            _statusKindOverride = -1;
            Invalidate();
            return true;
        }
    }

    void OnPlay()
    {
        if (!_packageOk)
        {
            ShowNotice("Package incomplete", _packageError, true);
            return;
        }
        if (!Program.IsGame(_gameDir))
        {
            if (!PromptForGameDir()) return;
        }
        string error;
        if (!Program.TryLaunch(_root, _gameDir.TrimEnd('\\'), out error))
        {
            ShowNotice("Could not start the game", error, true);
            return;
        }
        Close();
    }

    void OpenFolder(string path, string what)
    {
        try
        {
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo("explorer.exe", "\"" + path + "\"") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            SetStatus("Could not open " + what + ": " + ex.Message, 2);
        }
    }

    void OpenSaves()
    {
        string folder = TitleFolder();
        string path = folder.Length > 0 ? Path.Combine(_root, "data", folder, "saves") : Path.Combine(_root, "data");
        if (!Directory.Exists(path) && folder.Length > 0)
            path = Path.Combine(_root, "data");
        OpenFolder(path, "saves folder");
    }

    void OpenLogs()
    {
        OpenFolder(Path.Combine(_root, "logs"), "logs folder");
    }

    void CycleTheme()
    {
        _theme = NachoTheme.Next(_theme.Id);
        _statusOverride = "";
        _statusKindOverride = -1;
        if (!Program.WriteTheme(_root, _theme.Id))
        {
            Invalidate();
            ShowNotice("Could not save theme",
                "The launcher could not write nacho-theme.ini beside Play Nacho Launcher.exe.\n\nThe theme is active for this window only. Move the package to a writable folder to keep it.", true);
            return;
        }
        SetStatus("Theme saved: " + _theme.Name + " (nacho-theme.ini)", 0);
    }

    void DoBackup()
    {
        try
        {
            string folder = TitleFolder();
            if (folder.Length == 0)
            {
                SetStatus("Nothing to back up yet (no saves found)", 0);
                return;
            }
            string src = Path.Combine(_root, "data", folder);
            string saves = Path.Combine(src, "saves");
            string storage = Path.Combine(src, "storage");
            if (!Directory.Exists(saves) && !Directory.Exists(storage))
            {
                SetStatus("Nothing to back up yet (no saves found)", 0);
                return;
            }
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
            string rel = Path.Combine("backups", "nacho-backup-" + stamp);
            string destRoot = Path.Combine(_root, rel);
            string destData = Path.Combine(destRoot, "data", folder);
            if (Directory.Exists(saves)) Program.CopyDirectory(saves, Path.Combine(destData, "saves"));
            if (Directory.Exists(storage)) Program.CopyDirectory(storage, Path.Combine(destData, "storage"));
            string settings = Path.Combine(src, "settings.ini");
            if (File.Exists(settings))
            {
                Directory.CreateDirectory(destData);
                File.Copy(settings, Path.Combine(destData, "settings.ini"), true);
            }
            File.WriteAllText(Path.Combine(destRoot, "nacho-backup.txt"),
                "Play Nacho Launcher v3 backup\r\nCreated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) +
                "\r\nSource: data\\" + folder + "\r\nCopied: saves, storage, settings.ini (if present)\r\n", new UTF8Encoding(false));
            SetStatus("BACKUP CREATED \u00b7 " + rel, 1);
        }
        catch (Exception ex)
        {
            ShowNotice("Backup failed", "Close the game before making a backup, then try again.\n\n" + ex.Message, true);
        }
    }
}

internal static class Program
{
    internal const string GameExe = "game_scarlett_master.exe";

    static readonly string[] ControlOptions =
    {
        "profile", "enabled", "sensitivity", "invert_y", "wheel_invert",
        "vehicle_auto_center", "keyboard_driving", "walk_scale", "ads_sensitivity",
        "lmb_melee", "stick_drag_range", "flight_mouse"
    };

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if (args != null && args.Length > 0 && args[0] == "--preview")
        {
            string outDir = args.Length > 1 ? args[1] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preview");
            RenderPreviews(outDir);
            return;
        }
        if (args != null && args.Length > 0 && args[0] == "--self-test")
        {
            Environment.ExitCode = SelfTest();
            return;
        }
        try
        {
            string root = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            using (LauncherForm form = new LauncherForm(root))
                Application.Run(form);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Play Nacho Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---- themes (stored beside the launcher in nacho-theme.ini, never in launcher.ini) ----

    internal static string ReadTheme(string root)
    {
        try
        {
            string path = Path.Combine(root, "nacho-theme.ini");
            if (!File.Exists(path)) return "medianoche";
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF').Trim();
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                if (line.Substring(0, eq).Trim().Equals("theme", StringComparison.OrdinalIgnoreCase))
                {
                    string value = line.Substring(eq + 1).Trim().ToLowerInvariant();
                    if (value == "sol" || value == "comal" || value == "clasico" || value == "medianoche") return value;
                }
            }
        }
        catch { }
        return "medianoche";
    }

    internal static bool WriteTheme(string root, string id)
    {
        try
        {
            File.WriteAllText(Path.Combine(root, "nacho-theme.ini"), "theme = " + id + "\r\n", new UTF8Encoding(false));
            return true;
        }
        catch
        {
            return false;
        }
    }

    // ---- launch contract (kept identical to the original Tiny Nacho launcher) ----

    internal static string ReadOptionsIniValue(string root, string key, string fallback)
    {
        try
        {
            string path = Path.Combine(root, "options.ini");
            if (!File.Exists(path)) return fallback;
            string result = fallback;
            bool found = false;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF');
                int comment = line.IndexOfAny(new char[] { ';', '#' });
                if (comment >= 0) line = line.Substring(0, comment);
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                if (!line.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                result = line.Substring(eq + 1).Trim().ToLowerInvariant();
                found = true;
            }
            return found ? result : fallback;
        }
        catch { return fallback; }
    }

    internal static bool WriteOptionsIniValue(string root, string key, string value)
    {
        try
        {
            string path = Path.Combine(root, "options.ini");
            List<string> input = File.Exists(path) ? new List<string>(File.ReadAllLines(path)) : new List<string>();
            List<string> output = new List<string>();
            bool replaced = false;
            foreach (string raw in input)
            {
                string line = raw.TrimStart('\uFEFF');
                int comment = line.IndexOfAny(new char[] { ';', '#' });
                if (comment >= 0) line = line.Substring(0, comment);
                int eq = line.IndexOf('=');
                string k = eq > 0 ? line.Substring(0, eq).Trim() : "";
                if (k.Equals(key, StringComparison.OrdinalIgnoreCase))
                {
                    if (!replaced) { output.Add(key + " = " + value); replaced = true; }
                    continue;
                }
                output.Add(raw);
            }
            if (!replaced) output.Add(key + " = " + value);
            File.WriteAllText(path, string.Join("\r\n", output.ToArray()) + "\r\n", new UTF8Encoding(false));
            return true;
        }
        catch { return false; }
    }

    internal static bool RemoveUserEnvKey(string root, string key)
    {
        try
        {
            string path = Path.Combine(root, "user.env");
            if (!File.Exists(path)) return true;
            List<string> output = new List<string>();
            bool removed = false;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF').Trim();
                int eq = line.IndexOf('=');
                bool entry = line.Length > 0 && !line.StartsWith("#") && !line.StartsWith(";") && eq > 0;
                string k = entry ? line.Substring(0, eq).Trim() : "";
                if (entry && k.Equals(key, StringComparison.OrdinalIgnoreCase)) { removed = true; continue; }
                output.Add(raw);
            }
            if (removed)
                File.WriteAllText(path, output.Count > 0 ? string.Join("\r\n", output.ToArray()) + "\r\n" : "", new UTF8Encoding(false));
            return true;
        }
        catch { return false; }
    }

    internal static bool ValidBudget(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        int n;
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out n) && n >= 512 && n <= 65536;
    }

    internal static string ReadEffectiveEnv(string root, string key, string launchDefault)
    {
        string value = launchDefault;
        try
        {
            string path = Path.Combine(root, "user.env");
            if (!File.Exists(path)) return value;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF').Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                if (!line.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                string v = line.Substring(eq + 1).Trim();
                if (v.Length >= 2 && ((v[0] == '"' && v[v.Length - 1] == '"') || (v[0] == '\'' && v[v.Length - 1] == '\'')))
                    v = v.Substring(1, v.Length - 2);
                value = v;
            }
        }
        catch { }
        return value;
    }

    internal static bool WriteUserEnv(string root, Dictionary<string, string> values)
    {
        try
        {
            string path = Path.Combine(root, "user.env");
            bool exists = File.Exists(path);
            List<string> lines = exists ? new List<string>(File.ReadAllLines(path)) : new List<string>();
            foreach (KeyValuePair<string, string> kv in values)
            {
                bool replaced = false;
                List<string> output = new List<string>();
                foreach (string raw in lines)
                {
                    string line = raw.TrimStart('\uFEFF').Trim();
                    int eq = line.IndexOf('=');
                    bool entry = line.Length > 0 && !line.StartsWith("#") && !line.StartsWith(";") && eq > 0;
                    string k = entry ? line.Substring(0, eq).Trim() : "";
                    if (entry && k.Equals(kv.Key, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!replaced) { output.Add(kv.Key + "=" + kv.Value); replaced = true; }
                        continue;
                    }
                    output.Add(raw);
                }
                if (!replaced) output.Add(kv.Key + "=" + kv.Value);
                lines = output;
            }
            if (!exists && lines.Count > 0)
                lines.Insert(0, "# Saved by Play Nacho Launcher. NAME=value overrides for larp.exe run.");
            File.WriteAllText(path, lines.Count > 0 ? string.Join("\r\n", lines.ToArray()) + "\r\n" : "", new UTF8Encoding(false));
            return true;
        }
        catch { return false; }
    }

    internal static bool WriteLauncherIniValue(string root, string key, string value)
    {
        try
        {
            string path = Path.Combine(root, "launcher.ini");
            List<KeyValuePair<string, string>> v = new List<KeyValuePair<string, string>>();
            v.Add(new KeyValuePair<string, string>(key, value));
            SetIniValues(path, v, null);
            return true;
        }
        catch { return false; }
    }

    internal static int GpuScore(string name, string pnp, string compat, uint resolution, long adapterRam)
    {
        string lower = (name ?? "").ToLowerInvariant();
        int score = 0;
        if ((pnp ?? "").StartsWith("PCI\\VEN_", StringComparison.OrdinalIgnoreCase)) score += 2;
        if ((pnp ?? "").StartsWith("PCI\\VEN_1002", StringComparison.OrdinalIgnoreCase) ||
            (pnp ?? "").StartsWith("PCI\\VEN_10DE", StringComparison.OrdinalIgnoreCase) ||
            (pnp ?? "").StartsWith("PCI\\VEN_8086", StringComparison.OrdinalIgnoreCase)) score += 1;
        bool integrated = lower.Contains("uhd graphics") || lower.Contains("hd graphics") ||
            lower.Contains("iris") || lower.Contains("radeon(tm) graphics") ||
            lower.Contains("radeon graphics") || (lower.Contains("vega") && !lower.Contains("rx vega") &&
            !lower.Contains("vega 56") && !lower.Contains("vega 64")) ||
            lower.Contains("780m") || lower.Contains("760m") || lower.Contains("680m") ||
            lower.Contains("arc(tm) graphics") || lower.Contains("arc graphics");
        bool discrete = lower.Contains("geforce") || lower.Contains("rtx") || lower.Contains("gtx") ||
            lower.Contains("radeon rx") || lower.Contains("radeon pro") ||
            lower.Contains("arc a") || lower.Contains("arc b") ||
            lower.Contains("arc(tm) a") || lower.Contains("arc(tm) b") ||
            lower.Contains("arc pro") || lower.Contains("arc(tm) pro") || lower.Contains("quadro");
        if (discrete) score += 4;
        if (integrated) score -= 4;
        if (adapterRam > (2L << 30)) score += 1;
        if (resolution > 0) score += 1;
        string c = compat ?? "";
        if (c.IndexOf("Advanced Micro Devices", StringComparison.OrdinalIgnoreCase) >= 0 ||
            c.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 ||
            c.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 ||
            c.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0)
            score += 1;
        return score;
    }

    static string CACHED_GPU = "";

    internal static string DetectGpu()
    {
        if (!string.IsNullOrEmpty(CACHED_GPU)) return CACHED_GPU;
        string detected = "GPU not detected";
        try
        {
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                "SELECT Name, AdapterCompatibility, CurrentHorizontalResolution, AdapterRAM, PNPDeviceID FROM Win32_VideoController"))
            using (ManagementObjectCollection results = searcher.Get())
            {
                string fallback = "";
                string best = "";
                int bestScore = -1;
                foreach (ManagementObject mo in results)
                {
                    using (mo)
                    {
                        string name = Convert.ToString(mo["Name"] ?? "").Trim();
                        if (name.Length == 0) continue;
                        string lower = name.ToLowerInvariant();
                        if (lower.Contains("microsoft basic") || lower.Contains("remote display") ||
                            lower.Contains("indirect display") || lower.Contains("virtual") ||
                            lower.Contains("parsec") || lower.Contains("meta virtual"))
                            continue;
                        if (fallback.Length == 0) fallback = name;
                        string pnp = Convert.ToString(mo["PNPDeviceID"] ?? "");
                        string compat = Convert.ToString(mo["AdapterCompatibility"] ?? "");
                        uint resolution = 0;
                        try
                        {
                            object res = mo["CurrentHorizontalResolution"];
                            if (res != null) resolution = Convert.ToUInt32(res);
                        }
                        catch { }
                        long ram = 0;
                        try
                        {
                            object ramObj = mo["AdapterRAM"];
                            if (ramObj != null) ram = Convert.ToInt64(ramObj);
                        }
                        catch { }
                        int score = GpuScore(name, pnp, compat, resolution, ram);
                        if (score > bestScore) { bestScore = score; best = name; }
                    }
                }
                if (best.Length > 0) detected = best;
                else if (fallback.Length > 0) detected = fallback;
            }
        }
        catch { }
        CACHED_GPU = detected;
        return detected;
    }

    internal static int SelfTest()
    {
        string dir = Path.Combine(Path.GetTempPath(), "nacho-v3-launcher-selftest-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dir);
            if (ReadEffectiveEnv(dir, "LARP_FRAME_RATE", "30") != "30") return 1;
            Dictionary<string, string> env = new Dictionary<string, string>();
            env["LARP_FRAME_RATE"] = "60";
            env["LARP_CONTROLS"] = "auto";
            env["LARP_PROMPTS"] = "auto";
            if (!WriteUserEnv(dir, env)) return 2;
            string user = File.ReadAllText(Path.Combine(dir, "user.env"));
            if (!user.Contains("# Saved by Play Nacho Launcher")) return 3;
            if (ReadEffectiveEnv(dir, "LARP_FRAME_RATE", "30") != "60") return 4;
            if (ReadEffectiveEnv(dir, "LARP_CONTROLS", "pad") != "auto") return 5;
            File.WriteAllText(Path.Combine(dir, "user.env"),
                "# keep\r\nLARP_CONTROLS=pad\r\nLARP_PROMPTS=auto\r\nLARP_PROMPTS='playstation'\r\n",
                new UTF8Encoding(true));
            if (ReadEffectiveEnv(dir, "LARP_PROMPTS", "xbox") != "playstation") return 6;
            env["LARP_CONTROLS"] = "mnk";
            env["LARP_PROMPTS"] = "keys";
            if (!WriteUserEnv(dir, env)) return 7;
            user = File.ReadAllText(Path.Combine(dir, "user.env"));
            if (!user.Contains("# keep") || !user.Contains("LARP_CONTROLS=mnk") || !user.Contains("LARP_PROMPTS=keys")) return 8;
            if (user.Split(new string[] { "LARP_PROMPTS=" }, StringSplitOptions.None).Length != 2) return 9;
            File.WriteAllText(Path.Combine(dir, "user.env"), "LARP_CONTROLS=\"pad\"\r\nLARP_PROMPTS=\r\n", new UTF8Encoding(false));
            if (ReadEffectiveEnv(dir, "LARP_CONTROLS", "auto") != "pad") return 10;
            if (ReadEffectiveEnv(dir, "LARP_PROMPTS", "xbox") != "") return 11;
            if (!WriteLauncherIniValue(dir, "stream_budget", "3000")) return 12;
            if (Get(ReadIni(Path.Combine(dir, "launcher.ini")), "stream_budget", "") != "3000") return 13;
            if (!ValidBudget("2500") || ValidBudget("abc") || ValidBudget("0")) return 14;
            if (!WriteOptionsIniValue(dir, "frame_rate", "60")) return 15;
            if (ReadOptionsIniValue(dir, "frame_rate", "30") != "60") return 16;
            if (!WriteOptionsIniValue(dir, "stream_budget", "2000")) return 17;
            if (ReadOptionsIniValue(dir, "stream_budget", "2500") != "2000") return 18;
            File.WriteAllText(Path.Combine(dir, "user.env"), "# keep\r\nLARP_FRAME_RATE=45\r\nLARP_OTHER=1\r\n", new UTF8Encoding(false));
            if (!RemoveUserEnvKey(dir, "LARP_FRAME_RATE")) return 19;
            if (ReadEffectiveEnv(dir, "LARP_FRAME_RATE", "30") != "30") return 20;
            if (!File.ReadAllText(Path.Combine(dir, "user.env")).Contains("LARP_OTHER=1")) return 21;
            int igpu = GpuScore("AMD Radeon(TM) Graphics", "PCI\\VEN_1002&DEV_164E", "Advanced Micro Devices, Inc.", 1920, 536870912);
            int dgpu = GpuScore("AMD Radeon RX 5600 XT", "PCI\\VEN_1002&DEV_731F", "Advanced Micro Devices, Inc.", 0, 4293918720);
            if (dgpu <= igpu) return 22;
            return 0;
        }
        catch { return 99; }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }

    internal static bool TryLaunch(string root, string gameDir, out string error)
    {
        error = "";
        try
        {
            string larpExe = Path.Combine(root, @"bin\larp.exe");
            if (!File.Exists(larpExe))
            {
                error = "bin\\larp.exe is missing.\n\nExtract the whole nacho package again.";
                return false;
            }
            if (!File.Exists(Path.Combine(root, @"bin\fsr\amd_fidelityfx_loader_dx12.dll")) ||
                !File.Exists(Path.Combine(root, @"bin\D3D12\D3D12Core.dll")))
            {
                error = "The Agility SDK or FSR files are missing.\n\nExtract the whole nacho package again.";
                return false;
            }

            string iniPath = Path.Combine(root, "launcher.ini");
            Dictionary<string, string> existing = ReadIni(iniPath);
            // First run writes the profile defaults; later launches keep what F10/launcher saved.
            // Only frame generation stays forced off.
            string uiLanguage = Get(existing, "ui_language", "");
            string earlyBudget = Get(existing, "stream_budget", "").Trim();
            if (!ValidBudget(earlyBudget)) earlyBudget = "";
            if (!File.Exists(iniPath)) WriteLauncherIni(iniPath, gameDir, uiLanguage);
            else if (Get(existing, "game_dir", "").Trim().Length == 0)
            {
                // launcher.ini was created early by the Options overlay; fill the
                // default profile and keep the saved stream budget.
                WriteLauncherIni(iniPath, gameDir, uiLanguage);
                if (earlyBudget.Length > 0)
                {
                    List<KeyValuePair<string, string>> budget = new List<KeyValuePair<string, string>>();
                    budget.Add(new KeyValuePair<string, string>("stream_budget", earlyBudget));
                    SetIniValues(iniPath, budget, null);
                }
            }
            else UpdateLauncherIni(iniPath, gameDir);
            string optionsFrame = ReadOptionsIniValue(root, "frame_rate", "").Trim().ToLowerInvariant();
            string optionsBudget = ReadOptionsIniValue(root, "stream_budget", "").Trim();
            string streamBudget = ValidBudget(optionsBudget) ? optionsBudget : (earlyBudget.Length > 0 ? earlyBudget : "2500");

            for (int i = 0; i < 3; i++)
            {
                string d = Path.Combine(root, i == 0 ? "data" : (i == 1 ? "cache" : "logs"));
                Directory.CreateDirectory(d);
            }
            ApplyKeyboard(root);

            string titleId = TitleId(gameDir);
            if (titleId != null)
            {
                string data = Path.Combine(root, @"data\" + titleId);
                EnsureGameSettings(data);
            }

            CreateShortcut(root);

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = Environment.GetEnvironmentVariable("ComSpec");
            if (string.IsNullOrEmpty(psi.FileName))
                psi.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            psi.WorkingDirectory = root;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.WindowStyle = ProcessWindowStyle.Hidden;

            // Only this launcher's own LARP_* variables are passed on.
            List<string> inherited = new List<string>();
            foreach (string key in psi.EnvironmentVariables.Keys) inherited.Add(key);
            foreach (string key in inherited)
            {
                if (key.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase))
                    psi.EnvironmentVariables.Remove(key);
            }

            psi.EnvironmentVariables["LARP_GAME_DIR"] = gameDir;
            psi.EnvironmentVariables["LARP_SKIP_INTRO"] = "0";
            psi.EnvironmentVariables["LARP_DATA_DIR"] = Path.Combine(root, "data");
            psi.EnvironmentVariables["LARP_CACHE_DIR"] = Path.Combine(root, "cache");
            psi.EnvironmentVariables["LARP_FSR_PATH"] = Path.Combine(root, @"bin\fsr");
            psi.EnvironmentVariables["LARP_FSR_VERSION"] = "3";
            psi.EnvironmentVariables["LARP_MNK"] = "0";
            psi.EnvironmentVariables["LARP_CONTROLS_INI"] = Path.Combine(root, "controls.ini");
            psi.EnvironmentVariables["LARP_PIPELINE_HOLD"] = "all";
            psi.EnvironmentVariables["LARP_PIPELINE_BACKGROUND_THREADS"] = "2";
            if (Environment.ProcessorCount >= 5 && Environment.ProcessorCount <= 8)
                psi.EnvironmentVariables["LARP_DSTORAGE_WORKERS"] = "4";
            psi.EnvironmentVariables["LARP_MESH_REUSE_ARGS"] = "1";
            psi.EnvironmentVariables["LARP_MESH_SKIP_BINDS"] = "1";
            psi.EnvironmentVariables["LARP_MESH_DEFER_PIPELINE"] = "1";
            // 1.0.8's play-rx5700xt.cmd sets this; without it records draws that read
            // barycentrics keep the extra geometry stage (documented ~0.7 ms less).
            psi.EnvironmentVariables["LARP_RECORDS_CORNER_WEIGHTS"] = "1";
            psi.EnvironmentVariables["LARP_AMBIENT_DAYLIGHT"] = "1";
            psi.EnvironmentVariables["LARP_AMBIENT_ROOMS"] = "1";
            psi.EnvironmentVariables["LARP_SUBRENDER_WORKERS"] = "5";
            psi.EnvironmentVariables["LARP_FRAME_GENERATION"] = "off";

            // Low-tier defaults (v3.2): texture detail FULL; view distance (draw scale) 50%;
            // traffic & crowd density 65% (next choice up from 50%) - low-tier GPUs (6-8 GB) pair with low-tier CPUs.
            // user.env still overrides these.
            psi.EnvironmentVariables["LARP_TEXTURE_DETAIL"] = "full";
            psi.EnvironmentVariables["LARP_DRAW_SCALE"] = "50%";
            psi.EnvironmentVariables["LARP_TRAFFIC_DENSITY"] = "65%";
            psi.EnvironmentVariables["LARP_CROWD_DENSITY"] = "65%";
            if (titleId == null)
            {
                // No MicrosoftGame.config title id: the engine takes the choices as variables.
                psi.EnvironmentVariables["LARP_DISPLAY_MODE"] = "borderless";
                psi.EnvironmentVariables["LARP_UPSCALER"] = "fsr";
                psi.EnvironmentVariables["LARP_UPSCALER_SCALE"] = "0.58";
                string frameRate = (optionsFrame == "30" || optionsFrame == "40" || optionsFrame == "60") ? optionsFrame : "30";
                psi.EnvironmentVariables["LARP_FRAME_RATE"] = frameRate;
                psi.EnvironmentVariables["LARP_SHARPENING"] = "0.6";
                psi.EnvironmentVariables["LARP_FIRST_PERSON"] = "off";
                psi.EnvironmentVariables["LARP_PROMPTS"] = "auto";
                psi.EnvironmentVariables["LARP_CONTROLS"] = "auto";
                psi.EnvironmentVariables["LARP_DS_TRIGGERS"] = "0";
                psi.EnvironmentVariables["LARP_PERF_OVERLAY"] = "0";
            }
            else if (optionsFrame == "30" || optionsFrame == "40" || optionsFrame == "60")
            {
                psi.EnvironmentVariables["LARP_FRAME_RATE"] = optionsFrame;
            }

            // Optional overrides for troubleshooting: LARP_* lines in user.env.
            // Frame generation is locked off regardless of user.env.
            ApplyUserEnv(psi, root);
            psi.EnvironmentVariables["LARP_FRAME_GENERATION"] = "off";
            // Additive branding variable: the theme picked in nacho-theme.ini.
            // Engines without Nacho overlay themes ignore it.
            psi.EnvironmentVariables["LARP_NACHO_THEME"] = ReadTheme(root);

            string gameExe = Path.Combine(gameDir, GameExe);
            // `-- -skipToIIS` is the title's own intro-video skip argument (the
            // native launcher passes it too); the engine hands title args after
            // `--` to the title's argv.
            string args = "run \"" + gameExe + "\" --execute --console series-s --stream-budget " + streamBudget + " -- -skipToIIS";
            psi.Arguments = "/d /s /c \"\"bin\\larp.exe\" " + args +
                            " >logs\\play-out.log 2>logs\\play.log\"";
            Process.Start(psi);
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    static void ApplyUserEnv(ProcessStartInfo psi, string root)
    {
        string path = Path.Combine(root, "user.env");
        if (!File.Exists(path)) return;
        try
        {
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF').Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim().ToUpperInvariant();
                string val = line.Substring(eq + 1).Trim();
                if (val.Length == 0) continue;
                if (!key.StartsWith("LARP_") || key.Length <= 5) continue;
                if (key.Equals("LARP_FRAME_GENERATION", StringComparison.OrdinalIgnoreCase)) continue;
                bool ok = true;
                for (int i = 5; i < key.Length; i++)
                {
                    char c = key[i];
                    if (!(c == '_' || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9'))) { ok = false; break; }
                }
                if (ok) psi.EnvironmentVariables[key] = val;
            }
        }
        catch { }
    }

    internal static bool IsGame(string dir)
    {
        if (string.IsNullOrWhiteSpace(dir)) return false;
        try
        {
            FileInfo f = new FileInfo(Path.Combine(dir, GameExe));
            return f.Exists && f.Length >= (1L << 20);
        }
        catch { return false; }
    }

    internal static Dictionary<string, string> ReadIni(string path)
    {
        Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            if (!File.Exists(path)) return d;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.TrimStart('\uFEFF');
                int eq = line.IndexOf('=');
                if (eq < 0) continue;
                string k = line.Substring(0, eq).Trim();
                if (k.Length == 0) continue;
                d[k] = line.Substring(eq + 1).Trim();
            }
        }
        catch { }
        return d;
    }

    internal static string Get(Dictionary<string, string> d, string key, string fallback)
    {
        string v;
        return d.TryGetValue(key, out v) ? v : fallback;
    }

    static void WriteLauncherIni(string path, string gameDir, string uiLanguage)
    {
        List<KeyValuePair<string, string>> v = new List<KeyValuePair<string, string>>();
        Action<string, string> add = delegate(string k, string x) { v.Add(new KeyValuePair<string, string>(k, x)); };
        add("ui_language", uiLanguage);
        add("game_dir", gameDir);
        add("console", "series-s");
        add("language", "auto");
        add("skip_intro", "off");
        add("window_mode", "borderless");
        add("resolution", "default");
        add("screen_size", "on");
        add("frame_rate", "30");
        add("hdr", "off");
        add("exposure", "0");
        add("upscaler", "fsr balanced");
        add("fsr_version", "3.1");
        add("dlss_model", "e");
        add("sharpening", "0.6");
        add("frame_generation", "off");
        add("texture_detail", "1 level down");
        add("stream_budget", "2500");
        add("input", "auto");
        add("keyboard", "classic");
        add("darner_mouse", "off");
        add("mouse_sens", "1.0");
        add("invert_y", "off");
        add("prompts", "auto");
        add("ds_triggers", "off");
        add("first_person", "off");
        add("perf_panel", "off");
        add("audio_lock", "auto");
        add("metrics", "off");
        add("pipelines_all", "on");
        add("pipeline_wait", "off");
        add("mesh_batch", "32");
        add("cpu_reuse", "on");
        add("mesh_defer", "on");
        add("interior_light", "on");
        add("cpu_workers", "5");
        add("world_lod", "0.5");
        add("extra", "");
        add("close_on_play", "on");
        add("last_tab", "game");
        add("nv_heap", "ask");
        add("nv_heap_crash", "0");
        add("update_check", "on");
        add("saves_import", "ask");
        add("crash_seen", "0");
        SetIniValues(path, v, null);
    }

    static void UpdateLauncherIni(string path, string gameDir)
    {
        Dictionary<string, string> cur = ReadIni(path);
        List<KeyValuePair<string, string>> v = new List<KeyValuePair<string, string>>();
        v.Add(new KeyValuePair<string, string>("ui_language", Get(cur, "ui_language", "")));
        v.Add(new KeyValuePair<string, string>("game_dir", gameDir));
        v.Add(new KeyValuePair<string, string>("frame_generation", "off"));
        SetIniValues(path, v, new string[] { "frame_generator" });
    }

    static void EnsureGameSettings(string dataDir)
    {
        Directory.CreateDirectory(dataDir);
        string settingsPath = Path.Combine(dataDir, "settings.ini");
        if (!File.Exists(settingsPath))
        {
            List<KeyValuePair<string, string>> file = new List<KeyValuePair<string, string>>();
            Action<string, string> a = delegate(string k, string x) { file.Add(new KeyValuePair<string, string>(k, x)); };
            a("language", "default");
            a("resolution", "default");
            a("frame_rate", "30");
            a("upscaler", "fsr");
            a("upscaler_mode", "balanced");
            a("upscaler_sharpening", "0.6");
            a("frame_generation", "off");
            a("exposure", "default");
            a("grass_lod", "0.5");
            a("lod_scale", "0.25");
            a("tex_lod_scale_global", "0.5");
            a("tex_lod_scale_mat_high", "0.5");
            a("tex_lod_scale_mat_med", "0.5");
            a("tex_lod_scale_mat_low", "0.5");
            a("tex_lod_scale_buildings", "0.5");
            a("tex_lod_scale_objects", "0.5");
            a("tex_lod_scale_hd", "0.5");
            a("tex_lod_scale_orphan_hd", "0.5");
            a("tex_lod_scale_lod", "0.5");
            a("texture_detail", "full");
            a("first_person", "off");
            a("darner_mouse", "off");
            a("borderless", "on");
            SetIniValues(settingsPath, file, new string[] { "frame_generator" });
        }
        else
        {
            // Keep the player's F10 choices; only frame generation stays forced off.
            List<KeyValuePair<string, string>> only = new List<KeyValuePair<string, string>>();
            only.Add(new KeyValuePair<string, string>("frame_generation", "off"));
            SetIniValues(settingsPath, only, new string[] { "frame_generator" });
        }

        string menuPath = Path.Combine(dataDir, "menu_style.ini");
        if (!File.Exists(menuPath))
        {
            List<KeyValuePair<string, string>> menu = new List<KeyValuePair<string, string>>();
            menu.Add(new KeyValuePair<string, string>("prompts", "auto"));
            menu.Add(new KeyValuePair<string, string>("controls", "auto"));
            menu.Add(new KeyValuePair<string, string>("ds_triggers", "0"));
            menu.Add(new KeyValuePair<string, string>("perf_overlay", "0"));
            SetIniValues(menuPath, menu, null);
        }
    }

    static void ApplyKeyboard(string root)
    {
        string path = Path.Combine(root, "controls.ini");
        List<string> lines = new List<string>();
        if (File.Exists(path))
        {
            try { lines.AddRange(File.ReadAllLines(path)); } catch { }
        }
        string profile = null;
        foreach (string raw in lines)
        {
            string line = raw.TrimStart('\uFEFF', ' ', '\t');
            int eq = line.IndexOf('=');
            if (eq < 0) continue;
            if (line.Substring(0, eq).Trim().Equals("profile", StringComparison.OrdinalIgnoreCase))
                profile = line.Substring(eq + 1).Trim();
        }
        if (profile == "classic") return;

        bool hasKeys = false;
        List<string> keep = new List<string>();
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            bool isKey = false;
            if (line.Length > 0 && !line.StartsWith(";") && !line.StartsWith("#") && !line.StartsWith("["))
            {
                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    isKey = Array.IndexOf(ControlOptions, key) < 0;
                }
            }
            if (isKey) hasKeys = true; else keep.Add(raw);
        }
        if (hasKeys && File.Exists(path))
        {
            try { File.WriteAllText(Path.Combine(root, "controls.before-classic.ini"), string.Join("\r\n", lines.ToArray()) + "\r\n", new UTF8Encoding(false)); } catch { }
            string text = keep.Count > 0 ? string.Join("\r\n", keep.ToArray()) + "\r\n" : "";
            File.WriteAllText(path, text, new UTF8Encoding(false));
        }
        List<KeyValuePair<string, string>> v = new List<KeyValuePair<string, string>>();
        v.Add(new KeyValuePair<string, string>("profile", "classic"));
        SetIniValues(path, v, null);
    }

    static bool IsKeyLine(string raw, string key)
    {
        string t = raw.TrimStart('\uFEFF', ' ', '\t');
        if (t.Length < key.Length) return false;
        if (string.Compare(t, 0, key, 0, key.Length, StringComparison.OrdinalIgnoreCase) != 0) return false;
        return t.Substring(key.Length).TrimStart(' ', '\t').StartsWith("=");
    }

    static void SetIniValues(string path, List<KeyValuePair<string, string>> values, string[] removeKeys)
    {
        List<string> lines = new List<string>();
        if (File.Exists(path))
        {
            try { lines.AddRange(File.ReadAllLines(path)); } catch { }
        }
        foreach (KeyValuePair<string, string> kv in values)
        {
            string line = kv.Key + " = " + kv.Value;
            int at = -1;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (IsKeyLine(lines[i], kv.Key))
                {
                    at = i;
                    break;
                }
            }
            if (at >= 0)
            {
                lines[at] = line;
                List<string> cleaned = new List<string>();
                for (int i = 0; i < lines.Count; i++)
                {
                    if (i != at && IsKeyLine(lines[i], kv.Key)) continue;
                    cleaned.Add(lines[i]);
                }
                lines = cleaned;
            }
            else
            {
                lines.Add(line);
            }
        }
        if (removeKeys != null)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                bool drop = false;
                foreach (string k in removeKeys)
                {
                    if (IsKeyLine(lines[i], k)) { drop = true; break; }
                }
                if (drop) lines.RemoveAt(i);
            }
        }
        string text = string.Join("\r\n", lines.ToArray());
        if (lines.Count > 0) text += "\r\n";
        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(path, text, new UTF8Encoding(false));
    }

    static string TitleId(string gameDir)
    {
        try
        {
            string text = File.ReadAllText(Path.Combine(gameDir, "MicrosoftGame.config"));
            int a = text.IndexOf("<TitleId>", StringComparison.Ordinal);
            if (a < 0) return null;
            a += "<TitleId>".Length;
            int b = text.IndexOf("</TitleId>", a, StringComparison.Ordinal);
            if (b < 0) return null;
            string id = text.Substring(a, b - a).Trim();
            if (id.Length != 8) return null;
            foreach (char c in id)
            {
                if (!Uri.IsHexDigit(c)) return null;
            }
            return id.ToUpperInvariant();
        }
        catch { return null; }
    }

    static void CreateShortcut(string root)
    {
        try
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string lnk = Path.Combine(desktop, "Play Nacho Launcher.lnk");
            if (File.Exists(lnk)) return;
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object shortcut = shellType.InvokeMember(
                "CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
            Type st = shortcut.GetType();
            st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut,
                new object[] { Application.ExecutablePath });
            st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut,
                new object[] { root });
            st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut,
                new object[] { Application.ExecutablePath + ",0" });
            st.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut,
                new object[] { "Play Nacho Launcher (RDNA 1 automatic profile)" });
            st.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
        }
        catch
        {
            // A missing shortcut is not fatal.
        }
    }

    // ---- helpers used by launcher actions and previews ----

    internal static string FindTitleFolder(string root, string gameDir)
    {
        try
        {
            string data = Path.Combine(root, "data");
            if (!Directory.Exists(data)) return "";
            string known = Path.Combine(data, "7952987A");
            if (Directory.Exists(known)) return "7952987A";
            if (IsGame(gameDir))
            {
                string tid = TitleId(gameDir);
                if (tid != null && Directory.Exists(Path.Combine(data, tid))) return tid;
            }
            string[] dirs = Directory.GetDirectories(data);
            foreach (string d in dirs)
            {
                string name = Path.GetFileName(d);
                if (name.Length == 8 && Directory.Exists(Path.Combine(d, "saves"))) return name;
            }
        }
        catch { }
        return "";
    }

    internal static void CopyDirectory(string source, string dest)
    {
        Directory.CreateDirectory(dest);
        foreach (string file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(dest, Path.GetFileName(file)), true);
        foreach (string dir in Directory.GetDirectories(source))
            CopyDirectory(dir, Path.Combine(dest, Path.GetFileName(dir)));
    }

    // ---- headless preview renderer (--preview <dir>) ----

    static ViewState PreviewState(NachoTheme theme, string scenario)
    {
        ViewState s = new ViewState();
        s.Theme = theme;
        s.Rows.Add(new ProfileRow("GPU / TIER", DetectGpu(), 0));
        s.Rows.Add(new ProfileRow("CONSOLE / OUTPUT", "Series S \u00b7 1080p \u00b7 borderless", 0));
        s.Rows.Add(new ProfileRow("FRAME RATE / UPSCALER", "30 fps \u00b7 FSR Balanced", 0));
        s.Rows.Add(new ProfileRow("STREAM BUDGET", "2500 MB", 0));
        s.Rows.Add(new ProfileRow("CONTROLS / PROMPTS", "Auto (follow device)", 0));
        s.Rows.Add(new ProfileRow("FRAME GENERATION", "OFF \u00b7 fixed", 2));
        s.Options.Add(new OptionItem("frame_rate", "FRAME RATE", "30 fps"));
        s.Options.Add(new OptionItem("stream_budget", "STREAM BUDGET", "2500 MB"));
        s.Options.Add(new OptionItem("controls", "CONTROLS / PROMPTS", "Auto (follow device)"));
        s.Quick.Add(new QuickItem("saves", "Saves"));
        s.Quick.Add(new QuickItem("logs", "Open logs"));
        s.Quick.Add(new QuickItem("backup", "Backup"));
        s.Quick.Add(new QuickItem("theme", "Theme: " + theme.Name));
        s.Quick.Add(new QuickItem("options", "Options"));
        s.Quick.Add(new QuickItem("about", "About"));
        if (scenario == "setup")
        {
            s.PlayLabel = "SELECT GAME FOLDER";
            s.TaglineSuffix = "choose game folder";
            s.StatusLeft = "SETUP NEEDED \u00b7 select the folder containing game_scarlett_master.exe";
            s.StatusKind = 0;
        }
        else
        {
            s.PlayLabel = "PLAY";
            s.TaglineSuffix = "ready to play";
            s.StatusLeft = "READY \u00b7 saves in data\\7952987A \u00b7 cache warm";
            s.StatusKind = 1;
        }
        if (scenario == "about")
        {
            s.Overlay = "about";
            s.HoverId = "overlay-ok";
        }
        if (scenario == "options")
        {
            s.Overlay = "options";
            s.HoverId = "opt1";
        }
        if (scenario == "notice")
        {
            s.Overlay = "notice";
            s.NoticeError = true;
            s.NoticeTitle = "Could not start the game";
            s.NoticeBody = "The game executable could not be started. Close the game if it is already running, check that the package is in a writable folder, then try PLAY again.\n\nDetails: access to the path was denied (example message for layout testing).";
            s.HoverId = "overlay-ok";
        }
        return s;
    }

    static void RenderOne(string path, NachoTheme theme, string scenario, float scale)
    {
        using (Bitmap bmp = new Bitmap((int)(LauncherLayout.W * scale), (int)(LauncherLayout.H * scale), PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.ScaleTransform(scale, scale);
            LauncherRenderer.Render(g, PreviewState(theme, scenario));
            bmp.Save(path, ImageFormat.Png);
        }
    }

    static void RenderPreviews(string outDir)
    {
        Directory.CreateDirectory(outDir);
        foreach (NachoTheme t in NachoTheme.All)
            RenderOne(Path.Combine(outDir, "launcher-" + t.Id + ".png"), t, "main", 2f);
        RenderOne(Path.Combine(outDir, "launcher-medianoche-about.png"), NachoTheme.Find("medianoche"), "about", 2f);
        RenderOne(Path.Combine(outDir, "launcher-medianoche-options.png"), NachoTheme.Find("medianoche"), "options", 2f);
        RenderOne(Path.Combine(outDir, "launcher-sol-options.png"), NachoTheme.Find("sol"), "options", 2f);
        RenderOne(Path.Combine(outDir, "launcher-medianoche-setup.png"), NachoTheme.Find("medianoche"), "setup", 2f);
        RenderOne(Path.Combine(outDir, "launcher-medianoche-notice.png"), NachoTheme.Find("medianoche"), "notice", 2f);
    }
}
