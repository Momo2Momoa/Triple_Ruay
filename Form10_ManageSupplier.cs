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
    public partial class Form10_ManageSupplier : Form
    {
        //private DatabaseConnection databaseConnect;
        //private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;

        public Form10_ManageSupplier()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();
            DisplayData();
        }

        private void Form10_ManageSuplier_Load(object sender, EventArgs e)
        {

        }

        private void btInsert_Click(object sender, EventArgs e)
        {
            // Checks if Products Exists
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.suppliers WHERE SupName = @SupName", connection);
            cmd1.Parameters.AddWithValue("@SupName", txtSupName.Text);
            bool userExists = false;
            using (var dr1 = cmd1.ExecuteReader())

                if (userExists = dr1.HasRows)
                    MessageBox.Show("Supplier's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!(userExists))
            {
                // Adds a Product in the Database
                if (txtSupName.Text != "" && txtSupAddress.Text != "" && txtSupPhone.Text != "" && txtSupEmail.Text != "")
                {
                    cmd = new MySqlCommand("INSERT INTO mini_ruay.suppliers(SupID, SupName, SupAddress, SupPhone, SupEmail) values(NULL, @SupName, @SupAddress, @SupPhone, @SupEmail)", connection);

                    cmd.Parameters.AddWithValue("@SupID", txtSupID);
                    cmd.Parameters.AddWithValue("@SupName", txtSupName.Text);
                    cmd.Parameters.AddWithValue("@SupAddress", txtSupAddress.Text);
                    cmd.Parameters.AddWithValue("@SupPhone", txtSupPhone.Text);
                    cmd.Parameters.AddWithValue("@SupEmail", txtSupEmail.Text);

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
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.suppliers", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        // Clears the Data  
        private void ClearData()
        {
            txtSupID.Text = "";
            txtSupName.Text = "";
            txtSupAddress.Text = "";
            txtSupPhone.Text = "";
            txtSupEmail.Text = "";

        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            if (txtSupName.Text != "" && txtSupAddress.Text != "" && txtSupPhone.Text != "" && txtSupEmail.Text != "")
            {
                cmd = new MySqlCommand("UPDATE mini_ruay.suppliers SET SupName=@SupName, SupAddress=@SupAddress, SupPhone=@SupPhone, SupEmail=@SupEmail WHERE SupID=@SupID", connection);
                cmd.Parameters.AddWithValue("@SupID", txtSupID.Text);
                cmd.Parameters.AddWithValue("@SupName", txtSupName.Text);
                cmd.Parameters.AddWithValue("@SupAddress", txtSupAddress.Text);
                cmd.Parameters.AddWithValue("@SupPhone", txtSupPhone.Text);
                cmd.Parameters.AddWithValue("@SupEmail", txtSupEmail.Text);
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
        {
            if (txtSupName.Text != "" && txtSupAddress.Text != "" && txtSupPhone.Text != "" && txtSupEmail.Text != "")
            {
                cmd = new MySqlCommand("DELETE FROM mini_ruay.suppliers WHERE SupID=@SupID", connection);
                cmd.Parameters.AddWithValue("@SupID", txtSupID.Text);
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
            txtSupID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtSupName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtSupAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtSupPhone.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtSupEmail.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtSupName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
