﻿﻿namespace KioskSystem;

public partial class KioskForm : Form {
    string cat = "Burgers", type = "Dine In";
    readonly List<Line> cart = new();
    List<Item> menu = new();

    internal static readonly Dictionary<string, (string N, decimal P)[]> Opts = new() {
        ["Burgers"] = new[] { ("Extra Cheese", 15m), ("Bacon", 25m), ("Extra Patty", 40m), ("No Onions", 0m), ("No Pickles", 0m) },
        ["Chicken"] = new[] { ("Spicy", 0m), ("Extra Gravy", 10m), ("Extra Dip", 8m) },
        ["Sides"] = new[] { ("Large Size", 20m), ("Cheese Dip", 12m) },
        ["Drinks"] = new[] { ("Large Size", 15m), ("No Ice", 0m), ("Less Sugar", 0m) },
        ["Desserts"] = new[] { ("Extra Topping", 10m) },
        ["Combos"] = new[] { ("Upsize Fries & Drink", 25m), ("Extra Cheese", 15m) },
    };

    public KioskForm() {
        InitializeComponent();
        var cats = Db.GetMenu().Select(i => i.Category).Distinct().ToList();
        if (cats.Count > 0) cat = cats[0];
        foreach (var c in cats) { var n = c; flowCategories.Controls.Add(Clone(btnCategoryTemplate, n, (_, _) => { cat = n; LoadTiles(); })); }
    }

    // Runtime buttons copy their look from the hidden template buttons, so you can restyle them in the designer.
    static Button Clone(Button t, string text, EventHandler on) {
        var b = new Button { Text = text, Size = t.Size, BackColor = t.BackColor, ForeColor = t.ForeColor, Font = t.Font, FlatStyle = t.FlatStyle, Margin = t.Margin, UseVisualStyleBackColor = false };
        b.FlatAppearance.BorderSize = t.FlatAppearance.BorderSize; b.FlatAppearance.BorderColor = t.FlatAppearance.BorderColor; b.Click += on; return b;
    }

    private void KioskForm_Shown(object? sender, EventArgs e) { AskType(); LoadTiles(); Redraw(); }
    void AskType() => type = MessageBox.Show("Dine In?  (Yes = Dine In, No = Take Out)", "Welcome!", MessageBoxButtons.YesNo) == DialogResult.Yes ? "Dine In" : "Take Out";

    void LoadTiles() {
        menu = Db.GetMenu(); Photos.ClearControls(flowItems);
        foreach (var it in menu.Where(i => i.Category == cat)) {
            var i = it; var b = Photos.TileButton(btnTileTemplate, i); b.Click += (_, _) => { if (i.Stock > 0) AddToCart(i); }; flowItems.Controls.Add(b);
        }
    }

    void AddToCart(Item it) {
        var opts = Opts.TryGetValue(it.Category, out var o) ? o : Array.Empty<(string N, decimal P)>();
        using var f = new OptionsForm(); f.Setup(it.Name, opts.Select(x => $"{x.N}  (+₱{x.P:0})").ToArray());
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var sel = f.Checked.Select(i => opts[i]).ToList();
        cart.Add(new Line { Name = it.Name, Options = sel.Count > 0 ? "(" + string.Join(", ", sel.Select(s => s.N)) + ")" : "", Price = it.Price + sel.Sum(s => s.P), Qty = f.Qty });
        Redraw();
    }

    void Redraw() {
        lstCart.Items.Clear();
        foreach (var l in cart) lstCart.Items.Add($"{l.Qty}x {l.Name} {l.Options}  ₱{l.Total:0}");
        lblTotal.Text = $"Total: ₱{cart.Sum(l => l.Total):N2}";
    }

    private void btnRemove_Click(object? sender, EventArgs e) { if (lstCart.SelectedIndex >= 0) { cart.RemoveAt(lstCart.SelectedIndex); Redraw(); } }
    private void btnCancelOrder_Click(object? sender, EventArgs e) { cart.Clear(); Redraw(); }

    private void btnCheckout_Click(object? sender, EventArgs e) {
        if (cart.Count == 0) { MessageBox.Show("Your order is empty."); return; }
        decimal t = cart.Sum(l => l.Total);
        using var f = new PaymentForm(); f.Setup(t);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var o = new Order { Type = type, Payment = f.Method, Lines = new List<Line>(cart), Total = t, Paid = f.Paid, Cashier = Session.User?.Username ?? "kiosk" };
        var err = Db.PlaceOrder(o); if (err != null) { MessageBox.Show(err); LoadTiles(); return; }   // saves to MongoDB; kitchen picks it up
        Receipt.Offer(this, o, f.Paid);   // real printable receipt (preview + Print button)
        cart.Clear(); Redraw(); LoadTiles(); AskType();
    }
}
