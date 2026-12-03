namespace KioskSystem;

// Advanced filtering + sorting toolbars for the Orders tab and the Audit Log tab.
// Built in code (same approach as AdminForm.Dashboard.cs) and docked above the existing tables; every change re-queries MongoDB immediately.
public partial class AdminForm {
    sealed class Opt {
        public string Label { get; } public string? Value { get; }
        public Opt(string label, string? value) { Label = label; Value = value; }
        public override string ToString() => Label;
    }
    static readonly Color Slate = Color.FromArgb(30, 41, 59), Accent = Color.FromArgb(234, 88, 12), Blue = Color.FromArgb(37, 99, 235), Muted = Color.FromArgb(100, 116, 139), Danger = Color.FromArgb(185, 28, 28);
    static readonly Font FieldFont = new("Segoe UI", 10.5f);

    FlowLayoutPanel ordBar = null!, audBar = null!;
    TextBox txtOrdSearch = null!, txtAudSearch = null!;
    ComboBox cboOrdType = null!, cboOrdPay = null!, cboOrdItem = null!, cboOrdStatus = null!, cboOrdSort = null!, cboAudAction = null!, cboAudUser = null!, cboAudSort = null!;
    DateTimePicker dtpOrdFrom = null!, dtpOrdTo = null!, dtpAudFrom = null!, dtpAudTo = null!;
    Label lblOrdStatus = null!, lblOrdEmpty = null!, lblAudStatus = null!, lblAudEmpty = null!;
    bool filterBusy;   // true while we change controls from code, so they don't trigger extra queries
    readonly System.Windows.Forms.Timer ordTimer = new() { Interval = 300 }, audTimer = new() { Interval = 300 };   // small delay while typing in the search boxes

    static readonly Dictionary<string, string> ActLabels = new() {
        ["LOGIN"] = "Login", ["ORDER"] = "Order placed", ["PAYMENT"] = "Payment received", ["CANCEL"] = "Order cancelled / refunded",
        ["MENU_SAVE"] = "Menu item saved", ["MENU_DELETE"] = "Menu item deleted", ["STOCK"] = "Stock adjustment",
        ["USER_ADD"] = "User added", ["USER_EDIT"] = "User edited", ["USER_DELETE"] = "User deleted", ["PW_RESET"] = "Password reset" };

