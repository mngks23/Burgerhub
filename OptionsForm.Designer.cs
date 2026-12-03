﻿#nullable disable
namespace KioskSystem
{
    partial class OptionsForm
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
            this.lblItem = new System.Windows.Forms.Label();
            this.clbOptions = new System.Windows.Forms.CheckedListBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();
            // lblItem
            this.lblItem.AutoSize = true;
            this.lblItem.Location = new System.Drawing.Point(15, 10);
            this.lblItem.Text = "Item";
            this.lblItem.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblItem.Name = "lblItem";
            // clbOptions
            this.clbOptions.CheckOnClick = true;
            this.clbOptions.Location = new System.Drawing.Point(15, 45);
            this.clbOptions.Size = new System.Drawing.Size(310, 170);
            this.clbOptions.Name = "clbOptions";
            // lblQty
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(15, 230);
            this.lblQty.Text = "Quantity";
            this.lblQty.Name = "lblQty";
            // nudQty
            this.nudQty.Location = new System.Drawing.Point(100, 226);
            this.nudQty.Size = new System.Drawing.Size(70, 27);
            this.nudQty.DecimalPlaces = 0;
            this.nudQty.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.nudQty.Maximum = new decimal(new int[] {20, 0, 0, 0});
            this.nudQty.Value = new decimal(new int[] {1, 0, 0, 0});
            this.nudQty.Name = "nudQty";
            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAdd.Size = new System.Drawing.Size(200, 50);
            this.btnAdd.Text = "Add to Order";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Location = new System.Drawing.Point(15, 268);
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Name = "btnAdd";
            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.Size = new System.Drawing.Size(100, 50);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(225, 268);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            // OptionsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(340, 335);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customize";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.AcceptButton = this.btnAdd;
            this.CancelButton = this.btnCancel;
            this.Name = "OptionsForm";
            this.Controls.Add(this.lblItem);
            this.Controls.Add(this.clbOptions);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.nudQty);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnCancel);
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.CheckedListBox clbOptions;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnCancel;
    }
}
