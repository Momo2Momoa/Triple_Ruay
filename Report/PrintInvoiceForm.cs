using Microsoft.Reporting.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Ruay_Ruay_Ruay.Report
{
    public partial class PrintInvoiceForm : Form
    {
        public PrintInvoiceForm()
        {
            InitializeComponent();
        }

        private void PrintInvoiceForm_Load(object sender, EventArgs e)
        {
            string ConnectionString = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
            MySqlConnection con = new MySqlConnection(ConnectionString);
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM view_print_invoice_details WHERE Inv_ID = (SELECT MAX(Inv_ID) FROM view_print_invoice_details) group by SupName", con);
            DataSet1 ds = new DataSet1();
            da.Fill(ds, "DataTable_Invoice");

            ReportDataSource datasource = new ReportDataSource("DataSet_Report", ds.Tables[0]);

            this.reportViewer2.LocalReport.DataSources.Clear();
            this.reportViewer2.LocalReport.DataSources.Add(datasource);
            this.reportViewer2.RefreshReport();
        }

        private void Print_Slip_Click(object sender, EventArgs e)
        {

        }
    }
}
