﻿﻿namespace KioskSystem;

public partial class KitchenForm : Form {
    public KitchenForm() { InitializeComponent(); LoadOrders(); }
    private void timerRefresh_Tick(object? sender, EventArgs e) => LoadOrders();   // polls MongoDB every 2s

    void LoadOrders() {
        try {
            string? sel = lvOrders.SelectedItems.Count > 0 ? (string)lvOrders.SelectedItems[0].Tag! : null;
            var list = Db.ActiveOrders();
            lvOrders.BeginUpdate(); lvOrders.Items.Clear();
            foreach (var o in list) {
                var r = new ListViewItem(new[] { $"#{o.Number:000}", o.Time.ToString("HH:mm"), o.Type, UI.Summary(o), o.Status }) { Tag = o.Id };
                r.BackColor = o.Status == "Ready" ? Color.LightGreen : Color.LightYellow; r.Selected = o.Id == sel; lvOrders.Items.Add(r);
            }
            lvOrders.EndUpdate();
        } catch (Exception e) { Text = "Kitchen Display – DB error: " + e.Message; }
    }
    void SetStatus(string s) { if (lvOrders.SelectedItems.Count == 0) return; Db.SetStatus((string)lvOrders.SelectedItems[0].Tag!, s); LoadOrders(); }
    private void btnReady_Click(object? sender, EventArgs e) => SetStatus("Ready");
    private void btnServed_Click(object? sender, EventArgs e) => SetStatus("Served");
}
