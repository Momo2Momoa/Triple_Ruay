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
    public partial class Form07_ForgotPassword03 : Form
    {
        public Form07_ForgotPassword03()
        {
            InitializeComponent();
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form06_ForgotPassword02 form06 = new Form06_ForgotPassword02();
            form06.ShowDialog();
        }

        private void btConfirm_Click(object sender, EventArgs e)
        {
            this.Close();
            Form01_Login form = new Form01_Login();
            form.ShowDialog();
        }

        private void Form07_ForgotPassword03_Load(object sender, EventArgs e)
        {

        }
    }
}
