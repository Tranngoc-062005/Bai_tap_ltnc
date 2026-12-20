using System;
using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.Data.DAL
{
    /// <summary>
    /// Tang truy xuat du lieu Sinh vien (luu trong bo nho).
    /// Chi doc / ghi du lieu, khong kiem tra nghiep vu (viec do cua BUL).
    /// </summary>
    public class SinhVienDAL
    {
        private static readonly List<SinhVien> sinhViens = new List<SinhVien>
        {
            new SinhVien { MaSV = "SV000123", HoTen = "Nguyễn Văn An", NgaySinh = new DateTime(2006, 8, 15), GioiTinh = "Nam",
                           Email = "an.nv@vju.ac.vn", DienThoai = "0912345678", Diem = 8.5, TrangThai = "Đang học", MaLop = "CSE0001" },
            new SinhVien { MaSV = "SV000124", HoTen = "Trần Minh Anh", NgaySinh = new DateTime(2006, 1, 22), GioiTinh = "Nữ",
                           Email = "anh.tm@vju.ac.vn", DienThoai = "0987654321", Diem = 9.0, TrangThai = "Đang học", MaLop = "CSE0002" },
            new SinhVien { MaSV = "SV000125", HoTen = "Lê Hoàng Bình", NgaySinh = new DateTime(2006, 5, 9), GioiTinh = "Nam",
                           Email = "binh.lh@vju.ac.vn", DienThoai = "0355556677", Diem = 7.4, TrangThai = "Đang học", MaLop = "CSE0001" },
            new SinhVien { MaSV = "SV000126", HoTen = "Đỗ Thị Hồng", NgaySinh = new DateTime(2006, 11, 30), GioiTinh = "Nữ",
                           Email = "hong.dt@vju.ac.vn", DienThoai = "0777888999", Diem = 8.1, TrangThai = "Đang học", MaLop = "CSE0003" }
        };

        public List<SinhVien> GetAllSinhVien()
        {
            return sinhViens.OrderBy(s => s.MaSV).ToList();
        }

        public SinhVien GetSinhVienById(string maSV)
        {
            return sinhViens.FirstOrDefault(s =>
                string.Equals(s.MaSV, maSV, StringComparison.OrdinalIgnoreCase));
        }

        public List<SinhVien> GetSinhVienByLop(string maLop)
        {
            return sinhViens.Where(s => s.MaLop == maLop).OrderBy(s => s.MaSV).ToList();
        }

        public void AddSinhVien(SinhVien sv)
        {
            sinhViens.Add(sv);
        }

        public bool UpdateSinhVien(SinhVien sv)
        {
            int index = sinhViens.FindIndex(s =>
                string.Equals(s.MaSV, sv.MaSV, StringComparison.OrdinalIgnoreCase));
            if (index < 0) return false;
            sinhViens[index] = sv;
            return true;
        }

        public bool DeleteSinhVien(string maSV)
        {
            return sinhViens.RemoveAll(s =>
                string.Equals(s.MaSV, maSV, StringComparison.OrdinalIgnoreCase)) > 0;
        }
    }
}
