﻿#nullable disable
namespace KioskSystem
{
    partial class CustomerKioskForm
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
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.flowItems = new System.Windows.Forms.FlowLayoutPanel();
            this.flowCats = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCart = new System.Windows.Forms.Panel();
            this.flowCart = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCartBottom = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnStartOver = new System.Windows.Forms.Button();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlDone = new System.Windows.Forms.Panel();
            this.lblDoneSummary = new System.Windows.Forms.Label();
            this.btnDoneNew = new System.Windows.Forms.Button();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblDoneMsg = new System.Windows.Forms.Label();
            this.lblDoneTitle = new System.Windows.Forms.Label();
            this.pnlWelcome = new System.Windows.Forms.Panel();
            this.pnlWelcomeBtns = new System.Windows.Forms.Panel();
            this.btnDineIn = new System.Windows.Forms.Button();
            this.btnTakeOut = new System.Windows.Forms.Button();
            this.lblWelcomeSub = new System.Windows.Forms.Label();
            this.lblWelcomeTitle = new System.Windows.Forms.Label();
            this.btnTileTemplate = new System.Windows.Forms.Button();
            this.btnCategoryTemplate = new System.Windows.Forms.Button();
            this.timerKiosk = new System.Windows.Forms.Timer(this.components);
            this.pnlOrder.SuspendLayout();
            this.pnlCart.SuspendLayout();
            this.pnlCartBottom.SuspendLayout();
            this.pnlDone.SuspendLayout();
            this.pnlWelcome.SuspendLayout();
            this.pnlWelcomeBtns.SuspendLayout();
            this.SuspendLayout();
            // pnlOrder
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrder.Size = new System.Drawing.Size(1280, 800);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Controls.Add(this.flowItems);
            this.pnlOrder.Controls.Add(this.flowCats);
            this.pnlOrder.Controls.Add(this.pnlCart);
            this.pnlOrder.Controls.Add(this.lblHeader);
            // flowItems
            this.flowItems.AutoScroll = true;
            this.flowItems.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.flowItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowItems.Padding = new System.Windows.Forms.Padding(10);
            this.flowItems.Size = new System.Drawing.Size(640, 600);
            this.flowItems.Name = "flowItems";
            // flowCats
            this.flowCats.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.flowCats.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowCats.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCats.WrapContents = false;
            this.flowCats.Padding = new System.Windows.Forms.Padding(12);
            this.flowCats.AutoScroll = true;
            this.flowCats.Size = new System.Drawing.Size(264, 600);
            this.flowCats.Name = "flowCats";
            // pnlCart
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlCart.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCart.Size = new System.Drawing.Size(480, 600);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Controls.Add(this.flowCart);
            this.pnlCart.Controls.Add(this.pnlCartBottom);
            this.pnlCart.Controls.Add(this.lblCartTitle);
            // flowCart
            this.flowCart.AutoScroll = true;
            this.flowCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCart.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCart.WrapContents = false;
            this.flowCart.Size = new System.Drawing.Size(400, 300);
            this.flowCart.Name = "flowCart";
            // pnlCartBottom
            this.pnlCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartBottom.Size = new System.Drawing.Size(456, 290);
            this.pnlCartBottom.Name = "pnlCartBottom";
            this.pnlCartBottom.Controls.Add(this.lblTotal);
            this.pnlCartBottom.Controls.Add(this.btnStartOver);
            this.pnlCartBottom.Controls.Add(this.btnPlaceOrder);
            // lblTotal
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.Size = new System.Drawing.Size(456, 80);
            this.lblTotal.Text = "Total: ₱0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotal.Name = "lblTotal";
            // btnStartOver
            this.btnStartOver.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnStartOver.ForeColor = System.Drawing.Color.White;
            this.btnStartOver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartOver.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnStartOver.Size = new System.Drawing.Size(200, 75);
            this.btnStartOver.Text = "✖  Start Over";
            this.btnStartOver.UseVisualStyleBackColor = false;
            this.btnStartOver.Margin = new System.Windows.Forms.Padding(5);
            this.btnStartOver.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnStartOver.FlatAppearance.BorderSize = 0;
            this.btnStartOver.Name = "btnStartOver";
            this.btnStartOver.Click += new System.EventHandler(this.btnStartOver_Click);
            // btnPlaceOrder
            this.btnPlaceOrder.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPlaceOrder.Size = new System.Drawing.Size(200, 130);
            this.btnPlaceOrder.Text = "PAY AT COUNTER  ➜";
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Margin = new System.Windows.Forms.Padding(5);
            this.btnPlaceOrder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnPlaceOrder.FlatAppearance.BorderSize = 0;
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // lblCartTitle
            this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCartTitle.Size = new System.Drawing.Size(456, 64);
            this.lblCartTitle.Text = "🛒 Your Order";
            this.lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCartTitle.Name = "lblCartTitle";
            // lblHeader
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblHeader.Size = new System.Drawing.Size(1280, 100);
            this.lblHeader.Text = "🍔 BURGER HUB";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.Name = "lblHeader";
            // pnlDone
            this.pnlDone.BackColor = System.Drawing.Color.White;
            this.pnlDone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDone.Size = new System.Drawing.Size(1280, 800);
            this.pnlDone.Name = "pnlDone";
            this.pnlDone.Controls.Add(this.lblDoneSummary);
            this.pnlDone.Controls.Add(this.btnDoneNew);
            this.pnlDone.Controls.Add(this.lblOrderNo);
            this.pnlDone.Controls.Add(this.lblDoneMsg);
            this.pnlDone.Controls.Add(this.lblDoneTitle);
            // lblDoneSummary
            this.lblDoneSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoneSummary.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDoneSummary.Size = new System.Drawing.Size(1280, 300);
            this.lblDoneSummary.Text = "";
            this.lblDoneSummary.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblDoneSummary.Name = "lblDoneSummary";
            // btnDoneNew
            this.btnDoneNew.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnDoneNew.ForeColor = System.Drawing.Color.White;
            this.btnDoneNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoneNew.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDoneNew.Size = new System.Drawing.Size(200, 120);
            this.btnDoneNew.Text = "START NEW ORDER";
            this.btnDoneNew.UseVisualStyleBackColor = false;
            this.btnDoneNew.Margin = new System.Windows.Forms.Padding(5);
            this.btnDoneNew.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDoneNew.FlatAppearance.BorderSize = 0;
            this.btnDoneNew.Name = "btnDoneNew";
            this.btnDoneNew.Click += new System.EventHandler(this.btnDoneNew_Click);
            // lblOrderNo
            this.lblOrderNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrderNo.Font = new System.Drawing.Font("Segoe UI", 110F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOrderNo.ForeColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.lblOrderNo.Size = new System.Drawing.Size(1280, 220);
            this.lblOrderNo.Text = "#001";
            this.lblOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOrderNo.Name = "lblOrderNo";
            // lblDoneMsg
            this.lblDoneMsg.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDoneMsg.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDoneMsg.Size = new System.Drawing.Size(1280, 110);
            this.lblDoneMsg.Text = "Please go to the cashier counter and pay.\nShow this order number:";
            this.lblDoneMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDoneMsg.Name = "lblDoneMsg";
            // lblDoneTitle
            this.lblDoneTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDoneTitle.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDoneTitle.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblDoneTitle.Size = new System.Drawing.Size(1280, 120);
            this.lblDoneTitle.Text = "✅ Order placed!";
            this.lblDoneTitle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblDoneTitle.Name = "lblDoneTitle";
            // pnlWelcome
            this.pnlWelcome.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.pnlWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWelcome.Size = new System.Drawing.Size(1280, 800);
            this.pnlWelcome.Name = "pnlWelcome";
            this.pnlWelcome.Controls.Add(this.pnlWelcomeBtns);
            this.pnlWelcome.Controls.Add(this.lblWelcomeSub);
            this.pnlWelcome.Controls.Add(this.lblWelcomeTitle);
            // pnlWelcomeBtns
            this.pnlWelcomeBtns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWelcomeBtns.Size = new System.Drawing.Size(1280, 500);
            this.pnlWelcomeBtns.Name = "pnlWelcomeBtns";
            this.pnlWelcomeBtns.Controls.Add(this.btnDineIn);
            this.pnlWelcomeBtns.Controls.Add(this.btnTakeOut);
            // btnDineIn
            this.btnDineIn.BackColor = System.Drawing.Color.White;
            this.btnDineIn.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDineIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDineIn.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDineIn.Size = new System.Drawing.Size(520, 340);
            this.btnDineIn.Text = "🍽️\nDINE IN";
            this.btnDineIn.UseVisualStyleBackColor = false;
            this.btnDineIn.Location = new System.Drawing.Point(100, 40);
            this.btnDineIn.FlatAppearance.BorderSize = 0;
            this.btnDineIn.Name = "btnDineIn";
            this.btnDineIn.Click += new System.EventHandler(this.btnDineIn_Click);
            // btnTakeOut
            this.btnTakeOut.BackColor = System.Drawing.Color.White;
            this.btnTakeOut.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTakeOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakeOut.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTakeOut.Size = new System.Drawing.Size(520, 340);
            this.btnTakeOut.Text = "🥡\nTAKE OUT";
            this.btnTakeOut.UseVisualStyleBackColor = false;
            this.btnTakeOut.Location = new System.Drawing.Point(520, 40);
            this.btnTakeOut.FlatAppearance.BorderSize = 0;
            this.btnTakeOut.Name = "btnTakeOut";
            this.btnTakeOut.Click += new System.EventHandler(this.btnTakeOut_Click);
            // lblWelcomeSub
            this.lblWelcomeSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcomeSub.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWelcomeSub.Size = new System.Drawing.Size(1280, 70);
            this.lblWelcomeSub.Text = "Touch to start your order";
            this.lblWelcomeSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcomeSub.Name = "lblWelcomeSub";
            // lblWelcomeTitle
            this.lblWelcomeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcomeTitle.ForeColor = System.Drawing.Color.White;
            this.lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 54F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWelcomeTitle.Size = new System.Drawing.Size(1280, 170);
            this.lblWelcomeTitle.Text = "🍔 BURGER HUB";
            this.lblWelcomeTitle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblWelcomeTitle.Name = "lblWelcomeTitle";
            // btnTileTemplate
            this.btnTileTemplate.BackColor = System.Drawing.Color.White;
            this.btnTileTemplate.ForeColor = System.Drawing.Color.White;
            this.btnTileTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTileTemplate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnTileTemplate.Size = new System.Drawing.Size(340, 420);
            this.btnTileTemplate.Text = "Tile";
            this.btnTileTemplate.UseVisualStyleBackColor = false;
            this.btnTileTemplate.Location = new System.Drawing.Point(15, 15);
            this.btnTileTemplate.Visible = false;
            this.btnTileTemplate.Margin = new System.Windows.Forms.Padding(10);
            this.btnTileTemplate.FlatAppearance.BorderSize = 0;
            this.btnTileTemplate.Name = "btnTileTemplate";
            // btnCategoryTemplate
            this.btnCategoryTemplate.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCategoryTemplate.ForeColor = System.Drawing.Color.White;
            this.btnCategoryTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryTemplate.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCategoryTemplate.Size = new System.Drawing.Size(240, 130);
            this.btnCategoryTemplate.Text = "Category";
            this.btnCategoryTemplate.UseVisualStyleBackColor = false;
            this.btnCategoryTemplate.Location = new System.Drawing.Point(15, 330);
            this.btnCategoryTemplate.Visible = false;
            this.btnCategoryTemplate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnCategoryTemplate.FlatAppearance.BorderSize = 0;
            this.btnCategoryTemplate.Name = "btnCategoryTemplate";
            // timerKiosk
            this.timerKiosk.Enabled = true;
            this.timerKiosk.Interval = 1000;
            this.timerKiosk.Tick += new System.EventHandler(this.timerKiosk_Tick);
            // CustomerKioskForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Text = "Customer Kiosk";
            this.Name = "CustomerKioskForm";
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlDone);
            this.Controls.Add(this.pnlWelcome);
            this.Controls.Add(this.btnTileTemplate);
            this.Controls.Add(this.btnCategoryTemplate);
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            this.pnlCart.ResumeLayout(false);
            this.pnlCart.PerformLayout();
            this.pnlCartBottom.ResumeLayout(false);
            this.pnlCartBottom.PerformLayout();
            this.pnlDone.ResumeLayout(false);
            this.pnlDone.PerformLayout();
            this.pnlWelcome.ResumeLayout(false);
            this.pnlWelcome.PerformLayout();
            this.pnlWelcomeBtns.ResumeLayout(false);
            this.pnlWelcomeBtns.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.FlowLayoutPanel flowItems;
        private System.Windows.Forms.FlowLayoutPanel flowCats;
        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.FlowLayoutPanel flowCart;
        private System.Windows.Forms.Panel pnlCartBottom;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnStartOver;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlDone;
        private System.Windows.Forms.Label lblDoneSummary;
        private System.Windows.Forms.Button btnDoneNew;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Label lblDoneMsg;
        private System.Windows.Forms.Label lblDoneTitle;
        private System.Windows.Forms.Panel pnlWelcome;
        private System.Windows.Forms.Panel pnlWelcomeBtns;
        private System.Windows.Forms.Button btnDineIn;
        private System.Windows.Forms.Button btnTakeOut;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Label lblWelcomeTitle;
        private System.Windows.Forms.Button btnTileTemplate;
        private System.Windows.Forms.Button btnCategoryTemplate;
        private System.Windows.Forms.Timer timerKiosk;
    }
}
