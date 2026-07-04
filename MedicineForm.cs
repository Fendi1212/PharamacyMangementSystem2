using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace PharmacyMangementSystem
{
    public partial class MedicineForm : Form
    {
        public MedicineForm()
        {
            InitializeComponent();
        }

        private void Medicine_Load(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Enter Medicine Name");
                return;
            }
            double price;

            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number");
                return;
            }
            int qty;

            if (!int.TryParse(txtQuantity.Text, out qty))
            {
                MessageBox.Show("Quantity must be a number");
                return;
            }
            if (!Regex.IsMatch(txtName.Text, @"^[a-zA-Z ]+$"))
            {
                MessageBox.Show("Medicine name must contain letters only");
                return;
            }
            if (!mtxtExpiry.MaskCompleted)
            {
                MessageBox.Show("Enter expiry date");
                return;
            }
            MessageBox.Show("Medicine Added Successfully");
        }
    }
    
}

