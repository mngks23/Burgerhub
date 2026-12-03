﻿#nullable disable
namespace KioskSystem
{
    partial class ItemForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblEmoji = new System.Windows.Forms.Label();
            this.txtEmoji = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.lblPhoto = new System.Windows.Forms.Label();
            this.pbPhoto = new System.Windows.Forms.PictureBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnClearPhoto = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoto)).BeginInit();
            this.SuspendLayout();
            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 10);
            this.lblName.Text = "Name";
            this.lblName.Name = "lblName";
            // txtName
            this.txtName.Location = new System.Drawing.Point(15, 32);
            this.txtName.Size = new System.Drawing.Size(310, 27);
            this.txtName.Name = "txtName";
            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(15, 65);
            this.lblCategory.Text = "Category";
            this.lblCategory.Name = "lblCategory";
            // cboCategory
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboCategory.Location = new System.Drawing.Point(15, 87);
            this.cboCategory.Size = new System.Drawing.Size(310, 29);
            this.cboCategory.Items.AddRange(new object[] { "Burgers", "Chicken", "Sides", "Drinks", "Desserts", "Combos" });
            this.cboCategory.Name = "cboCategory";
            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(15, 120);
            this.lblPrice.Text = "Price (₱)";
            this.lblPrice.Name = "lblPrice";
            // nudPrice
            this.nudPrice.Location = new System.Drawing.Point(15, 142);
            this.nudPrice.Size = new System.Drawing.Size(150, 27);
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudPrice.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.nudPrice.Value = new decimal(new int[] {0, 0, 0, 0});
            this.nudPrice.Name = "nudPrice";
            // lblEmoji
            this.lblEmoji.AutoSize = true;
            this.lblEmoji.Location = new System.Drawing.Point(15, 175);
            this.lblEmoji.Text = "Emoji / icon (used when no photo)";
            this.lblEmoji.Name = "lblEmoji";
            // txtEmoji
            this.txtEmoji.Location = new System.Drawing.Point(15, 197);
            this.txtEmoji.Size = new System.Drawing.Size(310, 27);
            this.txtEmoji.Name = "txtEmoji";
            // lblStock
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(15, 230);
            this.lblStock.Text = "Stock";
            this.lblStock.Name = "lblStock";
            // nudStock
            this.nudStock.Location = new System.Drawing.Point(15, 252);
            this.nudStock.Size = new System.Drawing.Size(150, 27);
            this.nudStock.DecimalPlaces = 0;
            this.nudStock.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudStock.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.nudStock.Value = new decimal(new int[] {100, 0, 0, 0});
            this.nudStock.Name = "nudStock";
            // chkAvailable
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Checked = true;
            this.chkAvailable.Location = new System.Drawing.Point(15, 292);
            this.chkAvailable.Text = "Available on kiosk";
            this.chkAvailable.Name = "chkAvailable";
            // lblPhoto
            this.lblPhoto.AutoSize = true;
            this.lblPhoto.Location = new System.Drawing.Point(15, 325);
            this.lblPhoto.Text = "Photo";
            this.lblPhoto.Name = "lblPhoto";
            // pbPhoto
            this.pbPhoto.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pbPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPhoto.Location = new System.Drawing.Point(15, 348);
            this.pbPhoto.Size = new System.Drawing.Size(150, 105);
            this.pbPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPhoto.Name = "pbPhoto";
            // btnBrowse
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBrowse.Size = new System.Drawing.Size(150, 48);
            this.btnBrowse.Text = "Choose Photo…";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Location = new System.Drawing.Point(175, 348);
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // btnClearPhoto
            this.btnClearPhoto.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClearPhoto.ForeColor = System.Drawing.Color.White;
            this.btnClearPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearPhoto.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnClearPhoto.Size = new System.Drawing.Size(150, 48);
            this.btnClearPhoto.Text = "Remove Photo";
            this.btnClearPhoto.UseVisualStyleBackColor = false;
            this.btnClearPhoto.Location = new System.Drawing.Point(175, 405);
            this.btnClearPhoto.FlatAppearance.BorderSize = 0;
            this.btnClearPhoto.Name = "btnClearPhoto";
            this.btnClearPhoto.Click += new System.EventHandler(this.btnClearPhoto_Click);
            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Location = new System.Drawing.Point(15, 475);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.Size = new System.Drawing.Size(150, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(175, 475);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            // ItemForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(340, 530);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Menu Item";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.Name = "ItemForm";
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.nudPrice);
            this.Controls.Add(this.lblEmoji);
            this.Controls.Add(this.txtEmoji);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.nudStock);
            this.Controls.Add(this.chkAvailable);
            this.Controls.Add(this.lblPhoto);
            this.Controls.Add(this.pbPhoto);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.btnClearPhoto);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPhoto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblEmoji;
        private System.Windows.Forms.TextBox txtEmoji;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Label lblPhoto;
        private System.Windows.Forms.PictureBox pbPhoto;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnClearPhoto;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
