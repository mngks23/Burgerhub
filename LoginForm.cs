﻿﻿namespace KioskSystem;

public partial class LoginForm : Form {
    public LoginForm() { InitializeComponent(); }
    public string Username => txtUsername.Text.Trim();
    public string Password => txtPassword.Text;
}
