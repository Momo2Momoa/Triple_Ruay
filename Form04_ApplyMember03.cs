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
    public partial class Form04_ApplyMember03 : Form
    {
        public Form04_ApplyMember03()
        {
            InitializeComponent();
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Form03_ApplyMember02 form03 = new Form03_ApplyMember02();
            form03.ShowDialog();
        }

        private void btConfirm_Click(object sender, EventArgs e)
        {
            this.Close();
            Form01_Login form01 = new Form01_Login();
            form01.ShowDialog();
        }

        private void Form04_ApplyMember03_Load(object sender, EventArgs e)
        {

        }
    }
}
