using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Evcilhayvantakipotomasyon
{
    public static class DbHelper
    {
        private static string ConnStr =>
            ConfigurationManager.ConnectionStrings["EvcilHayvanDB"].ConnectionString;

        public static DataTable GetProcedureData(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                var dt = new DataTable();
                conn.Open();
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        public static int ExecuteProcedure(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
