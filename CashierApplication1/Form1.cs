using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication1
{
    public partial class Form1 : Form
    {
        private object currentCashier;

        public Form1()
        {
            InitializeComponent();
        }

private void button1_Click(object sender, EventArgs e)
        {
            string inputUser = textBox1.Text; 
            string inputPass = textBox2.Text;
                
        
            if (!currentCashier.validateLogin(inputUser, inputPass))
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
              
                MessageBox.Show(text: $"Welcome {currentCashier.getFullName()} of {currentCashier.getDepartment()}!", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();

            
                purchase_discounted purchaseWindow = new purchase_discounted();
                purchaseWindow.ShowDialog();

                textBox1.Clear();
                textBox2.Clear();
                this.Show();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}