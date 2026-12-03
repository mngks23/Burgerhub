﻿#nullable disable
namespace KioskSystem
{
    partial class PaymentForm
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
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cboPayment = new System.Windows.Forms.ComboBox();
            this.lblCash = new System.Windows.Forms.Label();
            this.txtCash = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(15, 10);
            this.lblTotal.Text = "Total: ₱0.00";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Name = "lblTotal";
            // lblMethod
            this.lblMethod.AutoSize = true;
            this.lblMethod.Location = new System.Drawing.Point(15, 60);
            this.lblMethod.Text = "Payment method";
            this.lblMethod.Name = "lblMethod";
            // cboPayment
            this.cboPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayment.Location = new System.Drawing.Point(15, 82);
            this.cboPayment.Size = new System.Drawing.Size(310, 29);
            this.cboPayment.Items.AddRange(new object[] { "Cash", "GCash", "Credit/Debit Card" });
            this.cboPayment.SelectedIndex = 0;
            this.cboPayment.Name = "cboPayment";
            this.cboPayment.SelectedIndexChanged += new System.EventHandler(this.cboPayment_SelectedIndexChanged);
            // lblCash
            this.lblCash.AutoSize = true;
            this.lblCash.Location = new System.Drawing.Point(15, 125);
            this.lblCash.Text = "Cash tendered (cash only)";
            this.lblCash.Name = "lblCash";
            // txtCash
            this.txtCash.Location = new System.Drawing.Point(15, 147);
            this.txtCash.Size = new System.Drawing.Size(310, 27);
            this.txtCash.Name = "txtCash";
            this.txtCash.TextChanged += new System.EventHandler(this.txtCash_TextChanged);
            // lblChange
            this.lblChange.AutoSize = true;
            this.lblChange.Location = new System.Drawing.Point(15, 185);
            this.lblChange.Text = "Change: ₱0.00";
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblChange.Name = "lblChange";
            // btnPay
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPay.Size = new System.Drawing.Size(200, 55);
            this.btnPay.Text = "PAY";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Location = new System.Drawing.Point(15, 235);
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.Name = "btnPay";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.Size = new System.Drawing.Size(100, 55);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Location = new System.Drawing.Point(225, 235);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            // PaymentForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(340, 335);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.CancelButton = this.btnCancel;
            this.Name = "PaymentForm";
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblMethod);
            this.Controls.Add(this.cboPayment);
            this.Controls.Add(this.lblCash);
            this.Controls.Add(this.txtCash);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.btnCancel);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cboPayment;
        private System.Windows.Forms.Label lblCash;
        private System.Windows.Forms.TextBox txtCash;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnCancel;
    }
}
