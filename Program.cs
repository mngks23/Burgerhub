﻿namespace KioskSystem;

static class Program {
    [STAThread] static void Main() {
        ApplicationConfiguration.Initialize();
        try { Db.Connect(); }
        catch (Exception e) {
            MessageBox.Show("Cannot connect to MongoDB.\n\nStart MongoDB (default mongodb://localhost:27017) or set the MONGO_URI environment variable.\n\n" + e.Message, "Database error"); return;
        }
        for (int n = 0; n < 3 && Session.User == null; n++) {
            using var f = new LoginForm(); if (f.ShowDialog() != DialogResult.OK) return;
            Session.User = Db.Login(f.Username, f.Password);
            if (Session.User == null) MessageBox.Show("Invalid username or password.");
        }
        if (Session.User == null) return;
        Db.Log("LOGIN", Session.User.Username);
        // Admins land on the dashboard; cashier/kitchen staff get the simple launcher.
        Application.Run(Session.User.Role == "Admin" ? new AdminForm() : new LauncherForm());
    }
}
