using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyMangementSystem
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }
        public void SetCurrentUser(string username)
        {
           // lblCurrentUser.Text = "👤 المستخدم الحالي: محمد: " + username;
        }
        private void main_Load(object sender, EventArgs e)
        {

        }
        private void BtnMedicine_Click(object sender, EventArgs e)
        {
            MedicineForm frm = new MedicineForm();
            frm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ReportsFormcs report = new ReportsFormcs();
            report.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result;

            result = MessageBox.Show(
                "هل تريد الخروج من البرنامج?",
                "خروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SalesForm sale = new SalesForm();
            sale.Show();
            this.Close();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            InventoryForm invectory = new InventoryForm();
            invectory.Show();
            this.Close();
        

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Search search = new Search();
            search.Show();
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    
}