    // ---------- small UI helpers (styled like the rest of the admin screen) ----------
    static ComboBox Combo() => new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = FieldFont, DropDownWidth = 260 };
    static DateTimePicker Dtp() => new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Font = FieldFont };
    static Button FlatBtn(string text, Color back) {
        var b = new Button { Text = text, BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Size = new Size(140, 32), Margin = new Padding(6, 22, 6, 2), UseVisualStyleBackColor = false, Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }
    static Panel Field(string caption, Control c, int w) {
        c.Dock = DockStyle.Top;
        var lb = new Label { Text = caption, Dock = DockStyle.Top, Height = 18, ForeColor = Muted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
        var p = new Panel { Width = w, Height = 54, Margin = new Padding(6, 4, 6, 2) };
        p.Controls.Add(c); p.Controls.Add(lb); return p;
    }
    static FlowLayoutPanel Bar() => new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, FlowDirection = FlowDirection.LeftToRight, BackColor = Color.White, Padding = new Padding(8, 4, 8, 6) };
    static Label StatusLabel() => new() { AutoSize = true, Margin = new Padding(8, 8, 12, 4), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Slate };
    static Label EmptyLabel(DataGridView g, string text) {
        var l = new Label { Text = text, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Muted, BackColor = Color.White, Font = new Font("Segoe UI", 12f, FontStyle.Bold), Height = 60, Visible = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        g.Controls.Add(l); l.Location = new Point(0, g.ColumnHeadersHeight + 12); l.Width = g.Width; return l;
    }
    static string? Val(ComboBox c) => (c.SelectedItem as Opt)?.Value;
    static DateTime? DateOf(DateTimePicker d) => d.Checked ? d.Value.Date : (DateTime?)null;

    void SetOptions(ComboBox c, string all, IEnumerable<(string Label, string Value)> opts) {
        var keep = Val(c); filterBusy = true;
        c.Items.Clear(); c.Items.Add(new Opt(all, null));
        foreach (var o in opts) c.Items.Add(new Opt(o.Label, o.Value));
        c.SelectedIndex = 0;
        if (keep != null) foreach (Opt o in c.Items) if (o.Value == keep) c.SelectedItem = o;   // keep the person's choice if it still exists
        filterBusy = false;
    }
    void ResetThen(Action reset, Action reload) { filterBusy = true; reset(); filterBusy = false; Run(reload); }

    // Orange "chips" show which filters are active; clicking one removes just that filter.
    void ShowChips(FlowLayoutPanel bar, List<(string Text, Action Clear)> chips) {
        bar.SuspendLayout();
        foreach (var c in bar.Controls.Cast<Control>().Where(x => x.Tag as string == "chip").ToList()) { bar.Controls.Remove(c); c.Dispose(); }
        foreach (var (text, clear) in chips) {
            var l = new Label { Tag = "chip", Text = text + "  ✕", AutoSize = true, BackColor = Color.FromArgb(255, 237, 213), ForeColor = Color.FromArgb(154, 52, 18), Font = new Font("Segoe UI", 9f, FontStyle.Bold), Padding = new Padding(8, 4, 8, 4), Margin = new Padding(0, 3, 6, 3), Cursor = Cursors.Hand };
            var act = clear; l.Click += (_, _) => BeginInvoke(act); bar.Controls.Add(l);
        }
        bar.ResumeLayout();
    }

    // ---------- build both toolbars (called once from the constructor) ----------
    void InitFilters() {
        dtpHistory.Visible = false;   // the old single-day picker is replaced by the From / To range below
        Disposed += (_, _) => { ordTimer.Dispose(); audTimer.Dispose(); };
        EventHandler onOrd = (_, _) => { if (!filterBusy) Run(LoadHist); }, onAud = (_, _) => { if (!filterBusy) Run(LoadAudit); };

        // ----- Order History -----
        ordBar = Bar();
        txtOrdSearch = new TextBox { Font = FieldFont, MaxLength = 60, PlaceholderText = "Order #, item or cashier" };
        cboOrdType = Combo(); cboOrdPay = Combo(); cboOrdItem = Combo(); cboOrdStatus = Combo(); cboOrdSort = Combo();
        cboOrdSort.Items.AddRange(new object[] { "Newest first", "Oldest first", "Highest total", "Lowest total" }); cboOrdSort.SelectedIndex = 0;
        dtpOrdFrom = Dtp(); dtpOrdTo = Dtp();
        var clrO = FlatBtn("✖ Clear Filters", Muted); lblOrdStatus = StatusLabel();
        foreach (var c in new Control[] { Field("Search", txtOrdSearch, 210), Field("Order type", cboOrdType, 140), Field("Payment type", cboOrdPay, 140), Field("Item type", cboOrdItem, 140), Field("Status", cboOrdStatus, 130),
                                          Field("From date", dtpOrdFrom, 135), Field("To date", dtpOrdTo, 135), Field("Sort by", cboOrdSort, 140), clrO, lblOrdStatus }) ordBar.Controls.Add(c);
        ordBar.SetFlowBreak(clrO, true);
        foreach (var c in new[] { cboOrdType, cboOrdPay, cboOrdItem, cboOrdStatus, cboOrdSort }) c.SelectedIndexChanged += onOrd;
        dtpOrdFrom.ValueChanged += onOrd; dtpOrdTo.ValueChanged += onOrd;
        ordTimer.Tick += (_, _) => { ordTimer.Stop(); Run(LoadHist); };
        txtOrdSearch.TextChanged += (_, _) => { if (filterBusy) return; ordTimer.Stop(); ordTimer.Start(); };
        txtOrdSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ordTimer.Stop(); Run(LoadHist); } };
        clrO.Click += (_, _) => ClearOrderFilters();
        lblOrdEmpty = EmptyLabel(gridHistory, "No orders match the selected filters.");
        tabHistory.Controls.Add(ordBar);   // added last = docks above the existing View / Cancel button bar

        // ----- Audit Log -----
        audBar = Bar();
        txtAudSearch = new TextBox { Font = FieldFont, MaxLength = 60, PlaceholderText = "Description or username" };
        cboAudAction = Combo(); cboAudUser = Combo(); cboAudSort = Combo();
        cboAudSort.Items.AddRange(new object[] { "Newest activity first", "Oldest activity first", "User name (A–Z)", "User name (Z–A)" }); cboAudSort.SelectedIndex = 0;
        dtpAudFrom = Dtp(); dtpAudTo = Dtp();
        var clrA = FlatBtn("✖ Clear Filters", Muted); var refA = FlatBtn("⟳ Refresh", Blue); lblAudStatus = StatusLabel();
        foreach (var c in new Control[] { Field("Search", txtAudSearch, 220), Field("Activity type", cboAudAction, 190), Field("User", cboAudUser, 160),
                                          Field("From date", dtpAudFrom, 135), Field("To date", dtpAudTo, 135), Field("Sort by", cboAudSort, 170), clrA, refA, lblAudStatus }) audBar.Controls.Add(c);
        audBar.SetFlowBreak(refA, true);
        foreach (var c in new[] { cboAudAction, cboAudUser, cboAudSort }) c.SelectedIndexChanged += onAud;
        dtpAudFrom.ValueChanged += onAud; dtpAudTo.ValueChanged += onAud;
        audTimer.Tick += (_, _) => { audTimer.Stop(); Run(LoadAudit); };
        txtAudSearch.TextChanged += (_, _) => { if (filterBusy) return; audTimer.Stop(); audTimer.Start(); };
        txtAudSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; audTimer.Stop(); Run(LoadAudit); } };
        clrA.Click += (_, _) => ClearAuditFilters();
        refA.Click += (_, _) => Run(() => { RefreshFilterOptions(); LoadAudit(); });
        lblAudEmpty = EmptyLabel(gridAudit, "No activity matches the selected filters.");
        tabAudit.Controls.Add(audBar);
    }

    // Fills the dropdowns from what is really stored (types, payment methods, categories, recorded activities, users).
    void RefreshFilterOptions() {
        SetOptions(cboOrdType, "All order types", Db.OrderTypes().Select(x => (x, x)));
        SetOptions(cboOrdPay, "All payment types", Db.PaymentTypes().Select(x => (x, x)));
        SetOptions(cboOrdItem, "All item types", Db.Categories().Select(x => (x, x)));
        SetOptions(cboOrdStatus, "All statuses", Db.OrderStatuses().Select(x => (x, x)));
        SetOptions(cboAudAction, "All activity types", Db.AuditActions().Select(a => (ActLabels.TryGetValue(a, out var l) ? $"{l}  ({a})" : a, a)));
        var reg = Db.GetUsers().Select(u => u.Username).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        SetOptions(cboAudUser, "All users", reg.Select(u => (u, u)).Concat(Db.AuditUsers().Where(u => !reg.Contains(u)).Select(u => (u == "-" ? "(no user)" : u + " (former user)", u))));
    }

    // ---------- Order History ----------
    OrderFilter CurOrderFilter() => new() { Type = Val(cboOrdType), Payment = Val(cboOrdPay), Category = Val(cboOrdItem), Status = Val(cboOrdStatus), Search = txtOrdSearch.Text.Trim(), From = DateOf(dtpOrdFrom), To = DateOf(dtpOrdTo), Sort = cboOrdSort.Text };
    void ClearOrderFilters() {
        filterBusy = true; ordTimer.Stop(); txtOrdSearch.Clear();
        foreach (var c in new[] { cboOrdType, cboOrdPay, cboOrdItem, cboOrdStatus, cboOrdSort }) c.SelectedIndex = 0;
        dtpOrdFrom.Checked = false; dtpOrdTo.Checked = false; filterBusy = false; Run(LoadHist);
    }
    void LoadHist() {
        if (ordBar == null) return;   // toolbar not built yet
        var f = CurOrderFilter(); var chips = new List<(string Text, Action Clear)>();
        void Pick(string cap, ComboBox c) { if (c.SelectedIndex > 0) chips.Add(($"{cap}: {c.Text}", () => ResetThen(() => c.SelectedIndex = 0, LoadHist))); }
        Pick("Type", cboOrdType); Pick("Payment", cboOrdPay); Pick("Item type", cboOrdItem); Pick("Status", cboOrdStatus);
        if (!string.IsNullOrEmpty(f.Search)) chips.Add(($"Search: “{f.Search}”", () => ResetThen(txtOrdSearch.Clear, LoadHist)));
        if (f.From != null) chips.Add(($"From {f.From:yyyy-MM-dd}", () => ResetThen(() => dtpOrdFrom.Checked = false, LoadHist)));
        if (f.To != null) chips.Add(($"To {f.To:yyyy-MM-dd}", () => ResetThen(() => dtpOrdTo.Checked = false, LoadHist)));
        ShowChips(ordBar, chips);

        if (f.From > f.To) {   // invalid range: tell the person instead of showing a misleading empty table
            lblOrdStatus.ForeColor = Danger; lblOrdStatus.Text = "⚠ The start date is after the end date."; lblOrdEmpty.Visible = false; gridHistory.DataSource = null; return;
        }
        var (rows, matched, total) = Db.QueryOrders(f);
        gridHistory.DataSource = rows.Select(o => new { o.Id, Order = $"#{o.Number:000}", Date = o.Time.ToString("yyyy-MM-dd HH:mm"), o.Type, o.Payment, o.Cashier, Items = UI.Summary(o), o.Total, o.Status }).ToList();
        gridHistory.Columns["Id"]!.Visible = false;

        bool none = rows.Count == 0;
        lblOrdEmpty.Text = chips.Count == 0 ? "There are no orders yet." : "No orders match the selected filters."; lblOrdEmpty.Visible = none; if (none) lblOrdEmpty.BringToFront();
        lblOrdStatus.ForeColor = none ? Danger : Slate;
        lblOrdStatus.Text = none ? lblOrdEmpty.Text
            : $"Showing {rows.Count:N0} of {total:N0} orders" + (matched > rows.Count ? $"  •  {matched:N0} match, first {rows.Count:N0} shown" : "") + (chips.Count > 0 ? $"  •  {chips.Count} filter{(chips.Count == 1 ? "" : "s")} active" : "");
    }

    // ---------- Audit Log ----------
    AuditFilter CurAuditFilter() => new() { Action = Val(cboAudAction), User = Val(cboAudUser), Search = txtAudSearch.Text.Trim(), From = DateOf(dtpAudFrom), To = DateOf(dtpAudTo), Sort = cboAudSort.Text };
    void ClearAuditFilters() {
        filterBusy = true; audTimer.Stop(); txtAudSearch.Clear();
        foreach (var c in new[] { cboAudAction, cboAudUser, cboAudSort }) c.SelectedIndex = 0;
        dtpAudFrom.Checked = false; dtpAudTo.Checked = false; filterBusy = false; Run(LoadAudit);
    }
    void LoadAudit() {
        if (audBar == null) return;
        var f = CurAuditFilter(); var chips = new List<(string Text, Action Clear)>();
        if (cboAudAction.SelectedIndex > 0) chips.Add(($"Activity: {cboAudAction.Text}", () => ResetThen(() => cboAudAction.SelectedIndex = 0, LoadAudit)));
        if (cboAudUser.SelectedIndex > 0) chips.Add(($"User: {cboAudUser.Text}", () => ResetThen(() => cboAudUser.SelectedIndex = 0, LoadAudit)));
        if (!string.IsNullOrEmpty(f.Search)) chips.Add(($"Search: “{f.Search}”", () => ResetThen(txtAudSearch.Clear, LoadAudit)));
        if (f.From != null) chips.Add(($"From {f.From:yyyy-MM-dd}", () => ResetThen(() => dtpAudFrom.Checked = false, LoadAudit)));
        if (f.To != null) chips.Add(($"To {f.To:yyyy-MM-dd}", () => ResetThen(() => dtpAudTo.Checked = false, LoadAudit)));
        ShowChips(audBar, chips);

        if (f.From > f.To) {
            lblAudStatus.ForeColor = Danger; lblAudStatus.Text = "⚠ The start date is after the end date."; lblAudEmpty.Visible = false; gridAudit.DataSource = null; return;
        }
        var (rows, matched, total) = Db.QueryLogs(f);
        gridAudit.DataSource = rows;

        bool none = rows.Count == 0;
        lblAudEmpty.Text = chips.Count == 0 ? "No activity has been recorded yet." : "No activity matches the selected filters."; lblAudEmpty.Visible = none; if (none) lblAudEmpty.BringToFront();
        lblAudStatus.ForeColor = none ? Danger : Slate;
        lblAudStatus.Text = none ? lblAudEmpty.Text
            : $"Showing {rows.Count:N0} of {total:N0} activities" + (f.User != null ? $" by {cboAudUser.Text}" : "") + (matched > rows.Count ? $"  •  {matched:N0} match, first {rows.Count:N0} shown" : "") + (chips.Count > 0 ? $"  •  {chips.Count} filter{(chips.Count == 1 ? "" : "s")} active" : "");
    }
}
