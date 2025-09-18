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
    public partial class Form03_ApplyMember02 : Form
    {
        public Form03_ApplyMember02()
        {
            InitializeComponent();
        }

        private void Form03_ApplyMember02_Load(object sender, EventArgs e)
        {

        }

        private void btBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form02_ApplyMember01 form02 = new Form02_ApplyMember01();
            form02.ShowDialog();
        }

        private void txtOTP_TextChanged(object sender, EventArgs e)
        {

        }

        private void btConfirm_Click(object sender, EventArgs e)
        {
            this.Close();
            Form04_ApplyMember03 form04 = new Form04_ApplyMember03();
            form04.ShowDialog();
        }
    }
}
