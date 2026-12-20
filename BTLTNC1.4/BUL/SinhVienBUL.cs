using System;
using System.Collections.Generic;
using System.Linq;
using QuanLySinhVien.Data.DAL;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.BUL
{
    /// <summary>
    /// Tang nghiep vu Sinh vien: kiem tra du lieu roi moi goi DAL.
    /// Loi nghiep vu duoc bao bang Exception de giao dien hien thong bao.
    /// </summary>
    public class SinhVienBUL
    {
        public static readonly string[] DanhSachTrangThai = { "Đang học", "Bảo lưu", "Đã tốt nghiệp", "Thôi học" };

        private readonly SinhVienDAL svDAL;
        private readonly LopDAL lopDAL;

        public SinhVienBUL()
        {
            svDAL = new SinhVienDAL();
            lopDAL = new LopDAL();
        }

        public List<SinhVien> GetAllSinhVien()
        {
            return svDAL.GetAllSinhVien();
        }

        public SinhVien GetSinhVienById(string maSV)
        {
            return svDAL.GetSinhVienById(maSV);
        }

        public List<SinhVien> GetSinhVienByLop(string maLop)
        {
            return svDAL.GetSinhVienByLop(maLop);
        }

        public void AddSinhVien(SinhVien sv)
        {
            KiemTraHopLe(sv);
            if (svDAL.GetSinhVienById(sv.MaSV) != null)
                throw new Exception("Mã sinh viên đã tồn tại.");

            svDAL.AddSinhVien(sv);
        }

        public void UpdateSinhVien(SinhVien sv)
        {
            KiemTraHopLe(sv);
            if (!svDAL.UpdateSinhVien(sv))
                throw new Exception("Không tìm thấy sinh viên có mã " + sv.MaSV + ".");
        }

        public void DeleteSinhVien(string maSV)
        {
            if (!svDAL.DeleteSinhVien(maSV))
                throw new Exception("Không tìm thấy sinh viên có mã " + maSV + ".");
        }

        /// <summary>
        /// Tim theo tu khoa (ma, ho ten, email, dien thoai), loc theo lop (null = tat ca) va diem toi thieu.
        /// </summary>
        public List<SinhVien> SearchSinhVien(string tuKhoa, string maLop, double diemTu)
        {
            string kw = (tuKhoa ?? "").Trim().ToLower();
            return svDAL.GetAllSinhVien()
                .Where(s => kw == "" ||
                            s.MaSV.ToLower().Contains(kw) ||
                            s.HoTen.ToLower().Contains(kw) ||
                            s.Email.ToLower().Contains(kw) ||
                            s.DienThoai.Contains(kw))
                .Where(s => string.IsNullOrEmpty(maLop) || s.MaLop == maLop)
                .Where(s => s.Diem >= diemTu)
                .ToList();
        }

        /// <summary>Gom loi cua entity va kiem tra lop co ton tai.</summary>
        private void KiemTraHopLe(SinhVien sv)
        {
            if (sv == null) throw new ArgumentNullException("sv");

            List<string> errors = sv.IsInValid();
            if (!string.IsNullOrWhiteSpace(sv.MaLop) && lopDAL.GetLopHocById(sv.MaLop) == null)
                errors.Add("Lớp " + sv.MaLop + " không tồn tại.");

            if (errors.Count > 0)
                throw new Exception("Sinh viên không hợp lệ:\n- " + string.Join("\n- ", errors));
        }
    }
}
