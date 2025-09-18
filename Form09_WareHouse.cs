using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form09_WareHouse : Form
    {
        //private DatabaseConnection databaseConnect;
        private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        DataTable dt2;

        public Form09_WareHouse()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();

            GetGoodsTypeTableFromDatabase();
            PopulateTypeDropdown();

            DisplayData();
        }

        private DataTable GetGoodsTypeTableFromDatabase()
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(mysqlconn)) 
            {
                connection.Open();

                string query = "SELECT TypeName FROM mini_ruay.type";

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private void PopulateTypeDropdown()
        {
            dt2 = GetGoodsTypeTableFromDatabase();
            comboType.DataSource = dt2;
            comboType.DisplayMember = "TypeName";
            comboType.ValueMember = "TypeName";
        }

        private void Form09_WareHouse_Load(object sender, EventArgs e)
        {
            
        }

        private void btInsert_Click(object sender, EventArgs e)
        {
            // Checks if Products Exists
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.goods WHERE GoodName = @GoodName", connection);
            cmd1.Parameters.AddWithValue("@GoodName", txtGName.Text);
            bool userExists = false;
            using (var dr1 = cmd1.ExecuteReader())

                if (userExists = dr1.HasRows)
                    MessageBox.Show("Good's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!(userExists))
            {

                if (txtGName.Text != "" && comboType.SelectedIndex != -1 && txtGAmount.Text != "" && txtGPrice.Text != "")
                {
                    cmd = new MySqlCommand("INSERT INTO mini_ruay.goods(GoodID, GoodName, GoodType, GoodAmount, GoodPrice) values(NULL, @GoodName, @GoodType, @GoodAmount, @GoodPrice)", connection);

                    cmd.Parameters.AddWithValue("@GoodID", txtGID.Text);
                    cmd.Parameters.AddWithValue("@GoodName", txtGName.Text);
                    cmd.Parameters.AddWithValue("@GoodType", comboType.SelectedIndex+1); //combo box Type
                    cmd.Parameters.AddWithValue("@GoodAmount", txtGAmount.Text);
                    cmd.Parameters.AddWithValue("@GoodPrice", txtGPrice.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Successfully Added", "INSERT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DisplayData();
                    ClearData();
                }
                else
                {
                    MessageBox.Show("Fill out all the information needed", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Displays the data in Data Grid View  
        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.warehouse", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        // Clears the Data  
        private void ClearData()
        {
            txtGID.Text = "";
            txtGName.Text = "";
            comboType.Text = "";
            txtGAmount.Text = "";
            txtGPrice.Text = "";
        }

        private void btUpdate_Click(object sender, EventArgs e)
        {                              //combo box Type
            if (txtGName.Text != "" && comboType.SelectedIndex != -1 && txtGAmount.Text != "" && txtGPrice.Text != "")
            {
                cmd = new MySqlCommand("UPDATE mini_ruay.goods SET GoodName=@GoodName, GoodType=@GoodType, GoodAmount=@GoodAmount, GoodPrice=@GoodPrice WHERE GoodID=@GoodID", connection);
                cmd.Parameters.AddWithValue("@GoodID", txtGID.Text);
                cmd.Parameters.AddWithValue("@GoodName", txtGName.Text);
                cmd.Parameters.AddWithValue("@GoodType", comboType.SelectedIndex + 1); //combo box Type.
                cmd.Parameters.AddWithValue("@GoodAmount", txtGAmount.Text);
                cmd.Parameters.AddWithValue("@GoodPrice", txtGPrice.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Successfully Updated", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisplayData();
                ClearData();
            }
            else
            {
                MessageBox.Show("Select the record you want to Update", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {                              //combo box Type.
            if (txtGName.Text != "" && comboType.SelectedIndex != -1 && txtGAmount.Text != "" && txtGPrice.Text != "")
            {
                cmd = new MySqlCommand("DELETE FROM mini_ruay.goods WHERE GoodID=@GoodID", connection);
                cmd.Parameters.AddWithValue("@GoodID", txtGID.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record Successfully Deleted", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisplayData();
                ClearData();
            }
            else
            {
                MessageBox.Show("Select the record you want to Delete", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtGID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtGName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            comboType.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtGAmount.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtGPrice.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }

        private void comboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void txtGID_TextChanged(object sender, EventArgs e)
        {

        }
    }
} 
