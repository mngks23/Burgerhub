﻿﻿namespace KioskSystem;

public partial class PaymentForm : Form {
    decimal total;
    public PaymentForm() { InitializeComponent(); }
    public void Setup(decimal t) { total = t; lblTotal.Text = $"Total: ₱{t:N2}"; btnPay.Text = $"PAY ₱{t:N2}"; txtCash.Text = t.ToString("0.00"); }
    public string Method => cboPayment.Text;
    public decimal Paid => Method == "Cash" && decimal.TryParse(txtCash.Text, out var p) ? p : total;
    private void cboPayment_SelectedIndexChanged(object? sender, EventArgs e) { txtCash.Enabled = Method == "Cash"; txtCash_TextChanged(sender, e); }
    private void txtCash_TextChanged(object? sender, EventArgs e) => lblChange.Text = Method == "Cash" ? $"Change: ₱{Math.Max(0, Paid - total):N2}" : "Change: ₱0.00";
    private void btnPay_Click(object? sender, EventArgs e) {
        if (Method == "Cash" && Paid < total) { MessageBox.Show("Insufficient cash."); return; }
        DialogResult = DialogResult.OK;
    }
}
