using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Coffee
{
    public partial class Menu : Form
    {
        List<OrderItem> cartItems = new List<OrderItem>();

        public Menu()
        {
            InitializeComponent();

            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(1200, 700);
            this.MaximumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Home_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void About2_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void Menu2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void Featured2_Click(object sender, EventArgs e)
        {
            Featured featured = new Featured();
            featured.Show();
            this.Hide();
        }

        private void Contact2_Click(object sender, EventArgs e)
        {
            Contact contact = new Contact();
            contact.Show();
            this.Hide();
        }

        private void OrderNow1_Click(object sender, EventArgs e)
        {
            Orders ordersForm = new Orders(cartItems);
            ordersForm.Show();
        }

        private void RoundButton(Button btn)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(btn.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(btn.Width - 20, btn.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, btn.Height - 20, 20, 20, 90, 90);

            path.CloseFigure();

            btn.Region = new Region(path);
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(245, 245, 245);

            Home2.Parent = pictureBox1;
            Menu2.Parent = pictureBox1;
            About2.Parent = pictureBox1;
            Featured2.Parent = pictureBox1;
            Contact2.Parent = pictureBox1;
            btnOrderNow.Parent = pictureBox1;

            Home2.BackColor = Color.Transparent;
            Menu2.BackColor = Color.Transparent;
            About2.BackColor = Color.Transparent;
            Featured2.BackColor = Color.Transparent;
            Contact2.BackColor = Color.Transparent;
            btnOrderNow.BackColor = Color.Transparent;

            Home2.FlatStyle = FlatStyle.Flat;
            Menu2.FlatStyle = FlatStyle.Flat;
            About2.FlatStyle = FlatStyle.Flat;
            Featured2.FlatStyle = FlatStyle.Flat;
            Contact2.FlatStyle = FlatStyle.Flat;
            btnOrderNow.FlatStyle = FlatStyle.Flat;

            Home2.FlatAppearance.BorderSize = 0;
            Menu2.FlatAppearance.BorderSize = 0;
            About2.FlatAppearance.BorderSize = 0;
            Featured2.FlatAppearance.BorderSize = 0;
            Contact2.FlatAppearance.BorderSize = 0;
            btnOrderNow.FlatAppearance.BorderSize = 0;

            flowLayoutPanel1.BackColor = Color.FromArgb(255, 240, 245);
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;

            MakeCategoryButton(btnCoffee, true);
            MakeCategoryButton(btnNonCoffee, false);
            MakeCategoryButton(btnPastries, false);

            btnCoffee_Click(sender, e);

            RoundButton(btnViewOrders);
            btnViewOrders.FlatStyle = FlatStyle.Flat;
            btnViewOrders.FlatAppearance.BorderSize = 0;
            btnViewOrders.TabStop = false;
            btnViewOrders.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnViewOrders.FlatAppearance.MouseDownBackColor = Color.Transparent;

            flowLayoutPanel1.Left = (this.ClientSize.Width - flowLayoutPanel1.Width) / 2;
        }

        private void MakeCategoryButton(Button btn, bool active)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            if (active)
            {
                btn.BackColor = Color.FromArgb(255, 182, 193); // Pink
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.FromArgb(255, 240, 245); // Light Pink
                btn.ForeColor = Color.Black;
            }
        }

            private void btnCoffee_Click(object sender, EventArgs e)
            {
                flowLayoutPanel1.Controls.Clear();

                MakeCategoryButton(btnCoffee, true);
                MakeCategoryButton(btnNonCoffee, false);
                MakeCategoryButton(btnPastries, false);

                AddCard("Americano", "₱130", @"CoffeeImages\americano.png");
                AddCard("Coffee Latte", "₱130", @"CoffeeImages\caramel_latte.png");
                AddCard("Vanilla Latte", "₱130", @"CoffeeImages\vanilla_latte.png");
                AddCard("Taro Coffee", "₱130", @"CoffeeImages\taro_coffee.png");
            }

            private void btnNonCoffee_Click(object sender, EventArgs e)
            {
                flowLayoutPanel1.Controls.Clear();

                MakeCategoryButton(btnCoffee, false);
                MakeCategoryButton(btnNonCoffee, true);
                MakeCategoryButton(btnPastries, false);

                AddCard("Matcha", "₱130", @"CoffeeImages\matcha.png");
                AddCard("Chocolate", "₱99", @"CoffeeImages\chocolate.png");
                AddCard("Chocolate Caramel", "₱130", @"CoffeeImages\chocolate_caramel.png");
                AddCard("Caramel Milk", "₱130", @"CoffeeImages\carmel_milk.png");
                AddCard("Vanilla Milk", "₱130", @"CoffeeImages\vanilla_milk.png");
                AddCard("Strawberry", "₱99", @"CoffeeImages\strawberry.png");
                AddCard("Taro", "₱99", @"CoffeeImages\taro.png");
            }

            private void btnPastries_Click(object sender, EventArgs e)
            {
                flowLayoutPanel1.Controls.Clear();

                MakeCategoryButton(btnCoffee, false);
                MakeCategoryButton(btnNonCoffee, false);
                MakeCategoryButton(btnPastries, true);

                AddCard("Brownie", "₱50", @"CoffeeImages\brownie.png");
                AddCard("Choco Chips", "₱49", @"CoffeeImages\choco_chips.png");
                AddCard("Classic Croissants", "₱45", @"CoffeeImages\croissants.png");
                AddCard("Macaroons", "₱39", @"CoffeeImages\macaroons.png");
                AddCard("Cinnamon Roll", "₱49", @"CoffeeImages\cinnamon_roll.png");
                AddCard("Pretzel", "₱40", @"CoffeeImages\pritzel.png");
            }

        private void AddCard(string product, string price, string imagePath)
        {
            Panel card = new Panel();
            card.Width = 340;
            card.Height = 360;
            card.BackColor = Color.FromArgb(255, 245, 248);
            card.Margin = new Padding(15);

            PictureBox pic = new PictureBox();
            pic.Width = 300;
            pic.Height = 220;
            pic.Location = new Point(20, 10);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.Transparent;

            if (File.Exists(imagePath))
            {
                pic.Image = Image.FromFile(imagePath);
            }

            Label lblName = new Label();
            lblName.Text = product;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(180, 0, 90);
            lblName.Location = new Point(20, 245);
            lblName.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = price;
            lblPrice.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblPrice.ForeColor = Color.DeepPink;
            lblPrice.Location = new Point(260, 245);
            lblPrice.AutoSize = true;

            Button btnOrder = new Button();
            btnOrder.Text = "Add to Order";
            btnOrder.Width = 300;
            btnOrder.Height = 38;
            btnOrder.Location = new Point(20, 295);
            btnOrder.FlatStyle = FlatStyle.Flat;
            btnOrder.FlatAppearance.BorderSize = 0;
            btnOrder.BackColor = Color.FromArgb(255, 182, 193);
            btnOrder.ForeColor = Color.White;
            btnOrder.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnOrder.MouseEnter += (s, e) =>
            {
                btnOrder.BackColor = Color.FromArgb(255, 105, 180);
            };

            btnOrder.MouseLeave += (s, e) =>
            {
                btnOrder.BackColor = Color.FromArgb(255, 182, 193);
            };

            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(btnOrder);

            flowLayoutPanel1.Controls.Add(card);

            btnOrder.Click += (s, e) =>
            {
                OrderItem existingItem = cartItems.Find(item => item.Product == product);

                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cartItems.Add(new OrderItem
                    {
                        Product = product,
                        Price = Convert.ToDouble(price.Replace("₱", "")),
                        Quantity = 1,
                        ImagePath = imagePath
                    });
                }

                MessageBox.Show(product + " added to cart!");
            };

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}