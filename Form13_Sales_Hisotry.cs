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
    public partial class Form13_Sales_History : Form
    {
        //private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlDataAdapter adapter;

        public Form13_Sales_History()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();

            DisplayData();
        }

        private void Form13_Sales_History_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns["ID"].Width = 40;
            dataGridView1.Columns["SalesID"].Width = 40;
            dataGridView1.Columns["CusID"].Width = 60;
            dataGridView1.Columns["GID"].Width = 60;
            dataGridView1.Columns["Quantity"].Width = 55;
            dataGridView1.Columns["Total"].Width = 55;
            dataGridView1.Columns["SumTotal"].Width = 55;
            dataGridView1.Columns["Datetime"].Width = 120;
            dataGridView1.Columns["enter"].Width = 30;

            dataGridView1.Columns["CusID"].HeaderText = "Customer";
            dataGridView1.Columns["GID"].HeaderText = "Goods";
        }

        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.history", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
