using System;
using System.Data;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    class DataAccess
    {
        private readonly SqlConnection sqlcon;

        public DataAccess()
        {
            sqlcon = new SqlConnection(
                @"Data Source=192.168.0.153,1433;Initial Catalog=Db1;Persist Security Info=True;User ID=sa;Password=VeryStr0ngP@ssw0rd"
            );
        }

        private SqlCommand CreateCommand(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new Exception("SQL query is empty!");
            return new SqlCommand(sql, sqlcon);
        }

        public int ExecuteUpdateQuery(string sql)
        {
            using (SqlCommand cmd = CreateCommand(sql))
            {
                if (sqlcon.State != ConnectionState.Open)
                    sqlcon.Open();

                int count = cmd.ExecuteNonQuery();
                sqlcon.Close();
                return count;
            }
        }

        public DataSet ExecuteQuery(string sql)
        {
            using (SqlCommand cmd = CreateCommand(sql))
            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                sda.Fill(ds);
                return ds;
            }
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            using (SqlCommand cmd = CreateCommand(sql))
            using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
            {
                DataSet ds = new DataSet();
                sda.Fill(ds);
                return ds.Tables[0];
            }
        }
    }
}
