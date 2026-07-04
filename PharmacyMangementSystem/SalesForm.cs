using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyMangementSystem.Models;
using System.Linq;

namespace PharmacyMangementSystem
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            LoadSalesGrid();
        }

        private void LoadSalesGrid()
        {
            dgvSales.Rows.Clear();
            foreach (var med in DataStore.Medicines)
            {
                dgvSales.Rows.Add(med.ID, med.Name, med.Category, med.Price, med.Quantity, med.Expiry);
            }

        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (dgvSales.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار دواء");
                return;
            }

            string id = dgvSales.CurrentRow.Cells[0].Value.ToString();
            var med = DataStore.Medicines.FirstOrDefault(m => m.ID == id);

            if (med == null) return;

            if (!int.TryParse(txtSaleQuantity.Text, out int saleQty) || saleQty <= 0)
            {
                MessageBox.Show("الرجاء إدخال كمية صحيحة");
                return;
            }

            if (!int.TryParse(med.Quantity, out int currentStock))
            {
                MessageBox.Show("خطأ في بيانات الكمية");
                return;
            }

            if (saleQty > currentStock)
            {
                MessageBox.Show("الكمية المطلوبة غير متوفرة في المخزون");
                return;
            }

            // Deduct stock
            currentStock -= saleQty;
            med.Quantity = currentStock.ToString();

            // Calculate total price
            if (double.TryParse(med.Price, out double unitPrice))
            {
                double total = unitPrice * saleQty;
                lblTotal.Text = $"الإجمالي: {total}";
                DataStore.SalesLog.Add(new Sale
                {
                    MedicineID = med.ID,
                    MedicineName = med.Name,
                    QuantitySold = saleQty,
                    TotalPrice = total,
                    DateSold = DateTime.Now
                });
            }

            LoadSalesGrid();
            txtSaleQuantity.Clear();

            MessageBox.Show("تمت عملية البيع بنجاح");
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu frm = new MainMenu();
            frm.Show();
            this.Close();
            
        }
    }
}
