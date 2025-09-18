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
    public partial class Form05_ForgotPassword01 : Form
    {
        public Form05_ForgotPassword01()
        {
            InitializeComponent();
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form01_Login form01 = new Form01_Login();
            form01.ShowDialog();
        }

        private void btSentOTPConfirm_Click(object sender, EventArgs e)
        {
            if (txtTelphone.TextLength == 10)
            {
                Form06_ForgotPassword02 form06 = new Form06_ForgotPassword02();
                form06.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("เบอร์โทรศัพท์ไม่ถูกต้อง");
                txtTelphone.Clear();
                txtTelphone.Focus();
            }
        }

        private void Form05_ForgotPassword01_Load(object sender, EventArgs e)
        {

        }
    }
}
