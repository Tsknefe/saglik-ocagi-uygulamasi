using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaglikOcagiHastaTakip.Data
{
    public static class Db
    {
        private static readonly string _cs =
            ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        public static SqlConnection OpenConnection()
        {
            var con = new SqlConnection(_cs);
            con.Open();
            return con;
        }

        public static DataTable GetTable(string sql, params SqlParameter[] p)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(sql, con);
            if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static object? Scalar(string sql, params SqlParameter[] p)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(sql, con);
            if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);
            return cmd.ExecuteScalar();
        }

        public static int Exec(string sql, params SqlParameter[] p)
        {
            using var con = OpenConnection();
            using var cmd = new SqlCommand(sql, con);
            if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);
            return cmd.ExecuteNonQuery();
        }
    }
}
