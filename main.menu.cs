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

        private void main_Load(object sender, EventArgs e)
        {

        }
        private void BtnMedicine_Click(object sender, EventArgs e)
        {
            MedicineForm frm = new MedicineForm();
            frm.Show();
        }
    }
    
}
