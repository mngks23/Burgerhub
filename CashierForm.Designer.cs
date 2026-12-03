﻿#nullable disable
namespace KioskSystem
{
    partial class CashierForm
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
            this.components = new System.ComponentModel.Container();
            this.gridPending = new System.Windows.Forms.DataGridView();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetail = new System.Windows.Forms.Label();
            this.flowPay = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTakePayment = new System.Windows.Forms.Button();
            this.btnCancelPending = new System.Windows.Forms.Button();
            this.btnNewWalkIn = new System.Windows.Forms.Button();
            this.flowPendTop = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPendTitle = new System.Windows.Forms.Label();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtOrderNo = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.btnRefreshPending = new System.Windows.Forms.Button();
            this.timerPending = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).BeginInit();
            this.pnlDetail.SuspendLayout();
            this.flowPay.SuspendLayout();
            this.flowPendTop.SuspendLayout();
            this.SuspendLayout();
            // gridPending
            this.gridPending.AllowUserToAddRows = false;
            this.gridPending.AllowUserToDeleteRows = false;
            this.gridPending.ReadOnly = true;
            this.gridPending.RowHeadersVisible = false;
            this.gridPending.BackgroundColor = System.Drawing.Color.White;
            this.gridPending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPending.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPending.Size = new System.Drawing.Size(1000, 500);
            this.gridPending.Name = "gridPending";
            this.gridPending.SelectionChanged += new System.EventHandler(this.gridPending_SelectionChanged);
            // pnlDetail
            this.pnlDetail.BackColor = System.Drawing.Color.White;
            this.pnlDetail.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDetail.Padding = new System.Windows.Forms.Padding(14);
            this.pnlDetail.Size = new System.Drawing.Size(400, 700);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Controls.Add(this.lblDetail);
            this.pnlDetail.Controls.Add(this.flowPay);
            // lblDetail
            this.lblDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDetail.Size = new System.Drawing.Size(370, 400);
            this.lblDetail.Text = "Select an order to see its details.";
            this.lblDetail.Name = "lblDetail";
            // flowPay
            this.flowPay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowPay.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPay.Size = new System.Drawing.Size(370, 250);
            this.flowPay.Name = "flowPay";
            this.flowPay.Controls.Add(this.btnTakePayment);
            this.flowPay.Controls.Add(this.btnCancelPending);
            this.flowPay.Controls.Add(this.btnNewWalkIn);
            // btnTakePayment
            this.btnTakePayment.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnTakePayment.ForeColor = System.Drawing.Color.White;
            this.btnTakePayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakePayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTakePayment.Size = new System.Drawing.Size(360, 80);
            this.btnTakePayment.Text = "💵  TAKE PAYMENT";
            this.btnTakePayment.UseVisualStyleBackColor = false;
            this.btnTakePayment.Margin = new System.Windows.Forms.Padding(5);
            this.btnTakePayment.FlatAppearance.BorderSize = 0;
            this.btnTakePayment.Name = "btnTakePayment";
            this.btnTakePayment.Click += new System.EventHandler(this.btnTakePayment_Click);
            // btnCancelPending
            this.btnCancelPending.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCancelPending.ForeColor = System.Drawing.Color.White;
            this.btnCancelPending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelPending.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancelPending.Size = new System.Drawing.Size(360, 50);
            this.btnCancelPending.Text = "Cancel Order";
            this.btnCancelPending.UseVisualStyleBackColor = false;
            this.btnCancelPending.Margin = new System.Windows.Forms.Padding(5);
            this.btnCancelPending.FlatAppearance.BorderSize = 0;
            this.btnCancelPending.Name = "btnCancelPending";
            this.btnCancelPending.Click += new System.EventHandler(this.btnCancelPending_Click);
            // btnNewWalkIn
            this.btnNewWalkIn.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNewWalkIn.ForeColor = System.Drawing.Color.White;
            this.btnNewWalkIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewWalkIn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnNewWalkIn.Size = new System.Drawing.Size(360, 50);
            this.btnNewWalkIn.Text = "➕  New Walk-in Order";
            this.btnNewWalkIn.UseVisualStyleBackColor = false;
            this.btnNewWalkIn.Margin = new System.Windows.Forms.Padding(5);
            this.btnNewWalkIn.FlatAppearance.BorderSize = 0;
            this.btnNewWalkIn.Name = "btnNewWalkIn";
            this.btnNewWalkIn.Click += new System.EventHandler(this.btnNewWalkIn_Click);
            // flowPendTop
            this.flowPendTop.BackColor = System.Drawing.Color.White;
            this.flowPendTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowPendTop.Size = new System.Drawing.Size(1150, 64);
            this.flowPendTop.Name = "flowPendTop";
            this.flowPendTop.Controls.Add(this.lblPendTitle);
            this.flowPendTop.Controls.Add(this.lblFind);
            this.flowPendTop.Controls.Add(this.txtOrderNo);
            this.flowPendTop.Controls.Add(this.btnFind);
            this.flowPendTop.Controls.Add(this.btnRefreshPending);
            // lblPendTitle
            this.lblPendTitle.AutoSize = true;
            this.lblPendTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPendTitle.Text = "Awaiting payment";
            this.lblPendTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPendTitle.Margin = new System.Windows.Forms.Padding(10, 14, 30, 0);
            this.lblPendTitle.Name = "lblPendTitle";
            // lblFind
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(0, 0);
            this.lblFind.Text = "Order #";
            this.lblFind.Margin = new System.Windows.Forms.Padding(0, 22, 4, 0);
            this.lblFind.Name = "lblFind";
            // txtOrderNo
            this.txtOrderNo.Location = new System.Drawing.Point(0, 0);
            this.txtOrderNo.Size = new System.Drawing.Size(90, 27);
            this.txtOrderNo.Margin = new System.Windows.Forms.Padding(0, 18, 6, 0);
            this.txtOrderNo.Name = "txtOrderNo";
            // btnFind
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnFind.Size = new System.Drawing.Size(90, 36);
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = false;
            this.btnFind.Margin = new System.Windows.Forms.Padding(4, 12, 4, 0);
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.Name = "btnFind";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // btnRefreshPending
            this.btnRefreshPending.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnRefreshPending.ForeColor = System.Drawing.Color.White;
            this.btnRefreshPending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshPending.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRefreshPending.Size = new System.Drawing.Size(110, 36);
            this.btnRefreshPending.Text = "Refresh";
            this.btnRefreshPending.UseVisualStyleBackColor = false;
            this.btnRefreshPending.Margin = new System.Windows.Forms.Padding(4, 12, 4, 0);
            this.btnRefreshPending.FlatAppearance.BorderSize = 0;
            this.btnRefreshPending.Name = "btnRefreshPending";
            this.btnRefreshPending.Click += new System.EventHandler(this.btnRefreshPending_Click);
            // timerPending
            this.timerPending.Enabled = true;
            this.timerPending.Interval = 3000;
            this.timerPending.Tick += new System.EventHandler(this.timerPending_Tick);
            // CashierForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1150, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cashier Station – Pending Payments";
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "CashierForm";
            this.Controls.Add(this.gridPending);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.flowPendTop);
            ((System.ComponentModel.ISupportInitialize)(this.gridPending)).EndInit();
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            this.flowPay.ResumeLayout(false);
            this.flowPay.PerformLayout();
            this.flowPendTop.ResumeLayout(false);
            this.flowPendTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.DataGridView gridPending;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.FlowLayoutPanel flowPay;
        private System.Windows.Forms.Button btnTakePayment;
        private System.Windows.Forms.Button btnCancelPending;
        private System.Windows.Forms.Button btnNewWalkIn;
        private System.Windows.Forms.FlowLayoutPanel flowPendTop;
        private System.Windows.Forms.Label lblPendTitle;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.TextBox txtOrderNo;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Button btnRefreshPending;
        private System.Windows.Forms.Timer timerPending;
    }
}
