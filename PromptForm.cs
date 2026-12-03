﻿﻿namespace KioskSystem;

public partial class PromptForm : Form {
    public PromptForm() { InitializeComponent(); }
    public void Setup(string title, string prompt, string def = "", bool password = false) { Text = title; lblPrompt.Text = prompt; txtValue.Text = def; txtValue.UseSystemPasswordChar = password; }
    public string Value => txtValue.Text.Trim();
}
