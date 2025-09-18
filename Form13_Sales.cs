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
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static Project_Ruay_Ruay_Ruay.Receive.DataSet1;
using Button = System.Windows.Forms.Button;

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form13_Sales : Form
    {
        private DatabaseConnection databaseConnect;
        private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlDataAdapter adapter;
        Button buttonType;

        public Form13_Sales()
        {
            InitializeComponent();
            databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            DisplayData();
        }

        private void Form13_Sales_Load(object sender, EventArgs e)
        {
            AddCategory();
            AddGoods();
            
            dataGridViewTempSales.Columns["ID"].Width = 35;
            dataGridViewTempSales.Columns["SalesID"].Width = 50;
            dataGridViewTempSales.Columns["Goodname"].Width = 75;
            dataGridViewTempSales.Columns["Quantity"].Width = 40;
            dataGridViewTempSales.Columns["GoodPrice"].Width = 40;
            dataGridViewTempSales.Columns["Total"].Width = 40;

            dataGridViewTempSales.Columns["Goodname"].HeaderText = "Name";
            dataGridViewTempSales.Columns["Quantity"].HeaderText = "QTY";
            dataGridViewTempSales.Columns["GoodPrice"].HeaderText = "Price";
            
        }

        private void AddCategory()
        {
            string query = "SELECT TypeID,TypeName FROM mini_ruay.type";
            using (connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataAdapter da1 = new MySqlDataAdapter(cmd);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);

                if (dt1.Rows.Count > 0)
                {
                    foreach (DataRow row in dt1.Rows)
                    {
                        buttonType = new Button();
                        buttonType.Size = new Size(139, 33);
                        buttonType.Text = row["TypeName"].ToString();
                        buttonType.Tag = Convert.ToInt32(row["TypeID"]);
                        buttonType.Click += new EventHandler(ButtonType_Click);
                        CategoryPanel.Controls.Add(buttonType);
                    }
                }
            }
        }

        private void ButtonType_Click(object sender, EventArgs e)
        {

            if (sender is Button clickedButton)
            {
                int typeID = Convert.ToInt32(clickedButton.Tag);

                string query = "SELECT * FROM mini_ruay.goods WHERE GoodType = @TypeID";

                using (MySqlConnection connection = new MySqlConnection(mysqlconn))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@TypeID", typeID);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt2 = new DataTable();
                        dt2.Load(reader);

                        GoodsPanel.Controls.Clear();

                        if (dt2.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt2.Rows)
                            {
                                Button buttonGoods = new Button();
                                buttonGoods.Size = new Size(143, 110);
                                buttonGoods.Text = row["GoodName"].ToString();
                                buttonGoods.Tag = Convert.ToInt32(row["GoodID"]);
                                buttonGoods.Click += buttonGoods_Click;
                                GoodsPanel.Controls.Add(buttonGoods);
                            }
                        }
                    }
                }
            }
        }

        private void AddGoods()
        {
            string query = "SELECT GoodID,GoodName FROM mini_ruay.goods";
            using (connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataAdapter da3 = new MySqlDataAdapter(cmd);
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);

                if (dt3.Rows.Count > 0)
                {
                    foreach (DataRow row in dt3.Rows)
                    {
                        Button buttonGoods = new Button();
                        buttonGoods.Size = new Size(143, 110);
                        buttonGoods.Text = row["GoodName"].ToString();
                        buttonGoods.Tag = Convert.ToInt32(row["GoodID"]);
                        buttonGoods.Click += buttonGoods_Click;
                        GoodsPanel.Controls.Add(buttonGoods);
                    }
                }
            }
        }

        private void All_Products_Click(object sender, EventArgs e)
        {
            if (sender is Button buttonType)
            {
                int typeID = Convert.ToInt32(buttonType.Tag);

                string query = "SELECT * FROM mini_ruay.goods";

                using (MySqlConnection connection = new MySqlConnection(mysqlconn))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt4 = new DataTable();
                        dt4.Load(reader);

                        GoodsPanel.Controls.Clear();

                        if (dt4.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt4.Rows)
                            {
                                Button buttonGoods = new Button();
                                buttonGoods.Size = new Size(143, 110);
                                buttonGoods.Text = row["GoodName"].ToString();
                                buttonGoods.Tag = Convert.ToInt32(row["GoodID"]);
                                buttonGoods.Click += buttonGoods_Click;
                                GoodsPanel.Controls.Add(buttonGoods);
                            }
                        }
                    }
                }
            }
        }

        private void buttonGoods_Click(object sender, EventArgs e)
        {
            
            if (sender is Button clickedButton)
            {
                int GID = Convert.ToInt32(clickedButton.Tag);

                using (MySqlConnection connection = new MySqlConnection(mysqlconn))
                {
                    connection.Open();

                    MySqlCommand getPriceCmd = new MySqlCommand("SELECT GoodPrice FROM mini_ruay.goods WHERE GoodID = @GID", connection);
                    getPriceCmd.Parameters.AddWithValue("@GID", GID);
                    object GoodPrice = getPriceCmd.ExecuteScalar();

                    if (GoodPrice != null)
                    {
                        MySqlCommand checkCmd = new MySqlCommand("SELECT ID, Quantity FROM mini_ruay.tempsales WHERE GID = @GID", connection);
                        checkCmd.Parameters.AddWithValue("@GID", GID);
                        MySqlDataReader reader = checkCmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int ID = Convert.ToInt32(reader["ID"]);
                            int Quantity = Convert.ToInt32(reader["Quantity"]) + 1;

                            MySqlCommand updateCmd = new MySqlCommand("UPDATE mini_ruay.tempsales SET Quantity = @Quantity, Total = @Total WHERE ID = @ID", connection);
                            updateCmd.Parameters.AddWithValue("@Quantity", Quantity);
                            updateCmd.Parameters.AddWithValue("@Total", Quantity * Convert.ToDecimal(GoodPrice));
                            updateCmd.Parameters.AddWithValue("@ID", ID);
                            reader.Close();
                            updateCmd.ExecuteNonQuery();
                        }
                        else
                        {
                            reader.Close();
                            MySqlCommand insertCmd = new MySqlCommand("INSERT INTO mini_ruay.tempsales (ID, SalesID, CusID, GID, Quantity, Total) VALUES (NULL, NULL, NULL, @GID, 1, @Total)", connection);
                            insertCmd.Parameters.AddWithValue("@GID", GID);
                            insertCmd.Parameters.AddWithValue("@Total", Convert.ToDecimal(GoodPrice));
                            insertCmd.ExecuteNonQuery();
                        }
                        
                        DisplayData();
                    }
                    else
                    {
                        MessageBox.Show("Unable to retrieve the price for the selected item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DisplayData()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();
                adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.view_tempsales ORDER BY ID", connection);
                adapter.Fill(dt);
            }
            dataGridViewTempSales.DataSource = dt;
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridViewTempSales.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewTempSales.SelectedRows)
                {
                    int saleID = Convert.ToInt32(row.Cells["ID"].Value);

                    using (MySqlConnection connection = new MySqlConnection(mysqlconn))
                    {
                        connection.Open();
                        MySqlCommand cmd = new MySqlCommand("DELETE FROM mini_ruay.tempsales WHERE ID = @SaleID", connection);
                        cmd.Parameters.AddWithValue("@SaleID", saleID);
                        cmd.ExecuteNonQuery();
                    }
                }

                DisplayData();
            }
            else
            {
                MessageBox.Show("Please select the item(s) you want to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridViewTempSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Enter_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection newConnection = new MySqlConnection(mysqlconn))
                {
                    newConnection.Open();

                    int lastInsertedId;
                    using (MySqlCommand getLastInsertedIdCmd = new MySqlCommand("SELECT MAX(SalesID) FROM mini_ruay.tempsales", newConnection))
                    {
                        lastInsertedId = Convert.ToInt32(getLastInsertedIdCmd.ExecuteScalar());
                    }

                    if (lastInsertedId != 0)
                    {

                        using (MySqlCommand confirm = new MySqlCommand("UPDATE mini_ruay.tempsales SET enter = @enter WHERE SalesID = @lastInsertedId", newConnection))
                        {
                            confirm.Parameters.AddWithValue("@enter", 1);
                            confirm.Parameters.AddWithValue("@lastInsertedId", lastInsertedId);
                            confirm.ExecuteNonQuery();
                        }

                        using (MySqlCommand updateSumTotalCmd = new MySqlCommand("UPDATE mini_ruay.tempsales SET SumTotal = (SELECT SUM(Total) FROM mini_ruay.tempsales WHERE SalesID = @lastInsertedId) WHERE SalesID = @lastInsertedId", newConnection))
                        {
                            updateSumTotalCmd.Parameters.AddWithValue("@lastInsertedId", lastInsertedId);
                            updateSumTotalCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Record Successfully Added", "INSERT", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Receive.PrintReceiveForm printForm = new Receive.PrintReceiveForm();
                        printForm.ShowDialog();

                        string sqlCommand = @"
                                            INSERT INTO history (ID, SalesID, CusID, GID, Quantity, Total, SumTotal, Datetime, enter)
                                            SELECT ID, SalesID, CusID, GID, Quantity, Total, SumTotal,Datetime, enter
                                            FROM tempsales;
                                            ";

                        using (MySqlCommand createCommand = new MySqlCommand(sqlCommand, newConnection))
                        {
                            createCommand.ExecuteNonQuery();
                        }

                        using (MySqlCommand daletedata = new MySqlCommand("DELETE FROM mini_ruay.tempsales", newConnection))
                        {
                            daletedata.ExecuteNonQuery();
                            DisplayData();
                        }
                        
                    }
                    else
                    {
                        MessageBox.Show("Error: Unable to retrieve the last inserted ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GoodsPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
