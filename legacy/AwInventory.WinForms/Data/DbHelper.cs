using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AwInventory.WinForms.Data
{
    // 所有資料庫存取都放這裡
    public static class DbHelper
    {
        // 連線資訊從使用者層級環境變數讀取（TKU_LEGACY_SQL_*）
        public static string ConnectionString
        {
            get
            {
                string server = Environment.GetEnvironmentVariable("TKU_LEGACY_SQL_SERVER");
                if (server == null || server == "") server = "localhost";
                string database = Environment.GetEnvironmentVariable("TKU_LEGACY_SQL_DATABASE");
                if (database == null || database == "") database = "AdventureWorks";
                string user = Environment.GetEnvironmentVariable("TKU_LEGACY_SQL_USER");
                if (user == null || user == "") user = "sa";
                string password = Environment.GetEnvironmentVariable("TKU_LEGACY_SQL_PASSWORD");
                return "Data Source=" + server + ";Initial Catalog=" + database + ";User ID=" + user + ";Password=" + password + ";";
            }
        }

        public static string ServerName
        {
            get
            {
                string server = Environment.GetEnvironmentVariable("TKU_LEGACY_SQL_SERVER");
                if (server == null || server == "") server = "localhost";
                return server;
            }
        }

        public static DataTable GetDataTable(string sql)
        {
            DataTable table = new DataTable();
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(sql, ConnectionString);
                adapter.Fill(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "錯誤");
            }
            return table;
        }

        public static int ExecuteNonQuery(string sql)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand(sql, conn);
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows;
        }

        public static object ExecuteScalar(string sql)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConnectionString);
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                object result = cmd.ExecuteScalar();
                conn.Close();
                return result;
            }
            catch
            {
            }
            return null;
        }

        public static DataTable ExecuteProcedure(string name, SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            SqlConnection conn = new SqlConnection(ConnectionString);
            SqlCommand cmd = new SqlCommand(name, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parameters);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }
    }
}
