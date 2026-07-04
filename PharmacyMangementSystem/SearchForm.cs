using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using PharmacyMangementSystem.Models;





namespace PharmacyMangementSystem
{
    public partial class Search : Form
    {
        public Search()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchName.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("الرجاء إدخال اسم الدواء");
                return;
            }

            var results = DataStore.Medicines
                .Where(m => m.Name.Contains(keyword))
                .ToList();

            dgvResults.DataSource = null;
            dgvResults.DataSource = results;

            if (results.Count == 0)
            {
                MessageBox.Show("لم يتم العثور على الدواء");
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
