namespace KioskSystem;

public partial class ItemForm : Form {
    byte[]? newPhoto; bool cleared;
    public ItemForm() { InitializeComponent(); }
    public void LoadItem(Item i) {
        Text = "Edit Item"; txtName.Text = i.Name; cboCategory.Text = i.Category; nudPrice.Value = Math.Min(i.Price, nudPrice.Maximum);
        txtEmoji.Text = i.Emoji; nudStock.Value = Math.Min(i.Stock, (int)nudStock.Maximum); chkAvailable.Checked = i.Available; pbPhoto.Image = Photos.Load(i);
    }
    public void Apply(Item i) {
        i.Name = txtName.Text.Trim(); i.Category = cboCategory.Text.Trim(); i.Price = nudPrice.Value;
        i.Emoji = txtEmoji.Text.Trim(); i.Stock = (int)nudStock.Value; i.Available = chkAvailable.Checked;
        if (newPhoto != null) i.Photo = newPhoto; else if (cleared) i.Photo = null;
    }
    private void btnBrowse_Click(object? sender, EventArgs e) {
        using var ofd = new OpenFileDialog { Filter = "Pictures|*.jpg;*.jpeg;*.png;*.bmp;*.gif", Title = "Choose a food photo" };
        if (ofd.ShowDialog(this) != DialogResult.OK) return;
        try { newPhoto = Photos.Import(ofd.FileName); cleared = false; pbPhoto.Image = Photos.Decode(newPhoto); }
        catch { MessageBox.Show("That file couldn't be read as a picture."); }
    }
    private void btnClearPhoto_Click(object? sender, EventArgs e) { newPhoto = null; cleared = true; pbPhoto.Image = null; }
    private void btnSave_Click(object? sender, EventArgs e) {
        if (txtName.Text.Trim() == "" || cboCategory.Text.Trim() == "") { MessageBox.Show("Name and category are required."); return; }
        DialogResult = DialogResult.OK;
    }
}
