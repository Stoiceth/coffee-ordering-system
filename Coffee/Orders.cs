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

    public partial class Orders : Form
    {
        List<OrderItem> currentOrders;
        public Orders(List<OrderItem> orders)
        {
            InitializeComponent();

            currentOrders = orders;

            RefreshOrders();

            
            
        }

        private void Orders_Load(object sender, EventArgs e)
        {
            this.Size = new Size(792, 735);
            this.MinimumSize = new Size(792, 735);
            this.MaximumSize = new Size(792, 735);

            comboBoxPayment.Items.Clear();
            comboBoxPayment.Items.Add("Cash");
            comboBoxPayment.Items.Add("GCash");
            comboBoxPayment.Text = "Select Payment";

            lblLocation.Visible = false;
            txtLocation.Visible = false;
            pictureBoxQR.Visible = false;
        }

        private void btnBuyNow_Click(object sender, EventArgs e)
        {
            

            if (comboBoxPayment.Text == "" || comboBoxPayment.Text == "Select Payment")
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            if (txtLocation.Text == "")
            {
                MessageBox.Show("Please enter your delivery location.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Confirm order?",
                "Checkout",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.No)
            {
                return;
            }

            string receipt = "J.Z CAFE RECEIPT\n\n";
            double total = 0;

            foreach (OrderItem item in currentOrders)
            {
                receipt += item.Product +
                           " x" + item.Quantity +
                           " = ₱" + item.Total.ToString("0.00") + "\n";

                total += item.Total;
            }

            receipt += "\nTotal: ₱" + total.ToString("0.00");
            receipt += "\n\nPayment Method: " + comboBoxPayment.Text;
            receipt += "\nLocation: " + txtLocation.Text;
            receipt += "\n\nThank you for your order!";

            MessageBox.Show(receipt, "Receipt");

            currentOrders.Clear();

            Home home = new Home();
            home.Show();

            Application.OpenForms["Menu"]?.Close();

            this.Close();
            
        }

        
        private void RefreshOrders()
        {
            flowOrders.Controls.Clear();

            double subtotal = 0;

            if (currentOrders.Count == 0)
            {
                labelNoOrder.Text = "No order yet";
                labelNoOrder.Visible = true;


                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                pictureBox3.Visible = false;
                label1.Visible = false;
                label2.Visible = false;
                flowOrders.Visible = false;
                comboBoxPayment.Visible = false;
                labelTotal.Visible = false;
                btnBuyNow.Visible = false;
            }
            else
            {
                labelNoOrder.Visible = false;

                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                pictureBox3.Visible = true;
                label1.Visible = true;
                label2.Visible = true;
                flowOrders.Visible = true;
                comboBoxPayment.Visible = true;
                labelTotal.Visible = true;
                labelTotal.Visible = true;
                btnBuyNow.Visible = true;

                foreach (OrderItem item in currentOrders)
                {
                    AddOrderCard(item);
                    subtotal += item.Total;
                }

                labelTotal.Text = "Total: ₱" + subtotal.ToString("0.00");
            }
        }

        private void AddOrderCard(OrderItem item)
        {
            PictureBox pic = new PictureBox();
            pic.Width = 70;
            pic.Height = 70;
            pic.Location = new Point(10, 10);
            pic.SizeMode = PictureBoxSizeMode.StretchImage;

            if (System.IO.File.Exists(item.ImagePath))
            {
                pic.Image = Image.FromFile(item.ImagePath);
            }

            Panel card = new Panel();
            card.Width = 400;
            card.Height = 90;
            card.BackColor = Color.White;
            card.Margin = new Padding(10);

            Label lblName = new Label();
            lblName.Text = item.Product;
            lblName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblName.Location = new Point(95, 10);
            lblName.AutoSize = true;

            Label lblQty = new Label();
            lblQty.Text = "Qty: " + item.Quantity;
            lblQty.Location = new Point(95, 40);
            lblQty.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = "₱" + item.Total.ToString("0.00");
            lblPrice.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPrice.Location = new Point(300, 30);
            lblPrice.AutoSize = true;

            Button btnMinus = new Button();
            btnMinus.Text = "-";
            btnMinus.Width = 30;
            btnMinus.Height = 25;
            btnMinus.Location = new Point(90, 38);

            Button btnPlus = new Button();
            btnPlus.Text = "+";
            btnPlus.Width = 30;
            btnPlus.Height = 25;
            btnPlus.Location = new Point(160, 38);

            Button btnDelete = new Button();
            btnDelete.Text = "X";
            btnDelete.Width = 30;
            btnDelete.Height = 25;
            btnDelete.Location = new Point(360, 5);

            btnMinus.Click += (s, e) =>
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    currentOrders.Remove(item);
                }

                RefreshOrders();
            };

            btnPlus.Click += (s, e) =>
            {
                item.Quantity++;
                RefreshOrders();
            };

            btnDelete.Click += (s, e) =>
            {
                currentOrders.Remove(item);
                RefreshOrders();
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblQty);
            card.Controls.Add(lblPrice);
            card.Controls.Add(btnMinus);
            card.Controls.Add(btnPlus);
            card.Controls.Add(btnDelete);
            card.Controls.Add(pic);

            flowOrders.Controls.Add(card);
        }

        private void listBoxOrders_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelTotal_Click(object sender, EventArgs e)
        {

        }

        private void labelNoOrder_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxPayment_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLocation.Visible = true;
            lblLocation.Visible = true;

            if (comboBoxPayment.Text == "GCash")
            {
                pictureBoxQR.Visible = true;
                
            }
            else
            {
                pictureBoxQR.Visible = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {

        }
    }   
}
