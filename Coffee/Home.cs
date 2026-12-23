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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(1200, 700);
            this.MaximumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Home1.Parent = pictureBox1;
            Menu1.Parent = pictureBox1;
            About1.Parent = pictureBox1;
            Featured1.Parent = pictureBox1;
            Contact2.Parent = pictureBox1;
            btnViewOrders.Parent = pictureBox1;

            Home1.BackColor = Color.Transparent;
            Menu1.BackColor = Color.Transparent;
            About1.BackColor = Color.Transparent;
            Featured1.BackColor = Color.Transparent;
            Contact2.BackColor = Color.Transparent;
            btnViewOrders.BackColor = Color.Transparent;

            Home1.FlatStyle = FlatStyle.Flat;
            Menu1.FlatStyle = FlatStyle.Flat;
            About1.FlatStyle = FlatStyle.Flat;
            Featured1.FlatStyle = FlatStyle.Flat;
            Contact2.FlatStyle = FlatStyle.Flat;
            btnViewOrders.FlatStyle = FlatStyle.Flat;

            Home1.FlatAppearance.BorderSize = 0;
            Menu1.FlatAppearance.BorderSize = 0;
            About1.FlatAppearance.BorderSize = 0;
            Featured1.FlatAppearance.BorderSize = 0;
            Contact2.FlatAppearance.BorderSize = 0;
            btnViewOrders.FlatAppearance.BorderSize = 0;

           
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void About1_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
            this.Hide();
        }

        private void Home1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void Featured1_Click(object sender, EventArgs e)
        {
            Featured featured = new Featured();
            featured.Show();
            this.Hide();
        }

        private void Contact1_Click(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void lblBrandName_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}