using System;
using System.Text;
using QuanLySinhVien.BUL;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien
{
    /// <summary>
    /// Chay thu cac chuc nang cua tang BUL (khong can giao dien).
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var lopBUL = new LopBUL();
            var svBUL = new SinhVienBUL();

            Console.WriteLine("=== DANH SÁCH LỚP ===");
            foreach (LopHoc l in lopBUL.GetAllLopHoc())
                Console.WriteLine(l.MaLop + " - " + l.TenLop);

            InDanhSach("DANH SÁCH SINH VIÊN BAN ĐẦU", svBUL);

            Thu("Thêm sinh viên hợp lệ", () => svBUL.AddSinhVien(new SinhVien
            {
                MaSV = "SV000127", HoTen = "Phạm Thu Trang", NgaySinh = new DateTime(2006, 3, 3), GioiTinh = "Nữ",
                Email = "trang.pt@vju.ac.vn", DienThoai = "0901234567", Diem = 7.8, TrangThai = "Đang học", MaLop = "CSE0002"
            }));
            Thu("Thêm trùng mã", () => svBUL.AddSinhVien(svBUL.GetSinhVienById("SV000123")));
            Thu("Thêm sinh viên sai dữ liệu", () => svBUL.AddSinhVien(new SinhVien
            {
                MaSV = "SV1", HoTen = "", NgaySinh = new DateTime(2006, 1, 1), GioiTinh = "Nam",
                Email = "abc", DienThoai = "123", Diem = 11, MaLop = "CSE0009"
            }));

            SinhVien sua = svBUL.GetSinhVienById("SV000125");
            sua.Diem = 8.0;
            Thu("Sửa điểm SV000125 thành 8.0", () => svBUL.UpdateSinhVien(sua));
            Thu("Xóa SV000126", () => svBUL.DeleteSinhVien("SV000126"));

            InDanhSach("DANH SÁCH SAU KHI THÊM / SỬA / XÓA", svBUL);

            Console.WriteLine("\n=== TÌM: lớp CSE0001, điểm từ 8 ===");
            foreach (SinhVien s in svBUL.SearchSinhVien("", "CSE0001", 8))
                Console.WriteLine(s.MaSV + " - " + s.HoTen + " - " + s.Diem);
        }

        private static void InDanhSach(string tieuDe, SinhVienBUL bul)
        {
            Console.WriteLine("\n=== " + tieuDe + " ===");
            foreach (SinhVien s in bul.GetAllSinhVien())
                Console.WriteLine(string.Format("{0} | {1,-16} | {2:dd/MM/yyyy} | {3,-3} | {4,4:0.0} | {5}",
                    s.MaSV, s.HoTen, s.NgaySinh, s.GioiTinh, s.Diem, s.MaLop));
        }

        private static void Thu(string moTa, Action hanhDong)
        {
            try
            {
                hanhDong();
                Console.WriteLine("[OK]  " + moTa);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[LỖI] " + moTa + ": " + ex.Message);
            }
        }
    }
}
