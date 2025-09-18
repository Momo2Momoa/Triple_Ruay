using Microsoft.Reporting.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Ruay_Ruay_Ruay.Receive
{
    public partial class PrintReceiveForm : Form
    {
        public PrintReceiveForm()
        {
            InitializeComponent();
        }

        private void PrintReceiveForm_Load(object sender, EventArgs e)
        {
            string ConnectionString = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";

            try
            {
                using (MySqlConnection con = new MySqlConnection(ConnectionString))
                {
                    con.Open();

                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM view_print_receive WHERE SalesID = (SELECT MAX(SalesID) FROM view_print_receive)", con);
                    DataSet1 ds = new DataSet1();
                    da.Fill(ds, "DataTable_Receive");

                    ReportDataSource datasource = new ReportDataSource("DataSetReceive", ds.Tables[0]);

                    reportViewer1.LocalReport.DataSources.Clear();
                    reportViewer1.LocalReport.DataSources.Add(datasource);
                    reportViewer1.RefreshReport();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "MySQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
