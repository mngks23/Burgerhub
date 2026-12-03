namespace KioskSystem;

public partial class CashierForm : Form {
    string? selId; bool loading;
    public CashierForm() { InitializeComponent(); LoadPending(); }

    void LoadPending() {
        try {
            loading = true; Db.ExpireUnpaid(30);   // unpaid for 30 min => cancelled, stock returned
            var list = Db.PendingOrders();
            gridPending.DataSource = list.Select(o => new { o.Id, Order = $"#{o.Number:000}", Time = o.Time.ToString("HH:mm"), o.Type, Items = UI.Summary(o), o.Total }).ToList();
            gridPending.Columns["Id"]!.Visible = false; lblPendTitle.Text = $"Awaiting payment: {list.Count}";
            gridPending.ClearSelection();
            foreach (DataGridViewRow r in gridPending.Rows) if ((string)r.Cells["Id"].Value == selId) { r.Selected = true; gridPending.CurrentCell = r.Cells[1]; }
        } catch (Exception e) { Text = "Cashier – DB error: " + e.Message; }
        finally { loading = false; }
        ShowDetail();
    }
    string? CurId() => gridPending.CurrentRow?.Selected == true ? gridPending.CurrentRow.Cells["Id"].Value as string : null;
    void ShowDetail() {
        var id = CurId(); var o = id == null ? null : Db.GetOrder(id);
        if (o == null) { lblDetail.Text = "Select an order to see its details."; return; }
        selId = id;
        lblDetail.Text = $"ORDER #{o.Number:000}   ({o.Type})\n{o.Time:t}\n\n{string.Join("\n", o.Lines.Select(l => $"{l.Qty}x {l.Name} {l.Options}   ₱{l.Total:N2}"))}\n\nTOTAL: ₱{o.Total:N2}";
    }
    private void gridPending_SelectionChanged(object? sender, EventArgs e) { if (!loading) ShowDetail(); }
    private void timerPending_Tick(object? sender, EventArgs e) => LoadPending();
    private void btnRefreshPending_Click(object? sender, EventArgs e) => LoadPending();

    private void btnFind_Click(object? sender, EventArgs e) {
        if (!int.TryParse(txtOrderNo.Text.Trim().TrimStart('#'), out var n)) return;
        foreach (DataGridViewRow r in gridPending.Rows)
            if ((string)r.Cells["Order"].Value == $"#{n:000}") { gridPending.ClearSelection(); r.Selected = true; gridPending.CurrentCell = r.Cells[1]; return; }
        MessageBox.Show("No unpaid order with that number.");
    }
    private void btnTakePayment_Click(object? sender, EventArgs e) {
        var id = CurId(); var o = id == null ? null : Db.GetOrder(id); if (o == null) { MessageBox.Show("Select an order first."); return; }
        using var f = new PaymentForm(); f.Setup(o.Total); if (f.ShowDialog(this) != DialogResult.OK) return;
        if (!Db.PayOrder(o.Id!, f.Method, f.Paid)) MessageBox.Show("This order is no longer awaiting payment.");
        else if (MessageBox.Show($"Payment received.\nOrder #{o.Number:000} was sent to the kitchen.\n\nChange: ₱{f.Paid - o.Total:N2}\n\nPrint the receipt?", "Paid", MessageBoxButtons.YesNo) == DialogResult.Yes)
            Receipt.Offer(this, Db.GetOrder(o.Id!) ?? o, f.Paid);
        selId = null; LoadPending();
    }
    private void btnCancelPending_Click(object? sender, EventArgs e) {
        var id = CurId(); if (id == null) return;
        if (MessageBox.Show("Cancel this order and return its items to stock?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { Db.Cancel(id); selId = null; LoadPending(); }
    }
    private void btnNewWalkIn_Click(object? sender, EventArgs e) => new KioskForm().Show();
}
