namespace KioskSystem;

public partial class LauncherForm : Form {
    public LauncherForm() {
        InitializeComponent();
        var role = Session.User!.Role;
        lblUser.Text = $"Logged in: {Session.User.Username} ({role})";
        btnCustomer.Enabled = btnCashier.Enabled = role is "Admin" or "Cashier";
        btnAdmin.Enabled = role == "Admin";
    }
    private void btnCustomer_Click(object? sender, EventArgs e) => new CustomerKioskForm().Show();
    private void btnCashier_Click(object? sender, EventArgs e) => new CashierForm().Show();
    private void btnKitchen_Click(object? sender, EventArgs e) => new KitchenForm().Show();
    private void btnAdmin_Click(object? sender, EventArgs e) => new AdminForm().Show();
}
