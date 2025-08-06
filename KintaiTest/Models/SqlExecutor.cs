using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KintaiTest.Models
{
    public class SqlExecutor
    {
        private readonly string _connectionString;

        public SqlExecutor()
        {
            // Web.config の connectionStrings から取得
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public object ExecuteSql(string sql, SqlParameter[] parameters = null, bool isSelect = true, bool isStoredProcedure = false)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                if (isStoredProcedure)
                    cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                if (isSelect)
                {
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
                else
                {
                    return cmd.ExecuteNonQuery(); // 影響行数を返す
                }
            }
        }
    }
}
