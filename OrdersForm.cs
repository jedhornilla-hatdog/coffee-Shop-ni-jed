using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Coffee_Shop
{
    public partial class OrdersForm : Form
    {
        private readonly Color SidebarColor = Color.FromArgb(62, 39, 35);
        private readonly Color ButtonColor = Color.FromArgb(78, 52, 46);
        private readonly Color ButtonHover = Color.FromArgb(101, 67, 60);
        private readonly Color AccentColor = Color.FromArgb(188, 143, 101);
        private readonly Color TextDark = Color.FromArgb(40, 25, 20);

        private List<OrderItem> currentOrder = new List<OrderItem>();
        private List<Order> allOrders = new List<Order>();
        private int orderCounter = 1;

        private ListView lvCurrentOrder;
        private ListView lvAllOrders;
        private Label lblTotal;
        private Label lblOrderCount;

        private readonly (string Name, decimal Price, string Category)[] menuItems =
        {
            ("Espresso",       60,  "Hot"),
            ("Cappuccino",     85,  "Hot"),
            ("Latte",          90,  "Hot"),
            ("Americano",      75,  "Hot"),
            ("Mocha",          95,  "Hot"),
            ("Frappuccino",    110, "Cold"),
            ("Iced Coffee",    85,  "Cold"),
            ("Hot Chocolate",  80,  "Hot"),
            ("Iced Tea",       65,  "Cold"),
            ("Fruit Juice",    70,  "Cold"),
        };

        public OrdersForm()
        {
            InitializeComponent();
            BuildOrdersUI();
        }


        private void BuildOrdersUI()
        {
            
            Panel panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(16)
            };
            this.Controls.Add(panelContent);
            panelContent.BringToFront();

           
            Label lblTitle = new Label
            {
                Text = "Orders",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(16, 16)
            };
            panelContent.Controls.Add(lblTitle);

            Panel accentLine = new Panel
            {
                Bounds = new Rectangle(16, 48, 200, 2),
                BackColor = AccentColor
            };
            panelContent.Controls.Add(accentLine);

            Panel panelLeft = new Panel
            {
                Bounds = new Rectangle(16, 60, 420, 580),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelContent.Controls.Add(panelLeft);

            
            Label lblMenu = new Label
            {
                Text = "Menu Items",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            panelLeft.Controls.Add(lblMenu);

          
            int btnX = 10, btnY = 38, btnW = 120, btnH = 50, col = 0;
            foreach (var item in menuItems)
            {
                var item2 = item;
                Button btnItem = new Button
                {
                    Text = $"{item.Name}\n₱{item.Price}",
                    Bounds = new Rectangle(btnX + col * (btnW + 8), btnY, btnW, btnH),
                    BackColor = item.Category == "Hot" ? Color.FromArgb(120, 60, 40) : Color.FromArgb(40, 80, 120),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8f),
                    Cursor = Cursors.Hand,
                    Tag = item2
                };
                btnItem.FlatAppearance.BorderSize = 0;
                btnItem.Click += MenuItemButton_Click;
                panelLeft.Controls.Add(btnItem);
                col++;
                if (col == 3) { col = 0; btnY += btnH + 8; }
            }

            
            Label lblCurrent = new Label
            {
                Text = "Current Order",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(10, 240)
            };
            panelLeft.Controls.Add(lblCurrent);

           
            lvCurrentOrder = new ListView
            {
                Bounds = new Rectangle(10, 265, 398, 180),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9f)
            };
            lvCurrentOrder.Columns.Add("Item", 180);
            lvCurrentOrder.Columns.Add("Qty", 50);
            lvCurrentOrder.Columns.Add("Price", 80);
            lvCurrentOrder.Columns.Add("Subtotal", 80);
            panelLeft.Controls.Add(lvCurrentOrder);

           
            lblTotal = new Label
            {
                Text = "Total: ₱0.00",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(10, 452)
            };
            panelLeft.Controls.Add(lblTotal);

          
            Button btnRemove = new Button
            {
                Text = "Remove Item",
                Bounds = new Rectangle(10, 482, 120, 34),
                BackColor = Color.FromArgb(180, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += BtnRemove_Click;
            panelLeft.Controls.Add(btnRemove);

            Button btnClear = new Button
            {
                Text = "Clear Order",
                Bounds = new Rectangle(140, 482, 110, 34),
                BackColor = Color.FromArgb(120, 100, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += BtnClear_Click;
            panelLeft.Controls.Add(btnClear);

            Button btnPlace = new Button
            {
                Text = "✔ Place Order",
                Bounds = new Rectangle(260, 482, 148, 34),
                BackColor = Color.FromArgb(40, 120, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPlace.FlatAppearance.BorderSize = 0;
            btnPlace.Click += BtnPlace_Click;
            panelLeft.Controls.Add(btnPlace);

           
            Panel panelRight = new Panel
            {
                Bounds = new Rectangle(448, 60, 480, 580),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            panelContent.Controls.Add(panelRight);

            Label lblAllOrders = new Label
            {
                Text = "All Orders",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = TextDark,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            panelRight.Controls.Add(lblAllOrders);

            lblOrderCount = new Label
            {
                Text = "0 orders",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(10, 32)
            };
            panelRight.Controls.Add(lblOrderCount);

            lvAllOrders = new ListView
            {
                Bounds = new Rectangle(10, 55, 458, 460),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9f)
            };
            lvAllOrders.Columns.Add("Order #", 70);
            lvAllOrders.Columns.Add("Items", 180);
            lvAllOrders.Columns.Add("Total", 80);
            lvAllOrders.Columns.Add("Time", 120);
            panelRight.Controls.Add(lvAllOrders);

            Button btnDeleteOrder = new Button
            {
                Text = "Delete Order",
                Bounds = new Rectangle(10, 524, 120, 34),
                BackColor = Color.FromArgb(180, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnDeleteOrder.FlatAppearance.BorderSize = 0;
            btnDeleteOrder.Click += BtnDeleteOrder_Click;
            panelRight.Controls.Add(btnDeleteOrder);
        }


        private void MenuItemButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ValueTuple<string, decimal, string> item)
            {
                var existing = currentOrder.Find(o => o.Name == item.Item1);
                if (existing != null)
                    existing.Quantity++;
                else
                    currentOrder.Add(new OrderItem { Name = item.Item1, Price = item.Item2, Quantity = 1 });

                RefreshCurrentOrder();
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lvCurrentOrder.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.", "Coffee Shop",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = lvCurrentOrder.SelectedItems[0].Text;
            currentOrder.RemoveAll(o => o.Name == name);
            RefreshCurrentOrder();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            currentOrder.Clear();
            RefreshCurrentOrder();
        }

        private void BtnPlace_Click(object sender, EventArgs e)
        {
            if (currentOrder.Count == 0)
            {
                MessageBox.Show("Please add items to the order first.", "Coffee Shop",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = 0;
            foreach (var i in currentOrder) total += i.Price * i.Quantity;

            Order order = new Order
            {
                OrderNumber = orderCounter++,
                Items = new List<OrderItem>(currentOrder),
                Total = total,
                Time = DateTime.Now
            };
            allOrders.Add(order);
            RefreshAllOrders();

            currentOrder.Clear();
            RefreshCurrentOrder();

            MessageBox.Show($"Order #{order.OrderNumber} placed successfully! Total: ₱{total:F2}",
                "Order Placed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (lvAllOrders.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an order to delete.", "Coffee Shop",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int orderNum = int.Parse(lvAllOrders.SelectedItems[0].Text.Replace("#", ""));
            allOrders.RemoveAll(o => o.OrderNumber == orderNum);
            RefreshAllOrders();
        }


        private void RefreshCurrentOrder()
        {
            lvCurrentOrder.Items.Clear();
            decimal total = 0;
            foreach (var item in currentOrder)
            {
                decimal sub = item.Price * item.Quantity;
                total += sub;
                var lvi = new ListViewItem(item.Name);
                lvi.SubItems.Add(item.Quantity.ToString());
                lvi.SubItems.Add($"₱{item.Price:F2}");
                lvi.SubItems.Add($"₱{sub:F2}");
                lvCurrentOrder.Items.Add(lvi);
            }
            lblTotal.Text = $"Total: ₱{total:F2}";
        }

        private void RefreshAllOrders()
        {
            lvAllOrders.Items.Clear();
            foreach (var order in allOrders)
            {
                string itemNames = "";
                foreach (var i in order.Items)
                    itemNames += $"{i.Name}x{i.Quantity} ";
                var lvi = new ListViewItem($"#{order.OrderNumber}");
                lvi.SubItems.Add(itemNames.Trim());
                lvi.SubItems.Add($"₱{order.Total:F2}");
                lvi.SubItems.Add(order.Time.ToString("hh:mm tt"));
                lvAllOrders.Items.Add(lvi);
            }
            lblOrderCount.Text = $"{allOrders.Count} order(s)";
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is OrdersForm)
                {
                    f.BringToFront();
                    return;
                }
            }
            OrdersForm orders = new OrdersForm();
            orders.Show();
        }

        
        public class OrderItem
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public class Order
        {
            public int OrderNumber { get; set; }
            public List<OrderItem> Items { get; set; }
            public decimal Total { get; set; }
            public DateTime Time { get; set; }
        }
    }
}