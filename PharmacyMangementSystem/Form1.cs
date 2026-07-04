using System;
using System.Windows.Forms;

namespace PharmacyMangementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "")
            {
                MessageBox.Show(
                     "الرجاء إدخال اسم المستخدم",
                    "Missing Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (txtPassword.Text == "")
            {
                MessageBox.Show(
                    "الرجاء إدخال كلمة المرور",
                    "Missing Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (txtUsername.Text != "Mohammed")
            {
                MessageBox.Show(
                    "اسم المستخدم غير موجود",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else if (txtPassword.Text != "1234")
            {
                MessageBox.Show(
                    "كلمة المرور غير صحيحة",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show(
                    "مرحباً محمد",
                    "تم تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MainMenu frm = new MainMenu();
                frm.SetCurrentUser(txtUsername.Text);

                frm.Show();
                this.Hide();
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result;

            result = MessageBox.Show(
                "هل تريد الخروج من البرنامج؟",
                "خروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
   
}