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
    public partial class Form11_ManageCustomer : Form
    {
        //private DatabaseConnection databaseConnect;
        //private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;

        public Form11_ManageCustomer()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();
            DisplayData();
        }

        private void btInsert_Click(object sender, EventArgs e)
        {
            // Checks if Products Exists
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.customer WHERE CusName = @CusName", connection);
            cmd1.Parameters.AddWithValue("@CusName", txtCusName.Text);
            bool userExists = false;
            using (var dr1 = cmd1.ExecuteReader())

                if (userExists = dr1.HasRows)
                    MessageBox.Show("Customer's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!(userExists))
            {
                // Adds a Product in the Database
                if (txtCusName.Text != "" && txtCusAddress.Text != "" && txtCusPhone.Text != "" && txtCusEmail.Text != "")
                {
                    cmd = new MySqlCommand("INSERT INTO mini_ruay.customer(CusID, CusName, CusAddress, CusPhone, CusEmail) values(NULL, @CusName, @CusAddress, @CusPhone, @CusEmail)", connection);

                    cmd.Parameters.AddWithValue("@CusID", txtCusID);
                    cmd.Parameters.AddWithValue("@CusName", txtCusName.Text);
                    cmd.Parameters.AddWithValue("@CusAddress", txtCusAddress.Text);
                    cmd.Parameters.AddWithValue("@CusPhone", txtCusPhone.Text);
                    cmd.Parameters.AddWithValue("@CusEmail", txtCusEmail.Text);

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
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.customer", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        // Clears the Data  
        private void ClearData()
        {
            txtCusID.Text = "";
            txtCusName.Text = "";
            txtCusAddress.Text = "";
            txtCusPhone.Text = "";
            txtCusEmail.Text = "";

        }

        private void btUpdate_Click(object sender, EventArgs e)
        {
            if (txtCusName.Text != "" && txtCusAddress.Text != "" && txtCusPhone.Text != "" && txtCusEmail.Text != "")
            {
                cmd = new MySqlCommand("UPDATE mini_ruay.customer SET CusName=@CusName, CusAddress=@CusAddress, CusPhone=@CusPhone, CusEmail=@CusEmail WHERE CusID=@CusID", connection);
                cmd.Parameters.AddWithValue("@CusID", txtCusID.Text);
                cmd.Parameters.AddWithValue("@CusName", txtCusName.Text);
                cmd.Parameters.AddWithValue("@CusAddress", txtCusAddress.Text);
                cmd.Parameters.AddWithValue("@CusPhone", txtCusPhone.Text);
                cmd.Parameters.AddWithValue("@CusEmail", txtCusEmail.Text);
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
            if (txtCusName.Text != "" && txtCusAddress.Text != "" && txtCusPhone.Text != "" && txtCusEmail.Text != "")
            {
                cmd = new MySqlCommand("DELETE FROM mini_ruay.customer WHERE CusID=@CusID", connection);
                cmd.Parameters.AddWithValue("@CusID", txtCusID.Text);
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

        private void Form11_ManageCustomer_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCusID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtCusName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtCusAddress.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtCusPhone.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtCusEmail.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
        }
    }
}
