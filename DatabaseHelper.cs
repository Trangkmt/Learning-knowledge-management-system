using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    /// <summary>
    /// Class helper ?? qu?n lý k?t n?i và thao tác CSDL
    /// </summary>
    public static class DatabaseHelper
    {
        // Connection string cho database QLHT
        private static readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=QLHT;Integrated Security=True;";

        /// <summary>
        /// L?y connection string
        /// </summary>
        public static string ConnectionString
        {
            get { return connectionString; }
        }

        /// <summary>
        /// T?o và m? connection m?i
        /// </summary>
        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Th?c thi query không tr? v? k?t qu? (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi th?c thi ExecuteNonQuery: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Th?c thi query tr? v? giá tr? ??n (COUNT, MAX, MIN, etc.)
        /// </summary>
        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi th?c thi ExecuteScalar: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Th?c thi query tr? v? DataReader
        /// </summary>
        public static SqlDataReader ExecuteReader(string query, params SqlParameter[] parameters)
        {
            try
            {
                SqlConnection conn = GetConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                // Tr? v? reader v?i CommandBehavior.CloseConnection ?? t? ??ng ?óng connection
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi th?c thi ExecuteReader: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// L?y d? li?u vào DataTable
        /// </summary>
        public static DataTable GetDataTable(string query, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi l?y DataTable: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Ki?m tra k?t n?i database
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    return conn.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// T?o SqlParameter d? dàng h?n
        /// </summary>
        public static SqlParameter CreateParameter(string paramName, object value)
        {
            return new SqlParameter(paramName, value ?? DBNull.Value);
        }
    }
}
