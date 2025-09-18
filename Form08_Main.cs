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
    public partial class Form08_Main : Form
    {
        public static Form08_Main Instance { get; set; }

        public Form08_Main()
        {
            InitializeComponent();
            Instance = this;
        }

        private void Form08_Main_Load(object sender, EventArgs e)
        {
            Form13_Sales form13 = Application.OpenForms.OfType<Form13_Sales>().FirstOrDefault();

            if (form13 == null || form13.IsDisposed)
            {
                form13 = new Form13_Sales();
                form13.MdiParent = this;
                form13.Dock = DockStyle.Fill;
                form13.Show();
            }
            else
            {
                form13.BringToFront();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("คุณต้องการออกจากระบบหรือไม่?", "Exit Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void StripBar_WareHouse_Click(object sender, EventArgs e)
        {
            Form09_WareHouse form09 = Application.OpenForms.OfType<Form09_WareHouse>().FirstOrDefault();

            if (form09 == null || form09.IsDisposed)
            {
                form09 = new Form09_WareHouse();
                form09.MdiParent = this;
                form09.Show();
            }
            else
            {
                form09.BringToFront();
            }
        }

        private void Manage_SupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form10_ManageSupplier form10 = Application.OpenForms.OfType<Form10_ManageSupplier>().FirstOrDefault();

            if(form10 == null || form10.IsDisposed)
            {
                form10 = new Form10_ManageSupplier();
                form10.MdiParent = this;
                form10.Show();
            }
            else
            {
                form10.BringToFront();
            }
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form11_ManageCustomer form11 = Application.OpenForms.OfType<Form11_ManageCustomer>().FirstOrDefault();

            if(form11 == null || form11.IsDisposed)
            {
                form11 = new Form11_ManageCustomer();
                form11.MdiParent = this;
                form11.Show();
            }
            else
            {
                form11.BringToFront();
            }
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Form13_Sales form13 = Application.OpenForms.OfType<Form13_Sales>().FirstOrDefault();

            if(form13 == null || form13.IsDisposed)
            {
                form13 = new Form13_Sales();
                form13.MdiParent = this;
                form13.Dock = DockStyle.Fill;
                form13.Show();
            }
            else
            {
                form13.BringToFront();
            }
        }

        private void procurementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form14_Procurement form14 = Application.OpenForms.OfType<Form14_Procurement>().FirstOrDefault();

            if(form14 == null || form14.IsDisposed)
            {
                form14 = new Form14_Procurement();
                form14.MdiParent = this;
                form14.Show();
            }
            else
            {
                form14.BringToFront();
            }
        }

        private void reportReceiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form12_Executive_Report form12 = Application.OpenForms.OfType<Form12_Executive_Report>().FirstOrDefault();

            if (form12 == null || form12.IsDisposed)
            {
                form12 = new Form12_Executive_Report();
                form12.MdiParent = this;
                form12.Show();
            }
            else
            {
                form12.BringToFront();
            }
        }

        private void reportInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form12_Executive_Report_Invoice form12_Report_Invoice = Application.OpenForms.OfType<Form12_Executive_Report_Invoice>().FirstOrDefault();
            
            if(form12_Report_Invoice == null || form12_Report_Invoice.IsDisposed)
            {
                form12_Report_Invoice = new Form12_Executive_Report_Invoice();
                form12_Report_Invoice.MdiParent = this;
                form12_Report_Invoice.Show();
            }
            else
            {
                form12_Report_Invoice.BringToFront();
            }
        }

        private void suppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form10_ManageSupplier form10 = Application.OpenForms.OfType<Form10_ManageSupplier>().FirstOrDefault();

            if (form10 == null || form10.IsDisposed)
            {
                form10 = new Form10_ManageSupplier();
                form10.MdiParent = this;
                form10.Show();
            }
            else
            {
                form10.BringToFront();
            }
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void suppliersGoodsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form15_Supplier_Good form15 = Application.OpenForms.OfType<Form15_Supplier_Good>().FirstOrDefault();

           if (form15 == null || form15.IsDisposed)
            {
                form15 = new Form15_Supplier_Good();
                form15.MdiParent = this;
                form15.Show();
            }
            else
            {
                form15.BringToFront();
            }
        }

        private void salesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form13_Sales_History form13_History = Application.OpenForms.OfType<Form13_Sales_History>().FirstOrDefault();

            if(form13_History == null || form13_History.IsDisposed)
            {
                form13_History = new Form13_Sales_History();
                form13_History.MdiParent = this;
                form13_History.Show();
            }
            else
            {
                form13_History.BringToFront();
            }
        }
    }
}
