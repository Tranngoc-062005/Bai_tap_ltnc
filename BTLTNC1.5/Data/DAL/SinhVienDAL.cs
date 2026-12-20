using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.Data.DAL
{
    /// <summary>
    /// Tang DataAccess cho bang SinhVien, dung ADO.NET voi cau lenh co tham so (chong SQL Injection).
    /// Loi CSDL duoc DataHelper nem ra duoi dang DataAccessException.
    /// </summary>
    public class SinhVienDAL
    {
        private const string SelectAll =
            "SELECT MaSV, MaLop, HoTen, GioiTinh, NgaySinh, Diem, SoDienThoai, Email FROM SinhVien";

        private readonly DataHelper db = new DataHelper();

        public List<SinhVien> GetAllSinhVien()
        {
            return ToList(db.GetDataTable(SelectAll + " ORDER BY MaSV"));
        }

        public SinhVien GetSinhVienById(string maSV)
        {
            List<SinhVien> list = ToList(db.GetDataTable(SelectAll + " WHERE MaSV = @MaSV",
                new SqlParameter("@MaSV", maSV)));
            return list.Count == 0 ? null : list[0];
        }

        public List<SinhVien> GetSinhVienByMaLop(string maLop)
        {
            return ToList(db.GetDataTable(SelectAll + " WHERE MaLop = @MaLop ORDER BY MaSV",
                new SqlParameter("@MaLop", maLop)));
        }

        /// <summary>
        /// Tim kiem phia CSDL: loc bang WHERE ngay tren SQL Server.
        /// maLop = null nghia la tat ca lop.
        /// </summary>
        public List<SinhVien> SearchSinhVien(string tuKhoa, string maLop, double diemTu)
        {
            string sql = SelectAll +
                " WHERE (@TuKhoa = '' OR MaSV LIKE @Like OR HoTen LIKE @Like OR Email LIKE @Like OR SoDienThoai LIKE @Like)" +
                " AND (@MaLop IS NULL OR MaLop = @MaLop)" +
                " AND Diem >= @DiemTu ORDER BY MaSV";
            string kw = (tuKhoa ?? "").Trim();
            return ToList(db.GetDataTable(sql,
                new SqlParameter("@TuKhoa", kw),
                new SqlParameter("@Like", "%" + kw + "%"),
                new SqlParameter("@MaLop", (object)maLop ?? DBNull.Value),
                new SqlParameter("@DiemTu", diemTu)));
        }

        public void AddSinhVien(SinhVien sv)
        {
            db.ExecuteNonQuery(
                "INSERT INTO SinhVien (MaSV, MaLop, HoTen, GioiTinh, NgaySinh, Diem, SoDienThoai, Email) " +
                "VALUES (@MaSV, @MaLop, @HoTen, @GioiTinh, @NgaySinh, @Diem, @SoDienThoai, @Email)",
                CreateParameters(sv));
        }

        /// <summary>Tra ve so dong da sua (0 = khong tim thay ma SV).</summary>
        public int UpdateSinhVien(SinhVien sv)
        {
            return db.ExecuteNonQuery(
                "UPDATE SinhVien SET MaLop = @MaLop, HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, " +
                "Diem = @Diem, SoDienThoai = @SoDienThoai, Email = @Email WHERE MaSV = @MaSV",
                CreateParameters(sv));
        }

        /// <summary>Tra ve so dong da xoa (0 = khong tim thay ma SV).</summary>
        public int DeleteSinhVien(string maSV)
        {
            return db.ExecuteNonQuery("DELETE FROM SinhVien WHERE MaSV = @MaSV",
                new SqlParameter("@MaSV", maSV));
        }

        private static SqlParameter[] CreateParameters(SinhVien sv)
        {
            return new[]
            {
                new SqlParameter("@MaSV", sv.MaSV),
                new SqlParameter("@MaLop", sv.MaLop),
                new SqlParameter("@HoTen", sv.HoTen),
                new SqlParameter("@GioiTinh", sv.GioiTinh),
                new SqlParameter("@NgaySinh", SqlDbType.Date) { Value = sv.NgaySinh.Date },
                new SqlParameter("@Diem", sv.Diem),
                new SqlParameter("@SoDienThoai", sv.SoDienThoai),
                new SqlParameter("@Email", sv.Email)
            };
        }

        private static List<SinhVien> ToList(DataTable dt)
        {
            var list = new List<SinhVien>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new SinhVien
                {
                    MaSV = r["MaSV"].ToString(),
                    MaLop = r["MaLop"].ToString(),
                    HoTen = r["HoTen"].ToString(),
                    GioiTinh = r["GioiTinh"].ToString(),
                    NgaySinh = Convert.ToDateTime(r["NgaySinh"]),
                    Diem = Convert.ToDouble(r["Diem"]),
                    SoDienThoai = r["SoDienThoai"].ToString(),
                    Email = r["Email"].ToString()
                });
            }
            return list;
        }
    }
}
