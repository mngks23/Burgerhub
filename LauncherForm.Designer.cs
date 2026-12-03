﻿#nullable disable
namespace KioskSystem
{
    partial class LauncherForm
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
            this.flowMain = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnCashier = new System.Windows.Forms.Button();
            this.btnKitchen = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.flowMain.SuspendLayout();
            this.SuspendLayout();
            // flowMain
            this.flowMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMain.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMain.Padding = new System.Windows.Forms.Padding(20);
            this.flowMain.Size = new System.Drawing.Size(364, 400);
            this.flowMain.Name = "flowMain";
            this.flowMain.Controls.Add(this.lblTitle);
            this.flowMain.Controls.Add(this.lblUser);
            this.flowMain.Controls.Add(this.btnCustomer);
            this.flowMain.Controls.Add(this.btnCashier);
            this.flowMain.Controls.Add(this.btnKitchen);
            this.flowMain.Controls.Add(this.btnAdmin);
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Text = "🍔 BURGER HUB";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Name = "lblTitle";
            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(0, 0);
            this.lblUser.Text = "Logged in:";
            this.lblUser.Name = "lblUser";
            // btnCustomer
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCustomer.Size = new System.Drawing.Size(320, 55);
            this.btnCustomer.Text = "🖥  Customer Kiosk";
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.Margin = new System.Windows.Forms.Padding(5);
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);
            // btnCashier
            this.btnCashier.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnCashier.ForeColor = System.Drawing.Color.White;
            this.btnCashier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCashier.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCashier.Size = new System.Drawing.Size(320, 55);
            this.btnCashier.Text = "💳  Cashier Station";
            this.btnCashier.UseVisualStyleBackColor = false;
            this.btnCashier.Margin = new System.Windows.Forms.Padding(5);
            this.btnCashier.FlatAppearance.BorderSize = 0;
            this.btnCashier.Name = "btnCashier";
            this.btnCashier.Click += new System.EventHandler(this.btnCashier_Click);
            // btnKitchen
            this.btnKitchen.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.btnKitchen.ForeColor = System.Drawing.Color.White;
            this.btnKitchen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitchen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnKitchen.Size = new System.Drawing.Size(320, 55);
            this.btnKitchen.Text = "👨‍🍳  Kitchen Display";
            this.btnKitchen.UseVisualStyleBackColor = false;
            this.btnKitchen.Margin = new System.Windows.Forms.Padding(5);
            this.btnKitchen.FlatAppearance.BorderSize = 0;
            this.btnKitchen.Name = "btnKitchen";
            this.btnKitchen.Click += new System.EventHandler(this.btnKitchen_Click);
            // btnAdmin
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAdmin.Size = new System.Drawing.Size(320, 55);
            this.btnAdmin.Text = "📊  Admin Panel";
            this.btnAdmin.UseVisualStyleBackColor = false;
            this.btnAdmin.Margin = new System.Windows.Forms.Padding(5);
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            // LauncherForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(364, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Burger Hub – Kiosk Management System";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Name = "LauncherForm";
            this.Controls.Add(this.flowMain);
            this.flowMain.ResumeLayout(false);
            this.flowMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnCashier;
        private System.Windows.Forms.Button btnKitchen;
        private System.Windows.Forms.Button btnAdmin;
    }
}
