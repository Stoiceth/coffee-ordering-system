using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffee
{
    public partial class Contact : Form
    {
        public Contact()
        {
            InitializeComponent();

            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(1200, 700);
            this.MaximumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

           
        }

        private void Contact5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void Home5_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void Menu5_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void About5_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void Featured5_Click(object sender, EventArgs e)
        {
            Featured featured = new Featured();
            featured.Show();
            this.Hide();
        }

        private void OrderNow1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Contact_Load(object sender, EventArgs e)
        {
            
            // TEXTBOX STYLE
            txtEmail.BackColor = Color.FromArgb(255, 240, 245); // light pink
            txtEmail.ForeColor = Color.DeepPink;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;

            // BUTTON STYLE
            btnSubscribe.BackColor = Color.FromArgb(255, 182, 193);
            btnSubscribe.ForeColor = Color.White;
            btnSubscribe.FlatStyle = FlatStyle.Flat;
            btnSubscribe.FlatAppearance.BorderSize = 0;
            btnSubscribe.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            RoundButton(btnSubscribe);

            // HOVER EFFECT
            btnSubscribe.MouseEnter += (s, ev) =>
            {
                btnSubscribe.BackColor = Color.FromArgb(255, 105, 180);
            };

            btnSubscribe.MouseLeave += (s, ev) =>
            {
                btnSubscribe.BackColor = Color.FromArgb(255, 182, 193);
            };

            Home5.Parent = pictureBox1;
            Menu5.Parent = pictureBox1;
            About5.Parent = pictureBox1;
            Featured5.Parent = pictureBox1;
            Contact5.Parent = pictureBox1;
            btnViewOrders.Parent = pictureBox1;

            Home5.BackColor = Color.Transparent;
            Menu5.BackColor = Color.Transparent;
            About5.BackColor = Color.Transparent;
            Featured5.BackColor = Color.Transparent;
            Contact5.BackColor = Color.Transparent;
            btnViewOrders.BackColor = Color.Transparent;

            Home5.FlatStyle = FlatStyle.Flat;
            Menu5.FlatStyle = FlatStyle.Flat;
            About5.FlatStyle = FlatStyle.Flat;
            Featured5.FlatStyle = FlatStyle.Flat;
            Contact5.FlatStyle = FlatStyle.Flat;
            btnViewOrders.FlatStyle = FlatStyle.Flat;

            Home5.FlatAppearance.BorderSize = 0;
            Menu5.FlatAppearance.BorderSize = 0;
            About5.FlatAppearance.BorderSize = 0;
            Featured5.FlatAppearance.BorderSize = 0;
            Contact5.FlatAppearance.BorderSize = 0;
            btnViewOrders.FlatAppearance.BorderSize = 0;
        }
        private void RoundButton(Button btn)
        {
            System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(btn.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(btn.Width - 20, btn.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, btn.Height - 20, 20, 20, 90, 90);

            path.CloseFigure();
            btn.Region = new Region(path);
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblBrandName_Click(object sender, EventArgs e)
        {

        }

        private void CoffeeLogo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void btnFeatured_Click(object sender, EventArgs e)
        {
            Featured featured = new Featured();
            featured.Show();
            this.Hide();
        }

        private void btnSubscribe_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                MessageBox.Show("Please enter your email first.");
            }
            else
            {
                MessageBox.Show("Thank you for subscribing!");
                txtEmail.Clear();
            }
        }
    }
}
