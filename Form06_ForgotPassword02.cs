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
    public partial class Form06_ForgotPassword02 : Form
    {
        public Form06_ForgotPassword02()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form05_ForgotPassword01 form05 = new Form05_ForgotPassword01();
            form05.ShowDialog();
        }

        private void btConfirm_Click(object sender, EventArgs e)
        {
            Form07_ForgotPassword03 form07 = new Form07_ForgotPassword03();
            form07.ShowDialog();
            this.Hide();
        }

        private void Form06_ForgotPassword02_Load(object sender, EventArgs e)
        {

        }
    }
}
