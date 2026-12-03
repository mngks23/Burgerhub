namespace KioskSystem;

/// <summary>Full-screen self-order kiosk: customer picks food, gets an order number, then pays at the cashier counter.</summary>
public partial class CustomerKioskForm : Form {
    string cat = "", type = "Dine In"; readonly List<Line> cart = new(); DateTime lastTouch = DateTime.Now; int doneLeft;
    static readonly Dictionary<string, string> Icons = new() { ["Burgers"] = "🍔", ["Chicken"] = "🍗", ["Sides"] = "🍟", ["Drinks"] = "🥤", ["Desserts"] = "🍨", ["Combos"] = "🍱" };
    static readonly Color Orange = Color.FromArgb(234, 88, 12), Slate = Color.FromArgb(30, 41, 59);

    public CustomerKioskForm() { InitializeComponent(); pnlWelcomeBtns.Resize += (_, _) => CenterButtons(); CenterButtons(); Go(pnlWelcome); }

    void CenterButtons() {
        int gap = 40, x = (pnlWelcomeBtns.Width - (btnDineIn.Width + gap + btnTakeOut.Width)) / 2, y = Math.Max(20, (pnlWelcomeBtns.Height - btnDineIn.Height) / 2 - 40);
        btnDineIn.Location = new Point(x, y); btnTakeOut.Location = new Point(x + btnDineIn.Width + gap, y);
    }
    void Go(Panel p) { foreach (var x in new[] { pnlWelcome, pnlOrder, pnlDone }) x.Visible = x == p; p.BringToFront(); Touch(); }
    void Touch() => lastTouch = DateTime.Now;
    void Reset() { cart.Clear(); Go(pnlWelcome); }

    // Staff exit: press Esc and confirm with your staff password.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        if (keyData == Keys.Escape) {
            using var f = new PromptForm(); f.Setup("Staff exit", "Enter your staff password to close the kiosk", "", true);
            if (f.ShowDialog(this) == DialogResult.OK && Db.Login(Session.User!.Username, f.Value) != null) Close();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void btnDineIn_Click(object? sender, EventArgs e) => Start("Dine In");
    private void btnTakeOut_Click(object? sender, EventArgs e) => Start("Take Out");
    void Start(string t) { type = t; cart.Clear(); BuildCategories(); Redraw(); Go(pnlOrder); }

    Button Clone(Button t, string text) => new() { Text = text, Size = t.Size, Font = t.Font, ForeColor = t.ForeColor, BackColor = t.BackColor, Margin = t.Margin, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Cursor = Cursors.Hand };

    void BuildCategories() {
        var cats = Db.GetMenu().Select(i => i.Category).Distinct().ToList();
        Photos.ClearControls(flowCats);
        foreach (var c in cats) {
            var n = c; var b = Clone(btnCategoryTemplate, $"{(Icons.TryGetValue(n, out var ic) ? ic : "🍽️")}\n{n}"); b.Tag = n; b.FlatAppearance.BorderSize = 0;
            b.Click += (_, _) => { cat = n; Touch(); Highlight(); LoadTiles(); }; flowCats.Controls.Add(b);
        }
        cat = cats.FirstOrDefault() ?? ""; lblHeader.Text = $"🍔 BURGER HUB   •   {type}"; Highlight(); LoadTiles();
    }
    void Highlight() { foreach (Button b in flowCats.Controls) b.BackColor = (string)b.Tag! == cat ? Orange : Slate; }

    void LoadTiles() {
        Photos.ClearControls(flowItems);
        // Big tiles that always fill the row: 2+ columns, as wide as the screen allows (like a real kiosk).
        int avail = flowItems.ClientSize.Width - flowItems.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 4, gap = btnTileTemplate.Margin.Horizontal;
        int cols = Math.Max(2, avail / 340), w = Math.Max(200, avail / cols - gap);
        btnTileTemplate.Size = new Size(w, (int)(w * 1.22));
        foreach (var it in Db.GetMenu().Where(i => i.Category == cat)) {
            var i = it; var b = Photos.TileButton(btnTileTemplate, i); b.Click += (_, _) => Pick(i); flowItems.Controls.Add(b);
        }
    }

