﻿﻿namespace KioskSystem;

public partial class OptionsForm : Form {
    public OptionsForm() { InitializeComponent(); }
    public void Setup(string item, string[] options, bool big = false) {
        Text = item; lblItem.Text = item; clbOptions.Items.AddRange(options);
        if (big) { Scale(new SizeF(1.7f, 1.7f)); clbOptions.Font = new Font("Segoe UI", 16); clbOptions.ItemHeight = 44; }
    }
    public IEnumerable<int> Checked => clbOptions.CheckedIndices.Cast<int>();
    public int Qty => (int)nudQty.Value;
}
