using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NovaStoreApp
{
    public class DatabaseHelper
    {
        // BAĞLANTI CÜMLESİ
        // Server=. (yerel sunucu), Database=NovaStoreDB
        private string connectionString = "Server=.;Database=NovaStoreDB;Integrated Security=True;";

        public DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri tabanı hatası: " + ex.Message);
            }
            return dt;
        }
    }
}