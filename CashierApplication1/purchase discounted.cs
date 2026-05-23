using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplication1
{
    public partial class purchase_discounted : Form
    {
        private object lblChange;
        private DiscountedItem item;

        public purchase_discounted()
        {
            InitializeComponent();
        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtItem.Text;
                double price = Convert.ToDouble(txtPrice.Text);
                int quantity = Convert.ToInt32(txtQuantity.Text);
                double discount = Convert.ToDouble(txtDiscount.Text);

                item = new DiscountedItem(name, price, quantity, discount);
                lblTotal.Text = item.getTotalPrice().ToString("0.00");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values in the input boxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Triggers when your Submit button is clicked
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (item != null)
            {
                try
                {
                    double paymentReceived = Convert.ToDouble(txtPayment.Text);
                    item.setPayment(paymentReceived);

                    lblChange.Text = item.getChange().ToString("0.00");
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter a valid payment amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please compute total before making a payment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

       
        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
    