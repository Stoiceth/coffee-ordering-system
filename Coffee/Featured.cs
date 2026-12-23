using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Coffee
{
    public partial class Featured : Form
    {
        public Featured()
        {
            InitializeComponent();

            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(1200, 700);
            this.MaximumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Featured_Load(object sender, EventArgs e)
        {
            Home4.Parent = pictureBox1;
            Menu4.Parent = pictureBox1;
            About4.Parent = pictureBox1;
            Featured4.Parent = pictureBox1;
            Contact4.Parent = pictureBox1;
            btnViewOrders.Parent = pictureBox1;

            Home4.BackColor = Color.Transparent;
            Menu4.BackColor = Color.Transparent;
            About4.BackColor = Color.Transparent;
            Featured4.BackColor = Color.Transparent;
            Contact4.BackColor = Color.Transparent;
            btnViewOrders.BackColor = Color.Transparent;

            Home4.FlatStyle = FlatStyle.Flat;
            Menu4.FlatStyle = FlatStyle.Flat;
            About4.FlatStyle = FlatStyle.Flat;
            Featured4.FlatStyle = FlatStyle.Flat;
            Contact4.FlatStyle = FlatStyle.Flat;
            btnViewOrders.FlatStyle = FlatStyle.Flat;

            Home4.FlatAppearance.BorderSize = 0;
            Menu4.FlatAppearance.BorderSize = 0;
            About4.FlatAppearance.BorderSize = 0;
            Featured4.FlatAppearance.BorderSize = 0;
            Contact4.FlatAppearance.BorderSize = 0;
            btnViewOrders.FlatAppearance.BorderSize = 0;

            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.BackColor = Color.FromArgb(255, 240, 245);
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.AutoScroll = false;

            AddFeaturedCard("Matcha", "₱130", "Premium matcha drink with smooth creamy taste", "★ 4.9   1,234 orders", @"CoffeeImages\matcha.png");
            AddFeaturedCard("Classic Croissants", "₱45", "Buttery, flaky pastry baked fresh daily", "★ 4.8   987 orders", @"CoffeeImages\croissants.png");
            AddFeaturedCard("Vanilla Latte", "₱130", "Sweet vanilla latte with rich espresso flavor", "★ 4.7   856 orders", @"CoffeeImages\vanilla_latte.png");
        }

        private void AddFeaturedCard(string name, string price, string description, string rating, string imagePath)
        {
            Panel card = new Panel();
            card.Width = 350;
            card.Height = 330;
            card.BackColor = Color.FromArgb(255, 245, 248);
            card.Margin = new Padding(18);

            PictureBox pic = new PictureBox();
            pic.Width = 310;
            pic.Height = 170;
            pic.Location = new Point(20, 10);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.FromArgb(255, 210, 225);

            string fullPath = Path.Combine(Application.StartupPath, imagePath);

            if (File.Exists(fullPath))
            {
                pic.Image = Image.FromFile(fullPath);
            }

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblName.ForeColor = Color.DeepPink;
            lblName.Location = new Point(20, 190);
            lblName.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = price;
            lblPrice.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblPrice.ForeColor = Color.DeepPink;
            lblPrice.Location = new Point(260, 190);
            lblPrice.AutoSize = true;

            Label lblDesc = new Label();
            lblDesc.Text = description;
            lblDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblDesc.ForeColor = Color.FromArgb(120, 70, 90);
            lblDesc.Location = new Point(20, 225);
            lblDesc.Size = new Size(290, 40);

            Label lblRating = new Label();
            lblRating.Text = rating;
            lblRating.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblRating.ForeColor = Color.DeepPink;
            lblRating.Location = new Point(20, 265);
            lblRating.AutoSize = true;

            Button btnOrder = new Button();
            btnOrder.Text = "Order Now";
            btnOrder.Width = 310;
            btnOrder.Height = 38;
            btnOrder.Location = new Point(20, 290);
            btnOrder.FlatStyle = FlatStyle.Flat;
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.BackColor = Color.FromArgb(255, 182, 193);
            btnOrder.ForeColor = Color.White;
            btnOrder.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnOrder.Click += (s, e) =>
            {
                Menu menu = new Menu();
                menu.Show();
                this.Hide();
            };

            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblRating);
            card.Controls.Add(btnOrder);

            flowLayoutPanel1.Controls.Add(card);
        }

        private void Featured4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void Menu4_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Home4_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void About4_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void Contact4_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            this.Hide();
        }

        private void OrderNow1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}