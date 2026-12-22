// Generates the original Nacho chip-mark icon (multi-size PNG-in-ICO) and brand PNGs.
// Compiled with the .NET Framework csc.exe (C# 5 syntax only).
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

static class MakeIcon
{
    static readonly Color Bg = Color.FromArgb(0x0D, 0x0F, 0x12);
    static readonly Color Line = Color.FromArgb(0x2A, 0x30, 0x38);
    static readonly Color Lime = Color.FromArgb(0xB8, 0xFF, 0x3D);
    static readonly Color LimeDeep = Color.FromArgb(0x8F, 0xD9, 0x2C);
    static readonly Color Chili = Color.FromArgb(0xFF, 0x4D, 0x8D);
    static readonly Color Parchment = Color.FromArgb(0xF2, 0xEF, 0xE7);

    static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        float d = radius * 2f;
        var p = new GraphicsPath();
        if (radius <= 0.01f) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    static GraphicsPath ChipPath(RectangleF r)
    {
        float x = r.X, y = r.Y, w = r.Width, h = r.Height;
        var p = new GraphicsPath();
        p.StartFigure();
        p.AddLine(x + 0.50f * w, y + 0.04f * h, x + 0.93f * w, y + 0.84f * h);
        p.AddBezier(x + 0.93f * w, y + 0.84f * h, x + 0.98f * w, y + 0.94f * h, x + 0.94f * w, y + 0.96f * h, x + 0.85f * w, y + 0.96f * h);
        p.AddLine(x + 0.85f * w, y + 0.96f * h, x + 0.15f * w, y + 0.96f * h);
        p.AddBezier(x + 0.15f * w, y + 0.96f * h, x + 0.06f * w, y + 0.96f * h, x + 0.02f * w, y + 0.94f * h, x + 0.07f * w, y + 0.84f * h);
        p.CloseFigure();
        return p;
    }

