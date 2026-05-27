using System;
using System.Drawing;
using System.Windows.Forms;

namespace Coffee_Shop
{
    public partial class DashboardForm : Form
    {
        private readonly Color SidebarColor = Color.FromArgb(62, 39, 35);
        private readonly Color ButtonColor = Color.FromArgb(78, 52, 46);
        private readonly Color ButtonHover = Color.FromArgb(101, 67, 60);
        private readonly Color AccentColor = Color.FromArgb(188, 143, 101);
        private readonly Color CardColor = Color.FromArgb(245, 240, 235);
        private readonly Color CardBorder = Color.FromArgb(210, 180, 140);
        private readonly Color TextDark = Color.FromArgb(40, 25, 20);

        public DashboardForm()
        {
            InitializeComponent();
            BuildDashboardContent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
        }

        private void BuildDashboardContent()
        {
            Panel panelMain = new Panel
            {
                Name = "panelMain",
                BackColor = Color.WhiteSmoke,
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 36, 40, 36)
            };

            Label lblGreeting = new Label
            {
                Text = GetGreeting(),
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(40, 30)
            };

            Label lblSub = new Label
            {
                Text = "What would you like to manage today?",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(120, 80, 60),
                AutoSize = true,
                Location = new Point(42, 68)
            };

            Panel accentLine = new Panel
            {
                Bounds = new Rectangle(40, 96, 320, 2),
                BackColor = AccentColor
            };

            var cards = new (string Icon, string Title, string Desc, string Nav)[]
            {
                ("🛒", "Orders",      "Take and manage\ncustomer orders",   "Orders"),
                ("☕", "Menu Items",  "Add, edit or remove\nmenu products",  "Menu Items"),
                ("📦", "Inventory",   "Track stock levels\nand low alerts",  "Inventory"),
                ("📊", "Reports",     "View daily sales\nand summaries",     "Reports")
            };

            int cardX = 40, cardY = 120, cardW = 180, cardH = 185, gap = 20;
            foreach (var c in cards)
            {
                Panel card = MakeCard(c.Icon, c.Title, c.Desc, c.Nav, cardX, cardY, cardW, cardH);
                panelMain.Controls.Add(card);
                cardX += cardW + gap;
            }

            panelMain.Controls.Add(lblGreeting);
            panelMain.Controls.Add(lblSub);
            panelMain.Controls.Add(accentLine);

            this.Controls.Add(panelMain);
            panelMain.BringToFront();
        }

        private Panel MakeCard(string icon, string title, string desc, string nav,
                                int x, int y, int w, int h)
        {
            Panel card = new Panel
            {
                Bounds = new Rectangle(x, y, w, h),
                BackColor = CardColor,
                Cursor = Cursors.Hand,
                Tag = nav
            };

            card.Paint += (s, e) =>
            {
                using Pen pen = new Pen(CardBorder, 1.5f);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 26f),
                AutoSize = false,
                Bounds = new Rectangle(0, 16, w, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = false,
                Bounds = new Rectangle(0, 62, w, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            Label lblDesc = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(120, 80, 60),
                AutoSize = false,
                Bounds = new Rectangle(8, 88, w - 16, 40),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };

            Button btnOpen = new Button
            {
                Text = "Open →",
                Bounds = new Rectangle(16, 138, w - 32, 28),
                BackColor = ButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f),
                Cursor = Cursors.Hand,
                Tag = nav
            };
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.FlatAppearance.MouseOverBackColor = ButtonHover;
            btnOpen.Click += (s, e) => NavigateTo(nav);

            Color hoverBg = Color.FromArgb(235, 225, 215);
            void Enter(object s, EventArgs e) { card.BackColor = hoverBg; }
            void Leave(object s, EventArgs e) { card.BackColor = CardColor; }
            foreach (Control ctrl in new Control[] { card, lblIcon, lblTitle, lblDesc })
            {
                ctrl.MouseEnter += Enter;
                ctrl.MouseLeave += Leave;
            }

            card.Click += (s, e) => NavigateTo(nav);
            card.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDesc, btnOpen });
            return card;
        }

        private string GetGreeting()
        {
            int h = DateTime.Now.Hour;
            if (h < 12) return "Good morning! ☀️";
            if (h < 18) return "Good afternoon! 🌤️";
            return "Good evening! 🌙";
        }

        private void NavigateTo(string destination)
        {
            switch (destination)
            {
                case "Orders":
                    foreach (Form f in Application.OpenForms)
                    {
                        if (f is OrdersForm)
                        {
                            f.BringToFront();
                            return;
                        }
                    }
                    new OrdersForm().Show();
                    break;

                case "Menu Items":
                    MessageBox.Show("Menu Items — coming soon!", "Coffee Shop",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                case "Inventory":
                    MessageBox.Show("Inventory — coming soon!", "Coffee Shop",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                case "Reports":
                    MessageBox.Show("Reports — coming soon!", "Coffee Shop",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
                case "Dashboard":
                    break;
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1)
                {
                    f.BringToFront();
                    this.Close();
                    return;
                }
            }
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}