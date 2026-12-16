using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Ordlist
{
    /// <summary>
    /// Lớp truy cập dữ liệu lõi (Tầng DAL - chuẩn kiến trúc 3 lớp Lab 08).
    /// Đọc chuỗi kết nối từ App.config (key: OrdlistDB), quản lý SqlConnection & SqlTransaction an toàn.
    /// </summary>
    public class Database
    {
        private readonly string strCnn;

        private SqlConnection sqlConn;
        private SqlTransaction sqlTran;

        public Database()
        {
            ConnectionStringSettings cfg = ConfigurationManager.ConnectionStrings["OrdlistDB"];
            if (cfg != null && !string.IsNullOrWhiteSpace(cfg.ConnectionString))
                strCnn = cfg.ConnectionString;
            else
                strCnn = "Data Source=localhost;Initial Catalog=OrdlistDB;Integrated Security=True;TrustServerCertificate=True;";

            sqlConn = new SqlConnection(strCnn);
        }

        private void OpenConnectionIfNeeded()
        {
            if (sqlConn.State != ConnectionState.Open)
            {
                sqlConn.Open();
            }
        }

        private void CloseConnectionIfNoTran()
        {
            if (sqlTran == null && sqlConn.State == ConnectionState.Open)
            {
                sqlConn.Close();
            }
        }

        public void BeginTran()
        {
            OpenConnectionIfNeeded();
            sqlTran = sqlConn.BeginTransaction();
        }

        public void Commit()
        {
            if (sqlTran != null)
            {
                sqlTran.Commit();
                sqlTran.Dispose();
                sqlTran = null;
            }
            CloseConnectionIfNoTran();
        }

        public void Rollback()
        {
            if (sqlTran != null)
            {
                sqlTran.Rollback();
                sqlTran.Dispose();
                sqlTran = null;
            }
            CloseConnectionIfNoTran();
        }

        public DataTable Execute(string sqlStr, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand(sqlStr, sqlConn))
            {
                if (sqlTran != null)
                    cmd.Transaction = sqlTran;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int ExecuteNonQuery(string strSQL, SqlParameter[] parameters = null)
        {
            int affected = 0;
            try
            {
                OpenConnectionIfNeeded();
                using (SqlCommand cmd = new SqlCommand(strSQL, sqlConn))
                {
                    if (sqlTran != null)
                        cmd.Transaction = sqlTran;

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    affected = cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                CloseConnectionIfNoTran();
            }
            return affected;
        }

        public object ExecuteScalar(string strSQL, SqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                OpenConnectionIfNeeded();
                using (SqlCommand cmd = new SqlCommand(strSQL, sqlConn))
                {
                    if (sqlTran != null)
                        cmd.Transaction = sqlTran;

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    result = cmd.ExecuteScalar();
                }
            }
            finally
            {
                CloseConnectionIfNoTran();
            }
            return result;
        }
    }
}
