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
    public partial class Form15_Supplier_Good : Form
    {
        private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        DataTable dt2, dt3;

        public Form15_Supplier_Good()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();

            GetSupNameFormDatabase();
            PopulateComboSupplier();

            GetGoodsNameFormDatabase();
            PopulateComboGood();

            DisplayData();
        }

        private void Form15_Supplier_Good_Load(object sender, EventArgs e)
        {
            
        }

        private DataTable GetSupNameFormDatabase()
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();
                String query = "SELECT suppliers.SupID, SupName " +
                                "FROM mini_ruay.suppliers";

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private void PopulateComboSupplier()
        {
            dt2 = GetSupNameFormDatabase();
            comboSupplier.DataSource = dt2;

            comboSupplier.DisplayMember = "SupName";
            comboSupplier.ValueMember = "SupID";
        }

        private DataTable GetGoodsNameFormDatabase()
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();
                String query = "SELECT goods.GoodID, goods.GoodName from goods";

                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private void PopulateComboGood()
        {
  
            dt3 = GetGoodsNameFormDatabase();
            comboGoods.DataSource = dt3;

            comboGoods.DisplayMember = "GoodName";
            comboGoods.ValueMember = "GoodID";
        }

        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.view_supplier_good ORDER BY SGID", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        // Clears the Data
        private void ClearData()
        {
            btSGID.Text = "";
            comboSupplier.Text = "";
            comboGoods.Text = "";
        }

        private void comboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            //PopulateComboSupplier();
        }

        private void comboGoods_SelectedIndexChanged(object sender, EventArgs e)
        {
            //PopulateComboGood();
        }

        private void btInsert_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.supplier_good WHERE SGID = @SGID", connection);
            cmd1.Parameters.AddWithValue("@SGID", btSGID.Text);
            bool userExists = false;
            using (var dr1 = cmd1.ExecuteReader())

                if (userExists = dr1.HasRows)
                    MessageBox.Show("Good's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!(userExists))
            {

                if (comboSupplier.SelectedIndex != -1 && comboGoods.SelectedIndex != -1)
                {
                    cmd = new MySqlCommand("INSERT INTO supplier_good (SGID, Sup_ID, Good_ID) VALUES (@SGID, @SupplierID, @GoodsID)", connection);
                    
                    cmd.Parameters.AddWithValue("@SGID", btSGID.Text);
                    cmd.Parameters.AddWithValue("@SupplierID", comboSupplier.SelectedValue);
                    cmd.Parameters.AddWithValue("@GoodsID", comboGoods.SelectedValue);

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

        private void btDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(btSGID.Text))
            {
                MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.supplier_good WHERE SGID = @SGID", connection);
                cmd1.Parameters.AddWithValue("@SGID", btSGID.Text);
                bool recordExists = false;
                using (var dr1 = cmd1.ExecuteReader())
                {
                    recordExists = dr1.HasRows;
                }

                if (recordExists)
                {
                    if (comboSupplier.SelectedIndex != -1 && comboGoods.SelectedIndex != -1)
                    {
                        cmd = new MySqlCommand("DELETE FROM mini_ruay.supplier_good WHERE SGID=@SGID", connection);
                        cmd.Parameters.AddWithValue("@SGID", btSGID.Text);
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
                else
                {
                    MessageBox.Show("No record found with the specified SGID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter SGID to delete the record", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            btSGID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            comboSupplier.Text =dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            comboGoods.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            
        }

    }
}
