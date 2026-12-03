﻿namespace KioskSystem;

public partial class UserForm : Form {
    public UserForm() { InitializeComponent(); }
    public string Username => txtUsername.Text.Trim();
    public string Password => txtPassword.Text;
    public string Role => cboRole.Text;
    public void EditMode(User u) { Text = "Edit User"; txtUsername.Text = u.Username; cboRole.Text = u.Role; txtPassword.Enabled = false; lblPassword.Text = "Password (use Reset Password to change)"; }
    private void btnSave_Click(object? sender, EventArgs e) {
        if (Username == "" || (txtPassword.Enabled && Password.Length < 6)) { MessageBox.Show("Username is required and the password needs 6+ characters."); return; }
        DialogResult = DialogResult.OK;
    }
}
