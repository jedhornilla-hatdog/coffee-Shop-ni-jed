namespace Coffee_Shop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is DashboardForm)
                {
                    f.BringToFront();
                    return;
                }
            }
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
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

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {
        }
    }
}
