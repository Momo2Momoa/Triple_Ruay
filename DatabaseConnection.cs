using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Project_Ruay_Ruay_Ruay
{
    internal class DatabaseConnection
    {
        private readonly string mysqlconn = "server = 127.0.0.1; user = root; database = mini_ruay; password = ";
        private MySqlConnection connection;

        public MySqlConnection open()
        {
            connection = new MySqlConnection(mysqlconn);
            connection.Open();
            return connection;
        }

        public MySqlConnection close()
        {
            connection.Close();
            return connection;
        }

        public DataTable GetData()
        {
            DataTable datatable = new DataTable();
            //using (MysqlConnect )
            return datatable;
        }

        public bool ValidateUser(string username, string password)
        {
            using (MySqlConnection connection = open())
            {
                string query = "SELECT * FROM users WHERE Username = @Username AND Password = @Pwd";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Pwd", password);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read();
                    }
                }
            }
        }
    }
}
