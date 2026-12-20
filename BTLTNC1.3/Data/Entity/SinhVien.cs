using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.Data.Entity
{
    /// <summary>
    /// Lop thuc the Sinh vien (phia n). MaLop la khoa ngoai toi LopHoc.
    /// </summary>
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }   // "Nam" / "Nữ"
        public string Email { get; set; }
        public string DienThoai { get; set; }
        public double Diem { get; set; }
        public string TrangThai { get; set; }  // "Đang học", "Bảo lưu", ...
        public string MaLop { get; set; }

        /// <summary>
        /// Kiem tra du lieu. Tra ve danh sach loi; danh sach rong nghia la hop le.
        /// </summary>
        public List<string> IsInValid()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(MaSV))
                errors.Add("Mã sinh viên không được để trống.");
            else if (!Regex.IsMatch(MaSV, @"^SV\d{6}$"))
                errors.Add("Mã sinh viên phải có dạng SV + 6 chữ số (VD: SV000123).");

            if (string.IsNullOrWhiteSpace(HoTen))
                errors.Add("Họ tên không được để trống.");

            if (NgaySinh > DateTime.Today.AddYears(-15))
                errors.Add("Sinh viên phải từ 15 tuổi trở lên.");

            if (GioiTinh != "Nam" && GioiTinh != "Nữ")
                errors.Add("Giới tính chỉ được là Nam hoặc Nữ.");

            if (string.IsNullOrWhiteSpace(Email))
                errors.Add("Email không được để trống.");
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors.Add("Email không đúng định dạng.");

            if (string.IsNullOrWhiteSpace(DienThoai))
                errors.Add("Điện thoại không được để trống.");
            else if (!Regex.IsMatch(DienThoai, @"^0\d{9}$"))
                errors.Add("Điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.");

            if (Diem < 0 || Diem > 10)
                errors.Add("Điểm phải nằm trong khoảng 0 - 10.");

            if (string.IsNullOrWhiteSpace(MaLop))
                errors.Add("Vui lòng chọn lớp học.");

            return errors;
        }
    }
}
