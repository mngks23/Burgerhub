﻿using System.Text;
namespace KioskSystem;

public partial class AdminForm : Form {
    Button[] nav = Array.Empty<Button>();
    public AdminForm() {
        InitializeComponent();
        nav = new[] { btnNavDash, btnNavOrders, btnNavMenu, btnNavReports, btnNavStaff, btnNavAudit };
        lblUser.Text = $"👤 {Session.User!.Username} ({Session.User.Role})";
        InitFilters(); Highlight(); RefreshAll();
    }

    static void Run(Action a) { try { a(); } catch (Exception e) { MessageBox.Show(e.Message); } }
    void RefreshAll() => Run(() => { LoadDash(); RefreshFilterOptions(); LoadHist(); Report(); LoadMenu(); LoadStaff(); LoadAudit(); });
    void Highlight() { for (int k = 0; k < nav.Length; k++) nav[k].BackColor = k == tabs.SelectedIndex ? Color.FromArgb(234, 88, 12) : Color.FromArgb(30, 41, 59); }
    private void tabs_SelectedIndexChanged(object? sender, EventArgs e) { if (nav.Length == 0) return; Highlight(); RefreshAll(); }

    // ---- sidebar ----
    private void btnNavDash_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 0;
    private void btnNavOrders_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 1;
    private void btnNavMenu_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 2;
    private void btnNavReports_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 3;
    private void btnNavStaff_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 4;
    private void btnNavAudit_Click(object? sender, EventArgs e) => tabs.SelectedIndex = 5;
    private void btnNavKiosk_Click(object? sender, EventArgs e) => new CustomerKioskForm().Show();
    private void btnNavCashier_Click(object? sender, EventArgs e) => new CashierForm().Show();
    private void btnNavKitchen_Click(object? sender, EventArgs e) => new KitchenForm().Show();
    private void btnNavClose_Click(object? sender, EventArgs e) => Close();

