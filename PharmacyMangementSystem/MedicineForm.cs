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
using PharmacyMangementSystem.Models;

namespace PharmacyMangementSystem
{
    public partial class MedicineForm : Form

    {


        public MedicineForm()

        {
            InitializeComponent();


        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("الرجاء إدخال اسم الدواء");
                return;
            }
            double price;

            if (!double.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("يجب أن يكون السعر رقماً");
                return;
            }
            int qty;

            if (!int.TryParse(txtQuantity.Text, out qty))
            {
                MessageBox.Show("يجب أن تكون الكمية رقماً"
                    );
                return;
            }
            if (!Regex.IsMatch(txtName.Text, @"^[a-zA-Z ]+$"))
            {
                MessageBox.Show("يجب أن يحتوي اسم الدواء على أحرف فقط");
                return;
            }

            if (!mtxtExpiry.MaskCompleted)
            {
                MessageBox.Show("الرجاء إدخال تاريخ الصلاحية");
                return;
            }
            Medicine medicine = new Medicine();
            medicine.ID = txtID.Text;
            medicine.Name = txtName.Text;
            medicine.Category = cmbCategory.Text;
            medicine.Price = txtPrice.Text;
            medicine.Quantity = txtQuantity.Text;
            medicine.Expiry = mtxtExpiry.Text;

            DataStore.Medicines.Add(medicine);

            LoadGrid(); // refresh the whole grid from DataStore, no more manual row-add

            dgvMedicine.Rows.Add(
                txtID.Text,
                txtName.Text,
                cmbCategory.Text,
                txtPrice.Text,
                txtQuantity.Text,
                mtxtExpiry.Text);

            MessageBox.Show("تمت إضافة الدواء بنجاح");

            txtID.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtPrice.Clear();
            txtQuantity.Clear();
            mtxtExpiry.Clear();

            txtID.Focus();




        }

        private void dgvMedicine_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvMedicine.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtName.Text = dgvMedicine.Rows[e.RowIndex].Cells[1].Value.ToString();
                cmbCategory.Text = dgvMedicine.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtPrice.Text = dgvMedicine.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtQuantity.Text = dgvMedicine.Rows[e.RowIndex].Cells[4].Value.ToString();
                mtxtExpiry.Text = dgvMedicine.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.CurrentRow != null)
            {
                dgvMedicine.CurrentRow.Cells[0].Value = txtID.Text;
                dgvMedicine.CurrentRow.Cells[1].Value = txtName.Text;
                dgvMedicine.CurrentRow.Cells[2].Value = cmbCategory.Text;
                dgvMedicine.CurrentRow.Cells[3].Value = txtPrice.Text;
                dgvMedicine.CurrentRow.Cells[4].Value = txtQuantity.Text;
                dgvMedicine.CurrentRow.Cells[5].Value = mtxtExpiry.Text;

                MessageBox.Show("تم تعديل بيانات الدواء بنجاح");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show(
                    "هل تريد حذف هذا الدواء؟",
                    "تأكيد الحذف",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvMedicine.Rows.Remove(dgvMedicine.CurrentRow);

                    MessageBox.Show("تم حذف الدواء بنجاح");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu frm = new MainMenu();
            frm.Show();
            this.Close();
        }

        private void MedicineForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvMedicine.Rows.Clear();

            foreach (var med in DataStore.Medicines)
            {
                dgvMedicine.Rows.Add(med.ID, med.Name, med.Category, med.Price, med.Quantity, med.Expiry);
            }
        }
    }
}


