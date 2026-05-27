namespace Coffee_Shop
{
    partial class OrdersForm
    {
        
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void OrdersForm_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnReports = new Button();
            btnInventory = new Button();
            btnMenu = new Button();
            btnOrders = new Button();
            btnDashboard = new Button();
            lblLogo = new Label();
            panelMain = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = Color.FromArgb(62, 39, 35);
            panel1.BackgroundImageLayout = ImageLayout.None;
            panel1.Controls.Add(btnReports);
            panel1.Controls.Add(btnInventory);
            panel1.Controls.Add(btnMenu);
            panel1.Controls.Add(btnOrders);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(lblLogo);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(260, 644);
            panel1.TabIndex = 2;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(78, 52, 46);
            btnReports.ForeColor = SystemColors.ButtonHighlight;
            btnReports.Location = new Point(27, 562);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(200, 45);
            btnReports.TabIndex = 5;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnInventory
            // 
            btnInventory.BackColor = Color.FromArgb(78, 52, 46);
            btnInventory.ForeColor = Color.White;
            btnInventory.Location = new Point(27, 456);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(200, 45);
            btnInventory.TabIndex = 4;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = false;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FromArgb(78, 52, 46);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(27, 349);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(200, 45);
            btnMenu.TabIndex = 3;
            btnMenu.Text = "Menu Items";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(78, 52, 46);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(27, 130);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(200, 45);
            btnOrders.TabIndex = 2;
            btnOrders.Text = "Back";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(78, 52, 46);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(27, 228);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(200, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.Transparent;
            lblLogo.Location = new Point(27, 43);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(200, 31);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "☕ COFFEE SHOP";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1154, 644);
            panelMain.TabIndex = 3;
            // 
            // OrdersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 644);
            Controls.Add(panel1);
            Controls.Add(panelMain);
            Name = "OrdersForm";
            Text = "OrdersForm";
            Load += OrdersForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnReports;
        private Button btnInventory;
        private Button btnMenu;
        private Button btnOrders;
        private Button btnDashboard;
        private Label lblLogo;
        private Panel panelMain;
    }
}