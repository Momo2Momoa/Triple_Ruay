using Microsoft.ReportingServices.Diagnostics.Internal;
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

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form12_Executive_Report_Invoice : Form
    {
        private MySqlConnection connection;
        MySqlDataAdapter adapter;

        public Form12_Executive_Report_Invoice()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();

            InitializeComponent();

            DisplayData();
        }

        private void Form12_Executive_Report_Invoice_Load(object sender, EventArgs e)
        {
            
            dataGridViewReportInvoice.Columns["GoodName"].Width = 50;
            dataGridViewReportInvoice.Columns["Quantity"].Width = 50;

            dataGridViewReportInvoice.Columns["GoodName"].HeaderText = "Name";
            dataGridViewReportInvoice.Columns["Quantity"].HeaderText = "QTY";

            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * from view_report_invoice", connection);
            adapter.Fill(dt);

            chartReportInvoice.Series.Clear();
            var series = chartReportInvoice.Series.Add("Quantity");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartReportInvoice.Series["Quantity"].ToolTip = "#VALY";
            foreach (DataRow row in dt.Rows)
            {
                string monthAbbreviation = row["GoodName"].ToString();
                decimal total = Convert.ToDecimal(row["Quantity"]);

                series.Points.AddXY(monthAbbreviation, total);
            }
            
        }

        private void dataGridViewReportInvoice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.view_report_invoice", connection);
            adapter.Fill(dt);
            dataGridViewReportInvoice.DataSource = dt;
        }

        private void chartReportInvoice_Click(object sender, EventArgs e)
        {

        }
    }
}
