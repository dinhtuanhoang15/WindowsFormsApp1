using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class ConnectSQL
    {
        private static SqlConnection GetConnection()
        {
            return new SqlConnection(
                "Data Source=DinhTuan;Initial Catalog=QuanLyCuaHangCaPhe;Integrated Security=True"
            );
        }

        private static SqlConnection cnn;

        public static void OpenConnection()
        {
            cnn = GetConnection();
            cnn.Open();
        }

        public static void CloseConnection()
        {
            if (cnn != null && cnn.State == ConnectionState.Open)
            {
                cnn.Close();
            }
        }

        // SELECT
        public static DataTable ThucThiQuery(string sql)
        {
            OpenConnection();
            SqlCommand cmd = cnn.CreateCommand();
            cmd.CommandText = sql;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            CloseConnection();
            return dt;
        }

        // INSERT - UPDATE - DELETE
        public static int ThucThiNonQuery(string sql)
        {
            OpenConnection();
            SqlCommand cmd = cnn.CreateCommand();
            cmd.CommandText = sql;

            int result = cmd.ExecuteNonQuery();
            CloseConnection();
            return result;
        }

        // CHECK CÓ DỮ LIỆU HAY KHÔNG
        public static bool ExcuteReader(string sql)
        {
            OpenConnection();
            SqlCommand cmd = cnn.CreateCommand();
            cmd.CommandText = sql;

            SqlDataReader dr = cmd.ExecuteReader();
            if(dr.Read())
            {
                dr.Close();
                return true;
            }
            else
            {
                CloseConnection();
                return false;
            }
        }

        // LẤY 1 GIÁ TRỊ
        public static string ExcuteScalar_string(string sql)
        {
            OpenConnection();
            SqlCommand cmd = cnn.CreateCommand();
            cmd.CommandText = sql;

            string result = cmd.ExecuteScalar()?.ToString();
            CloseConnection();
            return result;
        }
    }
}