    // ---- orders ----
    private void dtpHistory_ValueChanged(object? sender, EventArgs e) => Run(LoadHist);
    private void btnRefreshHistory_Click(object? sender, EventArgs e) => Run(() => { RefreshFilterOptions(); LoadHist(); });
    // LoadHist() now lives in AdminForm.Filters.cs (same table, same columns, now filtered + sorted by the toolbar)
    private void btnViewOrder_Click(object? sender, EventArgs e) => Run(() => {
        if (gridHistory.CurrentRow == null) return;
        var o = Db.GetOrder((string)gridHistory.CurrentRow.Cells["Id"].Value); if (o == null) return;
        Receipt.Preview(this, o, o.Paid);   // view / reprint the receipt
    });
    private void btnCancelOrder_Click(object? sender, EventArgs e) => Run(() => {
        if (gridHistory.CurrentRow == null) return;
        if (MessageBox.Show("Cancel this order and return its items to stock?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        if (!Db.Cancel((string)gridHistory.CurrentRow.Cells["Id"].Value)) MessageBox.Show("Order is already cancelled.");
        RefreshAll();   // cancelled orders drop out of every total and chart
    });

    // ---- sales reports ----
    private void cboPeriod_SelectedIndexChanged(object? sender, EventArgs e) => Run(Report);
    private void dtpSales_ValueChanged(object? sender, EventArgs e) => Run(Report);
    private void dtpSalesTo_ValueChanged(object? sender, EventArgs e) => Run(Report);
    List<Order> InRange() {
        var d = dtpSales.Value.Date; DateTime a, b;
        if (cboPeriod.Text == "Daily") { a = d; b = d.AddDays(1); }
        else if (cboPeriod.Text == "Weekly") { a = d.AddDays(-(((int)d.DayOfWeek + 6) % 7)); b = a.AddDays(7); }
        else if (cboPeriod.Text == "Custom") { a = d; b = dtpSalesTo.Value.Date.AddDays(1); }
        else { a = new DateTime(d.Year, d.Month, 1); b = a.AddMonths(1); }
        return Db.Between(a, b);
    }
    void Report() {
        var os = InRange(); decimal sum = os.Sum(o => o.Total);
        lblSummary.Text = $"Transactions: {os.Count}     Total income: ₱{sum:N2}     Average order: ₱{(os.Count > 0 ? sum / os.Count : 0):N2}";
        gridSales.DataSource = os.SelectMany(o => o.Lines).GroupBy(l => l.Name)
            .Select(g => new { BestSellers = g.Key, Qty = g.Sum(l => l.Qty), Sales = g.Sum(l => l.Total) }).OrderByDescending(x => x.Qty).ToList();
        gridPayments.DataSource = os.GroupBy(o => o.Payment).Select(g => new { PaymentMethod = g.Key, Orders = g.Count(), Income = g.Sum(o => o.Total) }).OrderByDescending(x => x.Income).ToList();
    }
    private void btnExport_Click(object? sender, EventArgs e) => Run(() => {
        using var sf = new SaveFileDialog { Filter = "CSV (opens in Excel)|*.csv", FileName = $"sales_{cboPeriod.Text}_{dtpSales.Value:yyyyMMdd}.csv" };
        if (sf.ShowDialog() != DialogResult.OK) return;
        var sb = new StringBuilder("Order,DateTime,Type,Payment,Cashier,Items,Total\n");
        foreach (var o in InRange()) sb.AppendLine($"{o.Number},{o.Time:yyyy-MM-dd HH:mm},{o.Type},{o.Payment},{o.Cashier},\"{UI.Summary(o)}\",{o.Total}");
        File.WriteAllText(sf.FileName, sb.ToString(), new UTF8Encoding(true)); MessageBox.Show("Exported.");
    });

    // ---- menu & inventory ----
    private void chkLowOnly_CheckedChanged(object? sender, EventArgs e) => Run(LoadMenu);
    void LoadMenu() {
        var list = Db.GetMenu(true); if (chkLowOnly.Checked) list = list.Where(i => i.Stock <= LowStock).ToList();
        gridMenu.DataSource = list; gridMenu.Columns["Id"]!.Visible = false;
        foreach (DataGridViewRow r in gridMenu.Rows)
            if (r.DataBoundItem is Item it) r.DefaultCellStyle.BackColor = it.Stock <= 0 ? Color.MistyRose : it.Stock <= LowStock ? Color.LightYellow : Color.White;
    }
    Item? Cur() => gridMenu.CurrentRow?.DataBoundItem as Item;
    private void btnAddItem_Click(object? sender, EventArgs e) => Run(() => {
        using var f = new ItemForm(); f.Text = "New Item"; if (f.ShowDialog(this) != DialogResult.OK) return;
        var i = new Item(); f.Apply(i); Db.SaveItem(i); RefreshAll();
    });
    private void btnEditItem_Click(object? sender, EventArgs e) => Run(() => {
        var i = Cur(); if (i == null) return;
        using var f = new ItemForm(); f.LoadItem(i); if (f.ShowDialog(this) != DialogResult.OK) return;
        f.Apply(i); Db.SaveItem(i); RefreshAll();
    });
    private void btnAddStock_Click(object? sender, EventArgs e) => Run(() => {
        var i = Cur(); if (i == null) return;
        using var f = new PromptForm(); f.Setup("Add Stock", $"{i.Name} (now {i.Stock}) – quantity to add (negative removes)", "50");
        if (f.ShowDialog(this) == DialogResult.OK && int.TryParse(f.Value, out var n)) { Db.AddStock(i.Id!, n); RefreshAll(); }
    });
    private void btnToggle_Click(object? sender, EventArgs e) => Run(() => { var i = Cur(); if (i == null) return; i.Available = !i.Available; Db.SaveItem(i); RefreshAll(); });
    private void btnDeleteItem_Click(object? sender, EventArgs e) => Run(() => {
        var i = Cur(); if (i != null && MessageBox.Show($"Delete {i.Name}?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { Db.DeleteItem(i.Id!); RefreshAll(); }
    });

    // ---- staff ----
    void LoadStaff() { gridStaff.DataSource = Db.GetUsers().Select(u => new { u.Id, u.Username, u.Role }).ToList(); gridStaff.Columns["Id"]!.Visible = false; }
    string? UserId() => gridStaff.CurrentRow?.Cells["Id"].Value as string;
    private void btnAddUser_Click(object? sender, EventArgs e) => Run(() => {
        using var f = new UserForm(); if (f.ShowDialog(this) != DialogResult.OK) return;
        Db.CreateUser(f.Username, f.Password, f.Role); Db.Log("USER_ADD", f.Username); LoadStaff();
    });
    private void btnEditUser_Click(object? sender, EventArgs e) => Run(() => {
        var id = UserId(); if (id == null) return; var u = Db.GetUsers().FirstOrDefault(x => x.Id == id); if (u == null) return;
        using var f = new UserForm(); f.EditMode(u); if (f.ShowDialog(this) != DialogResult.OK) return;
        if (id == Session.User!.Id && f.Role != "Admin") { MessageBox.Show("You can't remove your own Admin role."); return; }
        Db.UpdateUser(id, f.Username, f.Role); LoadStaff();
    });
    private void btnResetPw_Click(object? sender, EventArgs e) => Run(() => {
        var id = UserId(); if (id == null) return;
        using var f = new PromptForm(); f.Setup("Reset Password", "New password (min 6 characters)", "", true);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        if (f.Value.Length < 6) MessageBox.Show("Min 6 characters."); else { Db.ResetPw(id, f.Value); MessageBox.Show("Password updated."); }
    });
    private void btnDeleteUser_Click(object? sender, EventArgs e) => Run(() => {
        var id = UserId(); if (id == null) return;
        if (id == Session.User!.Id) { MessageBox.Show("You can't delete your own account."); return; }
        if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { Db.DeleteUser(id); LoadStaff(); }
    });
}
