using System;
using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.Data.DAL
{
    /// <summary>
    /// Tang truy xuat du lieu Lop hoc (luu trong bo nho).
    /// </summary>
    public class LopDAL
    {
        // static: moi doi tuong LopDAL dung chung mot danh sach
        private static readonly List<LopHoc> lopHocs = new List<LopHoc>
        {
            new LopHoc { MaLop = "CSE0001", TenLop = "Khoa học máy tính 01" },
            new LopHoc { MaLop = "CSE0002", TenLop = "Khoa học máy tính 02" },
            new LopHoc { MaLop = "CSE0003", TenLop = "Khoa học máy tính 03" }
        };

        public List<LopHoc> GetAllLopHoc()
        {
            return lopHocs.ToList(); // tra ve ban sao de ben ngoai khong sua truc tiep
        }

        public LopHoc GetLopHocById(string maLop)
        {
            return lopHocs.FirstOrDefault(l =>
                string.Equals(l.MaLop, maLop, StringComparison.OrdinalIgnoreCase));
        }

        public void AddLopHoc(LopHoc lh)
        {
            lopHocs.Add(lh);
        }
    }
}
