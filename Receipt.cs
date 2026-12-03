using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
namespace KioskSystem;

/// <summary>Real printable receipt (80 mm thermal roll style). Opens a print preview with a Print button, or prints straight to the printer.
/// Edit the store details below. Works with any Windows printer; thermal receipt printers (e.g. 80 mm USB/LAN) just need their Windows driver installed.</summary>
public static class Receipt {
    // ---------- EDIT THESE FOR YOUR STORE ----------
    public const string StoreName = "BURGER HUB";
    public static readonly string[] StoreInfo = { "123 Sample Street, Your City", "Tel: 0900 000 0000", "TIN: 000-000-000-000" };
    public const string FooterLine1 = "Thank you! Please come again.";
    public const string FooterLine2 = "Keep this receipt for your records.";
    public static readonly bool ShowVat = true;                 // prices already include VAT; set false to hide the VAT lines
    public static readonly decimal VatRate = 0.12m;
    public static readonly int PaperWidthMm = 80;               // 80 or 58 for thermal rolls
    public static readonly bool ThermalRoll = true;             // false = print the narrow receipt on a normal A4/Letter printer
    public static readonly bool AutoPrint = false;              // true = skip the preview and print straight to the printer
    public static string? PrinterName = null;                   // null = Windows default printer

    // ---------- drawing (units = 1/100 inch) ----------
    static float Draw(Graphics g, Order o, decimal paid, float w) {
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit; g.SmoothingMode = SmoothingMode.AntiAlias;
        const float m = 14f; float cw = w - 2 * m, y = 10f;
        using var fN = new Font("Consolas", 8.5f); using var fB = new Font("Consolas", 8.5f, FontStyle.Bold); using var fS = new Font("Consolas", 7.5f);
        using var fT = new Font("Consolas", 11f, FontStyle.Bold); using var fH = new Font("Segoe UI", 15f, FontStyle.Bold); using var fNo = new Font("Segoe UI", 26f, FontStyle.Bold);
        using var ctr = new StringFormat { Alignment = StringAlignment.Center }; using var rgt = new StringFormat { Alignment = StringAlignment.Far };
        var K = Brushes.Black;

        void Center(string t, Font f) { float h = g.MeasureString(t, f, (int)cw, ctr).Height; g.DrawString(t, f, K, new RectangleF(m, y, cw, h), ctr); y += h; }
        void Row(string l, string r, Font f) { float h = f.GetHeight(g); g.DrawString(l, f, K, new RectangleF(m, y, cw, h)); g.DrawString(r, f, K, new RectangleF(m, y, cw, h), rgt); y += h + 2; }
        void Rule() { using var p = new Pen(Color.Black, 1f) { DashStyle = DashStyle.Dash }; g.DrawLine(p, m, y + 5, w - m, y + 5); y += 12; }

        Center(StoreName, fH);
        foreach (var s in StoreInfo) Center(s, fS);
        Rule();
        Center("ORDER NUMBER", fS); Center($"#{o.Number:000}", fNo); Center(o.Type.ToUpper(), fT);
        if (o.Status == "Awaiting Payment") Center("*** NOT YET PAID ***", fB); else if (o.Status == "Cancelled") Center("*** CANCELLED ***", fB);
        Rule();
        Row("Date", o.Time.ToString("yyyy-MM-dd"), fN); Row("Time", o.Time.ToString("hh:mm tt"), fN);
        Row("Receipt No", $"{o.DayKey}-{o.Number:000}", fN); Row("Cashier", o.Cashier, fN);
        Rule();
        Row("QTY  ITEM", "AMOUNT", fB); y += 2;
        float nx = m + 38, nw = cw - 38 - 70;
        foreach (var l in o.Lines) {
            float h = g.MeasureString(l.Name, fN, (int)nw).Height;
            g.DrawString(l.Qty.ToString(), fN, K, m, y);
            g.DrawString(l.Name, fN, K, new RectangleF(nx, y, nw, h));
            g.DrawString(l.Total.ToString("N2"), fN, K, new RectangleF(m, y, cw, h), rgt);
            y += h;
            if (!string.IsNullOrWhiteSpace(l.Options)) { float oh = g.MeasureString(l.Options, fS, (int)nw).Height; g.DrawString(l.Options, fS, K, new RectangleF(nx, y, nw, oh)); y += oh; }
            if (l.Qty > 1) { g.DrawString($"@ {l.Price:N2} each", fS, K, nx, y); y += fS.GetHeight(g); }
            y += 3;
        }
        Rule();
        Row($"Items ({o.Lines.Sum(l => l.Qty)})", "", fN);
        if (ShowVat) {
            var vatable = Math.Round(o.Total / (1 + VatRate), 2);
            Row("VATable Sales", vatable.ToString("N2"), fN); Row($"VAT ({VatRate * 100:0}%)", (o.Total - vatable).ToString("N2"), fN);
        }
        y += 2; Row("TOTAL", "PHP " + o.Total.ToString("N2"), fT);
        decimal got = paid > 0 ? paid : (o.Paid > 0 ? o.Paid : o.Total);
        if (o.Status == "Awaiting Payment") Row("Payment", "Pay at counter", fN);
        else { Row(string.IsNullOrEmpty(o.Payment) ? "Paid" : o.Payment, got.ToString("N2"), fN); Row("Change", Math.Max(0, got - o.Total).ToString("N2"), fN); }
        Rule();
        Center(FooterLine1, fN); Center(FooterLine2, fS); Center("Printed " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), fS);
        return y + 16;   // a little tear-off space
    }

    static PrintDocument MakeDoc(Order o, decimal paid) {
        float w = PaperWidthMm / 25.4f * 100f, h;
        using (var bmp = new Bitmap(1, 1)) { bmp.SetResolution(100, 100); using var g = Graphics.FromImage(bmp); h = Draw(g, o, paid, w); }   // measure pass: gives the exact paper length
        var pd = new PrintDocument { DocumentName = $"Receipt #{o.Number:000}" };
        if (!string.IsNullOrWhiteSpace(PrinterName)) pd.PrinterSettings.PrinterName = PrinterName;
        pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
        if (ThermalRoll) pd.DefaultPageSettings.PaperSize = new PaperSize("Receipt", (int)Math.Ceiling(w), (int)Math.Ceiling(h) + 20);
        pd.PrintPage += (_, e) => { Draw(e.Graphics!, o, paid, w); e.HasMorePages = false; };
        return pd;
    }

    /// <summary>Shows the receipt exactly as it will print, with a Print button in the toolbar.</summary>
    public static void Preview(IWin32Window? owner, Order o, decimal paid = 0) {
        using var pd = MakeDoc(o, paid);
        using var dlg = new PrintPreviewDialog { Document = pd, UseAntiAlias = true, Width = 560, Height = 820, StartPosition = FormStartPosition.CenterParent, Text = $"Receipt #{o.Number:000}", ShowIcon = false };
        dlg.ShowDialog(owner);
    }

    /// <summary>Prints straight to the printer with no dialogs.</summary>
    public static void PrintNow(Order o, decimal paid = 0) { using var pd = MakeDoc(o, paid); pd.Print(); }

    /// <summary>Used after a payment: preview (default) or auto-print, never crashes the till if there is no printer.</summary>
    public static void Offer(IWin32Window? owner, Order o, decimal paid = 0) {
        try { if (AutoPrint) PrintNow(o, paid); else Preview(owner, o, paid); }
        catch (Exception ex) { MessageBox.Show("Could not print the receipt.\n\n" + ex.Message, "Receipt"); }
    }
}
