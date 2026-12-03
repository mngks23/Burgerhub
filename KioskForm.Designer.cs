﻿#nullable disable
namespace KioskSystem
{
    partial class KioskForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.flowItems = new System.Windows.Forms.FlowLayoutPanel();
            this.flowCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCart = new System.Windows.Forms.Panel();
            this.lstCart = new System.Windows.Forms.ListBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnTileTemplate = new System.Windows.Forms.Button();
            this.btnCategoryTemplate = new System.Windows.Forms.Button();
            this.pnlCart.SuspendLayout();
            this.flowActions.SuspendLayout();
            this.SuspendLayout();
            // flowItems
            this.flowItems.AutoScroll = true;
            this.flowItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowItems.Padding = new System.Windows.Forms.Padding(8);
            this.flowItems.Size = new System.Drawing.Size(800, 500);
            this.flowItems.Name = "flowItems";
            // flowCategories
            this.flowCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCategories.Padding = new System.Windows.Forms.Padding(8);
            this.flowCategories.Size = new System.Drawing.Size(1200, 70);
            this.flowCategories.Name = "flowCategories";
            // pnlCart
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCart.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCart.Size = new System.Drawing.Size(380, 700);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Controls.Add(this.lstCart);
            this.pnlCart.Controls.Add(this.lblTotal);
            this.pnlCart.Controls.Add(this.flowActions);
            // lstCart
            this.lstCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstCart.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstCart.FormattingEnabled = true;
            this.lstCart.IntegralHeight = false;
            this.lstCart.Size = new System.Drawing.Size(364, 300);
            this.lstCart.Name = "lstCart";
            // lblTotal
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Size = new System.Drawing.Size(364, 50);
            this.lblTotal.Text = "Total: ₱0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotal.Name = "lblTotal";
            // flowActions
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowActions.Size = new System.Drawing.Size(364, 200);
            this.flowActions.Name = "flowActions";
            this.flowActions.Controls.Add(this.btnCheckout);
            this.flowActions.Controls.Add(this.btnRemove);
            this.flowActions.Controls.Add(this.btnCancelOrder);
            // btnCheckout
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCheckout.Size = new System.Drawing.Size(350, 70);
            this.btnCheckout.Text = "✔ CHECKOUT";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(5);
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // btnRemove
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRemove.Size = new System.Drawing.Size(350, 45);
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Margin = new System.Windows.Forms.Padding(5);
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // btnCancelOrder
            this.btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancelOrder.Size = new System.Drawing.Size(350, 45);
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Margin = new System.Windows.Forms.Padding(5);
            this.btnCancelOrder.FlatAppearance.BorderSize = 0;
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // lblHeader
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Size = new System.Drawing.Size(1200, 60);
            this.lblHeader.Text = "🍔 BURGER HUB — Touch to Order";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHeader.Name = "lblHeader";
            // btnTileTemplate
            this.btnTileTemplate.BackColor = System.Drawing.Color.White;
            this.btnTileTemplate.ForeColor = System.Drawing.Color.Black;
            this.btnTileTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTileTemplate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTileTemplate.Size = new System.Drawing.Size(230, 270);
            this.btnTileTemplate.Text = "🍔\nMenu Item\n₱0";
            this.btnTileTemplate.UseVisualStyleBackColor = false;
            this.btnTileTemplate.Location = new System.Drawing.Point(15, 15);
            this.btnTileTemplate.Visible = false;
            this.btnTileTemplate.FlatAppearance.BorderSize = 0;
            this.btnTileTemplate.Name = "btnTileTemplate";
            // btnCategoryTemplate
            this.btnCategoryTemplate.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.btnCategoryTemplate.ForeColor = System.Drawing.Color.White;
            this.btnCategoryTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryTemplate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCategoryTemplate.Size = new System.Drawing.Size(170, 64);
            this.btnCategoryTemplate.Text = "Category";
            this.btnCategoryTemplate.UseVisualStyleBackColor = false;
            this.btnCategoryTemplate.Location = new System.Drawing.Point(260, 15);
            this.btnCategoryTemplate.Visible = false;
            this.btnCategoryTemplate.FlatAppearance.BorderSize = 0;
            this.btnCategoryTemplate.Name = "btnCategoryTemplate";
            // KioskForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Cashier – New Walk-in Order";
            this.Name = "KioskForm";
            this.Controls.Add(this.flowItems);
            this.Controls.Add(this.flowCategories);
            this.Controls.Add(this.pnlCart);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnTileTemplate);
            this.Controls.Add(this.btnCategoryTemplate);
            this.Shown += new System.EventHandler(this.KioskForm_Shown);
            this.pnlCart.ResumeLayout(false);
            this.pnlCart.PerformLayout();
            this.flowActions.ResumeLayout(false);
            this.flowActions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowItems;
        private System.Windows.Forms.FlowLayoutPanel flowCategories;
        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.ListBox lstCart;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.FlowLayoutPanel flowActions;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnTileTemplate;
        private System.Windows.Forms.Button btnCategoryTemplate;
    }
}
