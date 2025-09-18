using MySql.Data.MySqlClient;
using Project_Ruay_Ruay_Ruay.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Ruay_Ruay_Ruay
{
    public partial class Form14_Procurement : Form
    {
        private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        DataTable dt2, dt3;
        private int supplierID;

        public Form14_Procurement()
        {
            DatabaseConnection databaseConnect = new DatabaseConnection();
            connection = databaseConnect.open();
            InitializeComponent();

            GetSupNameFormDatabase();
            PopulateComboSupplier();

            GetGoodsNameFormDatabase(supplierID);
            PopulateComboGood();

            DisplayData();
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
        
        private DataTable GetGoodsNameFormDatabase(int supplierID)
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(mysqlconn))
            {
                connection.Open();

                string query = "SELECT goods.GoodID, goods.GoodName " +
                                "FROM mini_ruay.goods " +
                                "INNER JOIN mini_ruay.supplier_good ON goods.GoodID = supplier_good.Good_ID " +
                                "WHERE supplier_good.Sup_ID = @SupplierID";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SupplierID", supplierID);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        private void PopulateComboGood()
        {
            if (comboSupplier.SelectedValue != null && int.TryParse(comboSupplier.SelectedValue.ToString(), out int selectedSupplierID))
            {
                dt3 = GetGoodsNameFormDatabase(selectedSupplierID);
                comboGoods.DataSource = dt3;

                comboGoods.DisplayMember = "GoodName";
                comboGoods.ValueMember = "GoodID";
            }
            else
            {
                comboGoods.DataSource = null;
            }
        }
        
        private void Form14_Procurement_Load(object sender, EventArgs e)
        {

        }

        private bool CheckIfGoodExists(string goodName)
        {
            bool goodExists = false;
            foreach (DataRow row in dt3.Rows)
            {
                if (row["GoodName"].ToString() == goodName)
                {
                    goodExists = true;
                    break;
                }
            }
            return goodExists;
        }

        private void btContinueOrder_Click(object sender, EventArgs e)
        { 
            MySqlCommand cmd1 = new MySqlCommand("SELECT * FROM mini_ruay.supplier_good WHERE SGID = @SGID", connection);
            cmd1.Parameters.AddWithValue("@SGID", comboSupplier.Text);
            bool userExists = false;
            using (var dr1 = cmd1.ExecuteReader())

                if (userExists = dr1.HasRows)
                    MessageBox.Show("Good's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!(userExists))
            {
                if (comboSupplier.SelectedIndex != -1 &&  comboGoods.SelectedIndex != -1 && Quantity.Text != "")
                {
                    if (CheckIfGoodExists(comboGoods.Text))
                    {
                        try
                        {
                            cmd = new MySqlCommand("INSERT INTO mini_ruay.invoice(SupID) values(@SupID)", connection);
                            cmd.Parameters.AddWithValue("@SupID", comboSupplier.SelectedValue);
                            cmd.ExecuteNonQuery();

                            int quantity = int.Parse(Quantity.Text);
                            int goodID = int.Parse(comboGoods.SelectedValue.ToString());

                            MySqlCommand cmd2 = new MySqlCommand("SELECT GoodPrice FROM mini_ruay.goods WHERE GoodID = @GoodID", connection);
                            cmd2.Parameters.AddWithValue("@GoodID", goodID);
                            int goodPrice = Convert.ToInt32(cmd2.ExecuteScalar());
                            int amount = quantity * goodPrice;

                            MySqlCommand cmd3 = new MySqlCommand("INSERT INTO mini_ruay.invoice_details(Good_ID, Quantity, Amount) VALUES (@Good_ID, @Quantity, @Amount)", connection);
                            cmd3.Parameters.AddWithValue("@Good_ID", goodID);
                            cmd3.Parameters.AddWithValue("@Quantity", quantity);
                            cmd3.Parameters.AddWithValue("@Amount", amount);
                            cmd3.ExecuteNonQuery();

                            MessageBox.Show("Record Successfully Added", "INSERT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayData();
                            ClearData();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Good's Name not available!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Fill out all the information needed", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void DisplayData()
        {
            DataTable dt = new DataTable();
            adapter = new MySqlDataAdapter("SELECT * FROM mini_ruay.view_invoice_details3 ORDER BY Inv_ID", connection);
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void ClearData()
        {
            InvoiceID.Text = "";
            comboSupplier.Text = "";
            comboGoods.Text = "";
            Quantity.Value = 1;
        }
        
        private void btEditOrder_Click(object sender, EventArgs e)
        {
            if (comboSupplier.SelectedIndex != -1 && comboGoods.SelectedIndex != -1 && Quantity.Text != "")
            {
                try
                {
                    cmd = new MySqlCommand("UPDATE mini_ruay.invoice_details SET Good_ID=@Good_ID, Quantity=@Quantity, Amount=@Amount WHERE IDID=@IDID", connection);
                    cmd.Parameters.AddWithValue("@Good_ID", comboGoods.SelectedValue);
                    cmd.Parameters.AddWithValue("@Quantity", Quantity.Text);

                    int quantity = int.Parse(Quantity.Text);
                    int goodID = int.Parse(comboGoods.SelectedValue.ToString());
                    MySqlCommand cmd2 = new MySqlCommand("SELECT GoodPrice FROM mini_ruay.goods WHERE GoodID = @GoodID", connection);
                    cmd2.Parameters.AddWithValue("@GoodID", goodID);
                    int goodPrice = Convert.ToInt32(cmd2.ExecuteScalar());
                    int amount = quantity * goodPrice;

                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@IDID", InvoiceID.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Successfully Updated", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DisplayData();
                    ClearData();
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("MySQL Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please fill out all the required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            if (comboSupplier.SelectedIndex != -1 && comboGoods.SelectedIndex != -1 && Quantity.Text != "")
            {
                try
                {
                    MySqlCommand cmdCheckConfirm = new MySqlCommand("SELECT sum(confirm) FROM mini_ruay.invoice WHERE InvoiceID = @InvoiceID", connection);

                    cmdCheckConfirm.Parameters.AddWithValue("@InvoiceID", InvoiceID.Text);
                    int confirmValue = Convert.ToInt32(cmdCheckConfirm.ExecuteScalar());

                    if (confirmValue == 1)
                    {
                        MessageBox.Show("Cannot delete the record because invoice has been confirmed.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        cmd = new MySqlCommand("DELETE FROM mini_ruay.invoice_details WHERE Inv_ID = @Inv_ID", connection);
                        cmd.Parameters.AddWithValue("@Inv_ID", InvoiceID.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Record Successfully Deleted", "DELETE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DisplayData();
                        ClearData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("MySQL Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {     
                MessageBox.Show("Please fill out all the required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateComboGood();
        }

        private void btAllEnter_Click(object sender, EventArgs e)
        {
            try
            {
                int lastInsertedId;
                using (MySqlCommand getLastInsertedIdCmd = new MySqlCommand("SELECT MAX(IID) FROM mini_ruay.invoice", connection))
                {
                    lastInsertedId = Convert.ToInt32(getLastInsertedIdCmd.ExecuteScalar());
                }

                if (lastInsertedId != 0)
                {
                    using (MySqlCommand confirm = new MySqlCommand("UPDATE mini_ruay.invoice SET confirm = @confirm WHERE IID = @lastInsertedId", connection))
                    {
                        confirm.Parameters.AddWithValue("@confirm", 1);
                        confirm.Parameters.AddWithValue("@lastInsertedId", lastInsertedId);
                        confirm.ExecuteNonQuery();
                    }
                    MessageBox.Show("Record Successfully Added", "INSERT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error: Unable to retrieve the last inserted ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            new PrintInvoiceForm().Show();
            
        }

        private void printPreviewControl1_Click(object sender, EventArgs e)
        {

        }

        private void comboGoods_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            InvoiceID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            comboSupplier.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            comboGoods.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            Quantity.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
        }
    }
}