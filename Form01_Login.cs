using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form01_Login : Form
    {
        private readonly DatabaseConnection dbcon;
        public Form01_Login()
        {
            InitializeComponent();
            dbcon = new DatabaseConnection();
            this.ActiveControl = txtUsername;
            txtUsername.Focus();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btLOGIN_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pwd = txtPassword.Text;
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบ");
                return;
            }

            if (dbcon.ValidateUser(user, pwd))
            {
                Form08_Main form08 = new Form08_Main();
                form08.Show();
                this.Hide();
                //this.Close();
            }
            else
            {
                MessageBox.Show("username หรือ password ไม่ถูกต้อง");
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
            }

           
        }

        private void btForgotPassword_Click(object sender, EventArgs e)
        {
            Form05_ForgotPassword01 form05 = new Form05_ForgotPassword01();
            form05.Show();
            this.Hide();
        }

        private void btApplyMember_Click(object sender, EventArgs e)
        {
            Form02_ApplyMember01 form02 = new Form02_ApplyMember01();
            form02.Show();
            this.Hide();
        }

        private void Form01_Login_Load(object sender, EventArgs e)
        {

        }
    }
}
