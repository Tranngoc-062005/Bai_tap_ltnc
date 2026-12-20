using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLySinhVien.Data
{
    /// <summary>
    /// Lop ho tro ADO.NET: mo ket noi, chay cau lenh co tham so, tra ve DataTable.
    /// Moi loi SQL duoc boc thanh DataAccessException roi nem len tang tren.
    /// </summary>
    public class DataHelper
    {
        // Sua lai Server cho dung may cua ban (VD: LAPTOP-XXX\SQLEXPRESS hoac (localdb)\MSSQLLocalDB)
        private const string ConnectionString =
            @"Server=.\SQLEXPRESS; Database=QLSV; Integrated Security=True; TrustServerCertificate=True";

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>Chay INSERT / UPDATE / DELETE, tra ve so dong bi anh huong.</summary>
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException(DichLoiSql(ex), ex);
            }
        }

        /// <summary>Chay cau lenh tra ve 1 gia tri (VD: SELECT COUNT(*)).</summary>
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    con.Open();
                    return cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException(DichLoiSql(ex), ex);
            }
        }

        /// <summary>Chay SELECT, tra ve DataTable (SqlDataAdapter tu mo / dong ket noi).</summary>
        public DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddRange(parameters);
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw new DataAccessException(DichLoiSql(ex), ex);
            }
        }

        /// <summary>Doi ma loi SQL Server thanh thong bao de hieu.</summary>
        private static string DichLoiSql(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601: return "Dữ liệu bị trùng khóa chính (mã đã tồn tại).";
                case 547: return "Vi phạm ràng buộc dữ liệu (VD: lớp không tồn tại hoặc lớp còn sinh viên).";
                case 4060: return "Không mở được cơ sở dữ liệu QLSV. Hãy chạy file Database/QLSV.sql trước.";
                case -1:
                case 2:
                case 25:
                case 26:
                case 53: return "Không kết nối được SQL Server. Kiểm tra lại chuỗi kết nối trong DataHelper.cs.";
                default: return "Lỗi cơ sở dữ liệu: " + ex.Message;
            }
        }
    }
}
