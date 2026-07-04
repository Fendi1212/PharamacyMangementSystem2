using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Linq;
using PharmacyMangementSystem.Models;

namespace PharmacyMangementSystem
{
    public partial class ReportsFormcs : Form
    {
        public ReportsFormcs()
        {
            InitializeComponent();
        }

        private void lblTotalMedicines_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) 
        {
            //kkkkkkkkk
        }

        private void ReportsFormcs_Load(object sender, EventArgs e)
        {
            LoadReport();
        }
        private void LoadReport()
        {
            // Total medicines
            lblTotalMedicines.Text = "عدد الأدوية: " + DataStore.Medicines.Count;

            // Total stock value = sum of (price * quantity) for all medicines
            double totalValue = 0;
            foreach (var med in DataStore.Medicines)
            {
                if (double.TryParse(med.Price, out double price) &&
                    int.TryParse(med.Quantity, out int qty))
                {
                    totalValue += price * qty;
                }
            }
            lblTotalStockValue.Text = "قيمة المخزون: " + totalValue;

            // Low stock items (quantity < 10)
            var lowStock = DataStore.Medicines
                .Where(m => int.TryParse(m.Quantity, out int q) && q < 10)
                .ToList();

            lblLowStockCount.Text = "أدوية منخفضة المخزون: " + lowStock.Count;

            dgvLowStock.Rows.Clear();
            foreach (var med in lowStock)
            {
                dgvLowStock.Rows.Add(med.ID, med.Name, med.Quantity);
            }

            // Sales log
            dgvSalesLog.Rows.Clear();
            foreach (var sale in DataStore.SalesLog)
            {
                dgvSalesLog.Rows.Add(sale.MedicineID, sale.MedicineName, sale.QuantitySold, sale.TotalPrice, sale.DateSold.ToString("g"));
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu frm = new MainMenu();
            frm.Show();
            this.Close();

        }
    }
}