    static void DrawGlyph(Graphics g, RectangleF bounds, bool withTile, bool withWordmark)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        float u = bounds.Width / 1024f;
        if (withTile)
        {
            float m = 26f * u;
            RectangleF tile = new RectangleF(bounds.X + m, bounds.Y + m, bounds.Width - 2f * m, bounds.Height - 2f * m);
            using (GraphicsPath tp = RoundRect(tile, 206f * u))
            using (var bg = new SolidBrush(Bg))
            using (var pen = new Pen(Line, Math.Max(1.5f, 14f * u)))
            {
                g.FillPath(bg, tp);
                g.DrawPath(pen, tp);
            }
        }
        RectangleF chip = new RectangleF(bounds.X + 232f * u, bounds.Y + 170f * u, 560f * u, 610f * u);
        using (GraphicsPath cp = ChipPath(chip))
        using (var lime = new SolidBrush(Lime))
        {
            g.FillPath(lime, cp);
            // right facet
            g.SetClip(cp);
            using (var facet = new SolidBrush(Color.FromArgb(118, Chili)))
            {
                var pts = new[] {
                    new PointF(chip.X + 0.50f * chip.Width, chip.Y),
                    new PointF(chip.Right, chip.Y),
                    new PointF(chip.Right, chip.Bottom),
                    new PointF(chip.X + 0.68f * chip.Width, chip.Bottom)
                };
                g.FillPolygon(facet, pts);
            }
            using (var seed = new SolidBrush(Color.FromArgb(90, Bg)))
            {
                g.FillEllipse(seed, chip.X + 0.30f * chip.Width, chip.Y + 0.66f * chip.Height, 0.085f * chip.Width, 0.085f * chip.Width);
                g.FillEllipse(seed, chip.X + 0.61f * chip.Width, chip.Y + 0.58f * chip.Height, 0.062f * chip.Width, 0.062f * chip.Width);
                g.FillEllipse(seed, chip.X + 0.47f * chip.Width, chip.Y + 0.80f * chip.Height, 0.052f * chip.Width, 0.052f * chip.Width);
            }
            g.ResetClip();
        }
        // bold N
        using (var sf = new StringFormat())
        {
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            using (var f = new Font("Segoe UI", 372f * u, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Bg))
            {
                RectangleF nr = new RectangleF(chip.X - 8f * u, chip.Y + 0.13f * chip.Height, chip.Width + 16f * u, chip.Height * 0.82f);
                g.DrawString("N", f, b, nr, sf);
            }
        }
        if (withWordmark)
        {
            using (var f = new Font("Segoe UI", 250f * u, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Parchment))
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("NACHO", f, b, new RectangleF(bounds.X, bounds.Y + 790f * u, bounds.Width, 220f * u), sf);
            }
        }
    }

    static Bitmap Render(int size, bool withTile, bool withWordmark)
    {
        // draw at 1024 and downsample for crisp small sizes
        int big = Math.Max(1024, size * 4);
        using (var hi = new Bitmap(big, big, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(hi))
            {
                g.Clear(Color.Transparent);
                DrawGlyph(g, new RectangleF(0, 0, big, big), withTile, withWordmark);
            }
            var outBmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(outBmp))
            {
                g.Clear(Color.Transparent);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.DrawImage(hi, new Rectangle(0, 0, size, size));
            }
            return outBmp;
        }
    }

    static byte[] PngBytes(Bitmap bmp)
    {
        using (var ms = new MemoryStream())
        {
            bmp.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }
    }

    static void WriteIco(string path, int[] sizes)
    {
        var entries = new List<KeyValuePair<int, byte[]>>();
        foreach (int s in sizes)
        {
            using (Bitmap bmp = Render(s, true, false)) entries.Add(new KeyValuePair<int, byte[]>(s, PngBytes(bmp)));
        }
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write((short)0);
            bw.Write((short)1);
            bw.Write((short)entries.Count);
            int offset = 6 + 16 * entries.Count;
            foreach (var e in entries)
            {
                bw.Write((byte)(e.Key >= 256 ? 0 : e.Key));
                bw.Write((byte)(e.Key >= 256 ? 0 : e.Key));
                bw.Write((byte)0);
                bw.Write((byte)0);
                bw.Write((short)1);
                bw.Write((short)32);
                bw.Write(e.Value.Length);
                bw.Write(offset);
                offset += e.Value.Length;
            }
            foreach (var e in entries) bw.Write(e.Value);
        }
    }

    static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        int[] sizes = new[] { 16, 20, 24, 32, 40, 48, 64, 128, 256 };
        WriteIco(Path.Combine(outDir, "nacho.ico"), sizes);
        foreach (int s in new[] { 32, 48, 64, 128, 256 })
        {
            using (Bitmap b = Render(s, true, false)) b.Save(Path.Combine(outDir, "nacho-chip-" + s + ".png"), ImageFormat.Png);
        }
        // wide banner / social preview: 1280x640, medianoche colors
        using (var bmp = new Bitmap(1280, 640, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Bg);
            using (var glow = new SolidBrush(Color.FromArgb(22, Lime))) g.FillEllipse(glow, 760, -260, 760, 600);
            using (Bitmap icon = Render(256, true, false)) g.DrawImage(icon, new Rectangle(64, 190, 256, 256));
            using (var f1 = new Font("Segoe UI Light", 86f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var f2 = new Font("Consolas", 27f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var f3 = new Font("Segoe UI Semibold", 28f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var tp = new SolidBrush(Parchment))
            using (var lm = new SolidBrush(Lime))
            using (var mt = new SolidBrush(Color.FromArgb(0x8C, 0x96, 0xA3)))
            using (var sf = new StringFormat())
            {
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString("NACHO", f1, tp, new RectangleF(360, 150, 800, 150), sf);
                g.FillRectangle(lm, 364, 304, 58, 28);
                g.DrawString("RX 5000  /  RDNA 1", f2, new SolidBrush(Bg), new RectangleF(374, 304, 400, 28), sf);
                g.DrawString("Low-tier package  ·  LumeGX 1.0.8 base  ·  feedback welcome", f3, mt, new RectangleF(364, 382, 860, 50), sf);
                g.DrawString("NACHO MEDIANOCHE", f2, lm, new RectangleF(364, 470, 700, 40), sf);
            }
        }
        Console.WriteLine("wrote " + Path.Combine(outDir, "nacho.ico"));
    }
}
