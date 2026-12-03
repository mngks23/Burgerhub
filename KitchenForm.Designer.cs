﻿#nullable disable
namespace KioskSystem
{
    partial class KitchenForm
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
            this.lvOrders = new System.Windows.Forms.ListView();
            this.flowKitchen = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReady = new System.Windows.Forms.Button();
            this.btnServed = new System.Windows.Forms.Button();
            this.colNo = new System.Windows.Forms.ColumnHeader();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.colType = new System.Windows.Forms.ColumnHeader();
            this.colItems = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.timerRefresh = new System.Windows.Forms.Timer(this.components);
            this.flowKitchen.SuspendLayout();
            this.SuspendLayout();
            // lvOrders
            this.lvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvOrders.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lvOrders.FullRowSelect = true;
            this.lvOrders.GridLines = true;
            this.lvOrders.HideSelection = false;
            this.lvOrders.View = System.Windows.Forms.View.Details;
            this.lvOrders.Size = new System.Drawing.Size(1000, 500);
            this.lvOrders.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colNo, this.colTime, this.colType, this.colItems, this.colStatus });
            this.lvOrders.Name = "lvOrders";
            // flowKitchen
            this.flowKitchen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowKitchen.Size = new System.Drawing.Size(1000, 60);
            this.flowKitchen.Name = "flowKitchen";
            this.flowKitchen.Controls.Add(this.btnReady);
            this.flowKitchen.Controls.Add(this.btnServed);
            // btnReady
            this.btnReady.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnReady.ForeColor = System.Drawing.Color.White;
            this.btnReady.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReady.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReady.Size = new System.Drawing.Size(180, 45);
            this.btnReady.Text = "Mark READY";
            this.btnReady.UseVisualStyleBackColor = false;
            this.btnReady.Margin = new System.Windows.Forms.Padding(5);
            this.btnReady.FlatAppearance.BorderSize = 0;
            this.btnReady.Name = "btnReady";
            this.btnReady.Click += new System.EventHandler(this.btnReady_Click);
            // btnServed
            this.btnServed.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnServed.ForeColor = System.Drawing.Color.White;
            this.btnServed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServed.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnServed.Size = new System.Drawing.Size(180, 45);
            this.btnServed.Text = "Mark SERVED";
            this.btnServed.UseVisualStyleBackColor = false;
            this.btnServed.Margin = new System.Windows.Forms.Padding(5);
            this.btnServed.FlatAppearance.BorderSize = 0;
            this.btnServed.Name = "btnServed";
            this.btnServed.Click += new System.EventHandler(this.btnServed_Click);
            // colNo
            this.colNo.Text = "Order #";
            this.colNo.Width = 80;
            this.colNo.Name = "colNo";
            // colTime
            this.colTime.Text = "Time";
            this.colTime.Width = 80;
            this.colTime.Name = "colTime";
            // colType
            this.colType.Text = "Type";
            this.colType.Width = 90;
            this.colType.Name = "colType";
            // colItems
            this.colItems.Text = "Items";
            this.colItems.Width = 560;
            this.colItems.Name = "colItems";
            // colStatus
            this.colStatus.Text = "Status";
            this.colStatus.Width = 100;
            this.colStatus.Name = "colStatus";
            // timerRefresh
            this.timerRefresh.Enabled = true;
            this.timerRefresh.Interval = 2000;
            this.timerRefresh.Tick += new System.EventHandler(this.timerRefresh_Tick);
            // KitchenForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitchen Display";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "KitchenForm";
            this.Controls.Add(this.lvOrders);
            this.Controls.Add(this.flowKitchen);
            this.flowKitchen.ResumeLayout(false);
            this.flowKitchen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.ListView lvOrders;
        private System.Windows.Forms.FlowLayoutPanel flowKitchen;
        private System.Windows.Forms.Button btnReady;
        private System.Windows.Forms.Button btnServed;
        private System.Windows.Forms.ColumnHeader colNo;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colItems;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.Timer timerRefresh;
    }
}
