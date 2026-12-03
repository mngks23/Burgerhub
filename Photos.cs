using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
namespace KioskSystem;

/// <summary>Food photos: uploaded photos live in MongoDB (Item.Photo). Fallback: drop files named like "classic-burger.jpg" into the Images folder.</summary>
public static class Photos {
    static readonly string AppDir = Path.Combine(AppContext.BaseDirectory, "Images");
    static readonly Dictionary<string, Image?> cache = new();
    public static string Slug(string n) => Regex.Replace(n.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');

    public static Image? Load(Item it) {
        string key; Func<Image?> make;
        if (it.Photo is { Length: > 0 }) { key = it.Id + ":" + it.Photo.Length; make = () => Decode(it.Photo); }
        else {
            var f = new[] { "jpg", "jpeg", "png" }.Select(e => Path.Combine(AppDir, Slug(it.Name) + "." + e)).FirstOrDefault(File.Exists);
            if (f == null) return null; key = f + File.GetLastWriteTimeUtc(f).Ticks; make = () => Decode(File.ReadAllBytes(f));
        }
        if (!cache.TryGetValue(key, out var img)) { try { img = make(); } catch { img = null; } cache[key] = img; }
        return img;
    }
    public static Bitmap Decode(byte[] b) { using var ms = new MemoryStream(b); using var im = Image.FromStream(ms); return new Bitmap(im); }

    /// <summary>Resizes a chosen picture (max 640px) and returns JPEG bytes to store in MongoDB.</summary>
    public static byte[] Import(string path) {
        using var src = Image.FromFile(path); double sc = Math.Min(1.0, 640.0 / Math.Max(src.Width, src.Height));
        int w = Math.Max(1, (int)(src.Width * sc)), h = Math.Max(1, (int)(src.Height * sc));
        using var bmp = new Bitmap(w, h); using (var g = Graphics.FromImage(bmp)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(src, 0, 0, w, h); }
        var codec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        var ps = new EncoderParameters(1); ps.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);
        using var ms = new MemoryStream(); bmp.Save(ms, codec, ps); return ms.ToArray();
    }

    static GraphicsPath Round(Rectangle r, int d) {
        var p = new GraphicsPath(); p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
    }
    static readonly (Color, Color)[] Pal = { (Color.FromArgb(251, 191, 36), Color.FromArgb(234, 88, 12)), (Color.FromArgb(252, 165, 165), Color.FromArgb(220, 38, 38)), (Color.FromArgb(253, 224, 71), Color.FromArgb(202, 138, 4)),
        (Color.FromArgb(125, 211, 252), Color.FromArgb(37, 99, 235)), (Color.FromArgb(249, 168, 212), Color.FromArgb(219, 39, 119)), (Color.FromArgb(134, 239, 172), Color.FromArgb(22, 163, 74)) };

    /// <summary>Menu card: photo (or colored placeholder with emoji), name, price and a "+" badge.</summary>
    public static Bitmap Tile(Item it, Size s) {
        var bmp = new Bitmap(s.Width, s.Height); using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Color.FromArgb(241, 245, 249));
        var card = new Rectangle(4, 4, s.Width - 9, s.Height - 9); using var path = Round(card, 22);
        g.FillPath(Brushes.White, path);
        float k = s.Width / 260f; var photo = new Rectangle(card.X, card.Y, card.Width, (int)(card.Height * 0.66));
        var st = g.Save(); g.SetClip(path); g.SetClip(photo, CombineMode.Intersect);
        var img = Load(it);
        if (img != null) {
            double sc = Math.Max((double)photo.Width / img.Width, (double)photo.Height / img.Height); float sw = (float)(photo.Width / sc), sh = (float)(photo.Height / sc);
            g.DrawImage(img, photo, (img.Width - sw) / 2, (img.Height - sh) / 2, sw, sh, GraphicsUnit.Pixel);
        } else {
            var (c1, c2) = Pal[Math.Abs(it.Category.GetHashCode()) % Pal.Length];
            using var lg = new LinearGradientBrush(photo, c1, c2, 55f); g.FillRectangle(lg, photo);
            using var ef = new Font("Segoe UI Emoji", photo.Height * 0.42f, GraphicsUnit.Pixel);
            g.DrawString(it.Emoji, ef, Brushes.White, photo, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }
        g.Restore(st);
        using var nf = new Font("Segoe UI", 15 * k, FontStyle.Bold); using var pf = new Font("Segoe UI", 21 * k, FontStyle.Bold);
        g.DrawString(it.Name, nf, Brushes.Black, new RectangleF(card.X + 14, photo.Bottom + 6, card.Width - 28, 62 * k));
        using var ob = new SolidBrush(Color.FromArgb(234, 88, 12)); g.DrawString($"₱{it.Price:0}", pf, ob, card.X + 14, card.Bottom - 50 * k);
        using (var gb = new SolidBrush(Color.FromArgb(22, 163, 74))) g.FillEllipse(gb, card.Right - 70 * k, card.Bottom - 70 * k, 56 * k, 56 * k);
        using (var wf = new Font("Segoe UI", 28 * k, FontStyle.Bold)) g.DrawString("+", wf, Brushes.White, new RectangleF(card.Right - 70 * k, card.Bottom - 73 * k, 56 * k, 56 * k), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        if (it.Stock <= 0) {
            using var ov = new SolidBrush(Color.FromArgb(190, 255, 255, 255)); g.FillPath(ov, path);
            using var sf = new Font("Segoe UI", 22 * k, FontStyle.Bold); g.DrawString("SOLD OUT", sf, Brushes.Firebrick, new RectangleF(0, 0, s.Width, s.Height), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        }
        using var bp = new Pen(Color.FromArgb(226, 232, 240), 1.5f); g.DrawPath(bp, path);
        return bmp;
    }

    public static Button TileButton(Button t, Item it) {
        var c = Color.FromArgb(241, 245, 249);
        var b = new Button { Size = t.Size, Margin = t.Margin, FlatStyle = FlatStyle.Flat, BackgroundImage = Tile(it, t.Size), BackgroundImageLayout = ImageLayout.Stretch, TabStop = false, Cursor = Cursors.Hand, UseVisualStyleBackColor = false, BackColor = c };
        b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = c; b.FlatAppearance.MouseDownBackColor = c; return b;
    }
    public static void ClearControls(FlowLayoutPanel f) { foreach (var c in f.Controls.Cast<Control>().ToList()) { c.BackgroundImage?.Dispose(); c.Dispose(); } }
}
