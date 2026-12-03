﻿using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace KioskSystem;

/// <summary>Lightweight bar (income) + line (orders) chart drawn with GDI+. No external packages needed.</summary>
public class ComboChart : Control {
    readonly ToolTip tip = new(); int hot = -1; string title = "";
    static readonly Color BarC = Color.FromArgb(59, 130, 246), LineC = Color.FromArgb(249, 115, 22), GridC = Color.FromArgb(226, 232, 240), TextC = Color.FromArgb(71, 85, 105);
    [DefaultValue("")] public string Title { get => title; set { title = value; Invalidate(); } }
    [DefaultValue("Income (₱)")] public string BarName { get; set; } = "Income (₱)";
    [DefaultValue("Orders")] public string LineName { get; set; } = "Orders";
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public string[] Labels { get; private set; } = Array.Empty<string>();
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public double[] Bars { get; private set; } = Array.Empty<double>();
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public double[] Line { get; private set; } = Array.Empty<double>();

    public ComboChart() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White; Font = new Font("Segoe UI", 8.5f); }
    public void SetData(string[] labels, double[] bars, double[] line) { Labels = labels; Bars = bars; Line = line; Invalidate(); }

    static double Nice(double m) { if (m <= 0) return 1; double p = Math.Pow(10, Math.Floor(Math.Log10(m))), f = m / p; return (f <= 1 ? 1 : f <= 2 ? 2 : f <= 5 ? 5 : 10) * p; }
    static string K(double v) => v >= 1000 ? (v / 1000).ToString("0.#") + "k" : v.ToString("0.##");
    RectangleF Plot => new(58, 54, Math.Max(10, Width - 58 - 44), Math.Max(10, Height - 54 - 34));

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(BackColor);
        if (Width < 160 || Height < 140) return;
        using var tf = new Font("Segoe UI", 11, FontStyle.Bold); using var tb = new SolidBrush(TextC);
        g.DrawString(Title, tf, Brushes.Black, 12, 8);
        using (var b1 = new SolidBrush(BarC)) g.FillRectangle(b1, 14, 36, 10, 10);
        g.DrawString(BarName, Font, tb, 28, 32);
        float lx = 34 + g.MeasureString(BarName, Font).Width + 16;
        using (var p1 = new Pen(LineC, 2.5f)) { g.DrawLine(p1, lx, 41, lx + 14, 41); g.FillEllipse(new SolidBrush(LineC), lx + 3, 38, 7, 7); }
        g.DrawString(LineName, Font, tb, lx + 18, 32);

        var p = Plot; int n = Labels.Length;
        double mb = Nice(Bars.Length > 0 ? Bars.Max() : 0), ml = Nice(Line.Length > 0 ? Line.Max() : 0);
        using var gp = new Pen(GridC); using var lb = new SolidBrush(LineC);
        var right = new StringFormat { Alignment = StringAlignment.Far };
        for (int i = 0; i <= 4; i++) {
            float y = p.Bottom - p.Height * i / 4f; g.DrawLine(gp, p.Left, y, p.Right, y);
            g.DrawString(K(mb * i / 4), Font, tb, new RectangleF(0, y - 8, p.Left - 4, 16), right);
            g.DrawString(K(ml * i / 4), Font, lb, p.Right + 4, y - 8);
        }
        if (n == 0 || (Bars.Sum() == 0 && Line.Sum() == 0)) {
            g.DrawString("No sales recorded yet", Font, tb, new RectangleF(p.Left, p.Top, p.Width, p.Height), new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            return;
        }
        float slot = p.Width / n, bw = Math.Max(2, slot * 0.6f);
        if (hot >= 0 && hot < n) using (var hb = new SolidBrush(Color.FromArgb(25, BarC))) g.FillRectangle(hb, p.Left + slot * hot, p.Top, slot, p.Height);
        using var bb = new SolidBrush(BarC); var center = new StringFormat { Alignment = StringAlignment.Center };
        for (int i = 0; i < n; i++) {
            float h = (float)(Bars[i] / mb) * p.Height, x = p.Left + slot * i + (slot - bw) / 2;
            if (h > 0) g.FillRectangle(bb, x, p.Bottom - h, bw, h);
            if (Bars[i] > 0 && slot >= 30) g.DrawString(K(Bars[i]), Font, tb, new RectangleF(x - 10, p.Bottom - h - 16, bw + 20, 16), center);
        }
        var pts = Enumerable.Range(0, n).Select(i => new PointF(p.Left + slot * i + slot / 2, p.Bottom - (float)(Line[i] / ml) * p.Height)).ToArray();
        using (var lp = new Pen(LineC, 2.5f)) { if (n > 1) g.DrawLines(lp, pts); }
        foreach (var pt in pts) g.FillEllipse(lb, pt.X - 3.5f, pt.Y - 3.5f, 7, 7);
        int step = (int)Math.Ceiling(n / Math.Max(1f, p.Width / 38f));
        for (int i = 0; i < n; i += step) g.DrawString(Labels[i], Font, tb, new RectangleF(p.Left + slot * i - 10, p.Bottom + 5, slot + 20, 16), center);
    }

    protected override void OnMouseMove(MouseEventArgs e) {
        base.OnMouseMove(e); var p = Plot; int n = Labels.Length, idx = -1;
        if (n > 0 && p.Contains(e.Location)) idx = Math.Min(n - 1, (int)((e.X - p.Left) / (p.Width / n)));
        if (idx == hot) return; hot = idx;
        tip.SetToolTip(this, idx >= 0 ? $"{Labels[idx]}\n{BarName}: ₱{Bars[idx]:N2}\n{LineName}: {Line[idx]:0}" : "");
        Invalidate();
    }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hot = -1; Invalidate(); }
}
