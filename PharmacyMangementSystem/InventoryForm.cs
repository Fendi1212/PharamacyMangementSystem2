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
    public partial class InventoryForm : Form
    {
        public InventoryForm()
        {
            InitializeComponent();
           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void LoadInventory()
        {
            dgvInventory.Rows.Clear();

            foreach (var med in DataStore.Medicines)
            {
                int rowIndex = dgvInventory.Rows.Add(med.ID, med.Name, med.Category, med.Price, med.Quantity, med.Expiry);

                // Highlight low stock (quantity < 10) in red
                if (int.TryParse(med.Quantity, out int qty) && qty < 10)
                {
                    dgvInventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار دواء لحذفه");
                return;
            }

            string id = dgvInventory.CurrentRow.Cells[0].Value.ToString();

            var medToRemove = DataStore.Medicines.FirstOrDefault(m => m.ID == id);
            if (medToRemove != null)
            {
                DataStore.Medicines.Remove(medToRemove);
                LoadInventory(); // refresh grid
            }
        }

        private void btnUpdateQuantity_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("الرجاء اختيار دواء");
                return;
            }

            string id = dgvInventory.CurrentRow.Cells[0].Value.ToString();
            var med = DataStore.Medicines.FirstOrDefault(m => m.ID == id);

            if (med == null) return;

            if (string.IsNullOrWhiteSpace(txtNewQuantity.Text))
            {
                MessageBox.Show("الرجاء إدخال الكمية الجديدة");
                return;
            }

            med.Quantity = txtNewQuantity.Text;
            LoadInventory();
            txtNewQuantity.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu frm = new MainMenu();
            frm.Show();
            this.Close();
        }
    }
}
