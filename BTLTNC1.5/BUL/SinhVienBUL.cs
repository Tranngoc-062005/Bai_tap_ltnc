using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using QuanLySinhVien.Data.DAL;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.BUL
{
    /// <summary>
    /// Tang Business cho Sinh vien.
    /// - Sai nghiep vu: nem BusinessException (kem loi theo tung truong).
    /// - Loi CSDL: DataAccessException tu DAL duoc nem tiep len View.
    /// </summary>
    public class SinhVienBUL
    {
        private readonly SinhVienDAL svDAL = new SinhVienDAL();
        private readonly LopHocDAL lopDAL = new LopHocDAL();

        public List<SinhVien> GetAllSinhVien()
        {
            return svDAL.GetAllSinhVien();
        }

        public SinhVien GetSinhVienById(string maSV)
        {
            return string.IsNullOrWhiteSpace(maSV) ? null : svDAL.GetSinhVienById(maSV.Trim());
        }

        public List<SinhVien> GetSinhVienByMaLop(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                throw new BusinessException("Vui lòng chọn lớp.", "MaLop");
            return svDAL.GetSinhVienByMaLop(maLop);
        }

        public List<SinhVien> SearchSinhVien(string tuKhoa, string maLop, double diemTu)
        {
            if (diemTu < 0 || diemTu > 10)
                throw new BusinessException("Điểm tìm kiếm phải nằm trong khoảng 0 - 10.", "Diem");
            return svDAL.SearchSinhVien(tuKhoa, maLop, diemTu);
        }

        public void AddSinhVien(SinhVien sv)
        {
            KiemTraHopLe(sv);
            if (svDAL.GetSinhVienById(sv.MaSV) != null)
                throw new BusinessException("Mã sinh viên đã tồn tại.", "MaSV");

            svDAL.AddSinhVien(sv);
        }

        public void UpdateSinhVien(SinhVien sv)
        {
            KiemTraHopLe(sv);
            if (svDAL.UpdateSinhVien(sv) == 0)
                throw new BusinessException("Mã sinh viên không tồn tại, không thể sửa.", "MaSV");
        }

        public void DeleteSinhVien(string maSV)
        {
            if (string.IsNullOrWhiteSpace(maSV))
                throw new BusinessException("Vui lòng nhập mã sinh viên cần xóa.", "MaSV");
            if (svDAL.DeleteSinhVien(maSV.Trim()) == 0)
                throw new BusinessException("Mã sinh viên không tồn tại, không thể xóa.", "MaSV");
        }

        /// <summary>Kiem tra du lieu cua entity va lop co ton tai; sai thi nem BusinessException.</summary>
        private void KiemTraHopLe(SinhVien sv)
        {
            if (sv == null) throw new BusinessException("Chưa có thông tin sinh viên.");

            List<ValidationResult> errors = sv.IsInValid();
            if (!string.IsNullOrWhiteSpace(sv.MaLop) && lopDAL.GetLopHocById(sv.MaLop) == null)
                errors.Add(new ValidationResult("Lớp " + sv.MaLop + " không tồn tại.", new[] { "MaLop" }));

            if (errors.Count > 0) throw new BusinessException(errors);
        }
    }
}
