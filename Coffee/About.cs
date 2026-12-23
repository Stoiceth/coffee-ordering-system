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
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();

            this.Size = new Size(1200, 700);
            this.MinimumSize = new Size(1200, 700);
            this.MaximumSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Home3_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void Menu3_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();

        }

        private void About3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You're at the current page");
        }

        private void Featured3_Click(object sender, EventArgs e)
        {
            Featured featured = new Featured();
            featured.Show();
            this.Hide();
        }

        private void Contact3_Click(object sender, EventArgs e)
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

        private void About_Load(object sender, EventArgs e)
        {
            Home3.Parent = pictureBox1;
            Menu3.Parent = pictureBox1;
            About3.Parent = pictureBox1;
            Featured3.Parent = pictureBox1;
            Contact3.Parent = pictureBox1;
            btnViewOrders.Parent = pictureBox1;

            Home3.BackColor = Color.Transparent;
            Menu3.BackColor = Color.Transparent;
            About3.BackColor = Color.Transparent;
            Featured3.BackColor = Color.Transparent;
            Contact3.BackColor = Color.Transparent;
            btnViewOrders.BackColor = Color.Transparent;

            Home3.FlatStyle = FlatStyle.Flat;
            Menu3.FlatStyle = FlatStyle.Flat;
            About3.FlatStyle = FlatStyle.Flat;
            Featured3.FlatStyle = FlatStyle.Flat;
            Contact3.FlatStyle = FlatStyle.Flat;
            btnViewOrders.FlatStyle = FlatStyle.Flat;

            Home3.FlatAppearance.BorderSize = 0;
            Menu3.FlatAppearance.BorderSize = 0;
            About3.FlatAppearance.BorderSize = 0;
            Featured3.FlatAppearance.BorderSize = 0;
            Contact3.FlatAppearance.BorderSize = 0;
            btnViewOrders.FlatAppearance.BorderSize = 0;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
