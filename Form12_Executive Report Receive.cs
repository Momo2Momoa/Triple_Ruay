using Microsoft.ReportingServices.Diagnostics.Internal;
using MySql.Data.MySqlClient;
using Project_Ruay_Ruay_Ruay.Receive;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form12_Executive_Report : Form
    {
        private MySqlConnection connection;
        MySqlDataAdapter adapter;

        public Form12_Executive_Report()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();

            InitializeComponent();

            DisplayData();
        }

        private void Form12_Executive_Report_Load(object sender, EventArgs e)
        {
            dataGridViewReport.Columns["GoodName"].Width = 50;
            dataGridViewReport.Columns["Quantity"].Width = 50;

            dataGridViewReport.Columns["GoodName"].HeaderText = "Name";
            dataGridViewReport.Columns["Quantity"].HeaderText = "QTY";

            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * from view_history", connection);
            adapter.Fill(dt);

            chartReport.Series.Clear();
            var series = chartReport.Series.Add("Quantity");
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chartReport.Series["Quantity"].ToolTip = "#VALY";
            foreach (DataRow row in dt.Rows)
            {
                string monthAbbreviation = row["GoodName"].ToString();
                decimal total = Convert.ToDecimal(row["Quantity"]);

                series.Points.AddXY(monthAbbreviation, total);
            }

        }

        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.view_history", connection);
            adapter.Fill(dt);
            dataGridViewReport.DataSource = dt;
        }

        private void dataGridViewReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void chartReport_Click(object sender, EventArgs e)
        {

        }
    }
}
