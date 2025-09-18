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
    public partial class Form02_ApplyMember01 : Form
    {
        public Form02_ApplyMember01()
        {
            InitializeComponent();
        }

        private void Form02_ApplyMember01_Load(object sender, EventArgs e)
        {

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
                Form03_ApplyMember02 form03 = new Form03_ApplyMember02();
                form03.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("เบอร์มือถือไม่ถูกต้อง");
            }
        }
    }
}