    void Pick(Item it) {
        Touch(); if (it.Stock <= 0) return;
        var opts = KioskForm.Opts.TryGetValue(it.Category, out var o) ? o : Array.Empty<(string N, decimal P)>();
        var line = new Line { Name = it.Name, Price = it.Price, Qty = 1 };
        if (opts.Length > 0) {
            using var f = new OptionsForm(); f.Setup(it.Name, opts.Select(x => $"{x.N}  (+₱{x.P:0})").ToArray(), true);
            if (f.ShowDialog(this) != DialogResult.OK) return;
            var sel = f.Checked.Select(i => opts[i]).ToList();
            line.Options = sel.Count > 0 ? "(" + string.Join(", ", sel.Select(s => s.N)) + ")" : ""; line.Price += sel.Sum(s => s.P); line.Qty = f.Qty;
        }
        var same = cart.FirstOrDefault(l => l.Name == line.Name && l.Options == line.Options && l.Price == line.Price);
        if (same != null) same.Qty = Math.Min(20, same.Qty + line.Qty); else cart.Add(line);
        Redraw();
    }

    Control Row(Line l) {
        var p = new Panel { Size = new Size(430, 120), Margin = new Padding(0, 0, 0, 8), BackColor = Color.FromArgb(248, 250, 252) };
        p.Controls.Add(new Label { Text = l.Name + (l.Options == "" ? "" : "\n" + l.Options), Location = new Point(8, 6), Size = new Size(232, 70), Font = new Font("Segoe UI", 13, FontStyle.Bold) });
        p.Controls.Add(new Label { Text = $"₱{l.Total:N2}", Location = new Point(8, 80), Size = new Size(232, 34), Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Orange });
        Button Mk(string t, int x, Color c, Action a) { var b = new Button { Text = t, Location = new Point(x, 30), Size = new Size(64, 64), Font = new Font("Segoe UI", 20, FontStyle.Bold), BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat }; b.FlatAppearance.BorderSize = 0; b.Click += (_, _) => { Touch(); a(); BeginInvoke(new Action(Redraw)); }; return b; }
        p.Controls.Add(Mk(l.Qty == 1 ? "🗑" : "−", 244, Color.FromArgb(100, 116, 139), () => { if (--l.Qty <= 0) cart.Remove(l); }));
        p.Controls.Add(new Label { Text = l.Qty.ToString(), Location = new Point(310, 40), Size = new Size(44, 44), Font = new Font("Segoe UI", 18, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
        p.Controls.Add(Mk("+", 358, Color.FromArgb(22, 163, 74), () => l.Qty = Math.Min(20, l.Qty + 1)));
        return p;
    }
    void Redraw() {
        Photos.ClearControls(flowCart); foreach (var l in cart) flowCart.Controls.Add(Row(l));
        lblTotal.Text = $"Total: ₱{cart.Sum(l => l.Total):N2}"; btnPlaceOrder.Enabled = cart.Count > 0;
    }

    private void btnStartOver_Click(object? sender, EventArgs e) => Reset();
    private void btnDoneNew_Click(object? sender, EventArgs e) => Reset();
    private void btnPlaceOrder_Click(object? sender, EventArgs e) {
        if (cart.Count == 0) return;
        var o = new Order { Type = type, Payment = "Pay at Counter", Status = "Awaiting Payment", Lines = new List<Line>(cart), Total = cart.Sum(l => l.Total), Cashier = "self-order kiosk" };
        string? err; try { err = Db.PlaceOrder(o); } catch (Exception ex) { err = "Sorry, we couldn't place your order. Please ask a staff member.\n" + ex.Message; }
        if (err != null) { MessageBox.Show(err, "Sorry"); LoadTiles(); return; }
        lblOrderNo.Text = $"#{o.Number:000}";
        lblDoneSummary.Text = $"{type}\n\n{string.Join("\n", cart.Select(l => $"{l.Qty}x {l.Name} {l.Options}"))}\n\nTotal to pay: ₱{o.Total:N2}";
        doneLeft = 30; Go(pnlDone);
    }
    private void timerKiosk_Tick(object? sender, EventArgs e) {
        if (pnlDone.Visible) { btnDoneNew.Text = $"START NEW ORDER  ({doneLeft})"; if (--doneLeft < 0) Reset(); }
        else if (!pnlWelcome.Visible && (DateTime.Now - lastTouch).TotalSeconds > 120) Reset();   // idle for 2 min
    }
}
