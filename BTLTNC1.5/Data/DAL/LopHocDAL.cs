using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.Data.DAL
{
    /// <summary>
    /// Tang DataAccess cho bang LopHoc, dung ADO.NET.
    /// Loi CSDL duoc DataHelper nem ra duoi dang DataAccessException.
    /// </summary>
    public class LopHocDAL
    {
        private readonly DataHelper db = new DataHelper();

        public List<LopHoc> GetAllLopHoc()
        {
            DataTable dt = db.GetDataTable("SELECT MaLop, TenLop FROM LopHoc ORDER BY MaLop");
            var list = new List<LopHoc>();
            foreach (DataRow r in dt.Rows) list.Add(MapRow(r));
            return list;
        }

        public LopHoc GetLopHocById(string maLop)
        {
            DataTable dt = db.GetDataTable("SELECT MaLop, TenLop FROM LopHoc WHERE MaLop = @MaLop",
                new SqlParameter("@MaLop", maLop));
            return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
        }

        public void AddLopHoc(LopHoc lh)
        {
            db.ExecuteNonQuery("INSERT INTO LopHoc (MaLop, TenLop) VALUES (@MaLop, @TenLop)",
                new SqlParameter("@MaLop", lh.MaLop),
                new SqlParameter("@TenLop", lh.TenLop));
        }

        public int UpdateLopHoc(LopHoc lh)
        {
            return db.ExecuteNonQuery("UPDATE LopHoc SET TenLop = @TenLop WHERE MaLop = @MaLop",
                new SqlParameter("@MaLop", lh.MaLop),
                new SqlParameter("@TenLop", lh.TenLop));
        }

        public int DeleteLopHoc(string maLop)
        {
            return db.ExecuteNonQuery("DELETE FROM LopHoc WHERE MaLop = @MaLop",
                new SqlParameter("@MaLop", maLop));
        }

        private static LopHoc MapRow(DataRow r)
        {
            return new LopHoc
            {
                MaLop = r["MaLop"].ToString(),
                TenLop = r["TenLop"].ToString()
            };
        }
    }
}
