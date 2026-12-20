using System;
using System.Collections.Generic;
using System.Linq;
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
        /// Kiem tra tung truong. Tra ve tu dien: ten thuoc tinh -> thong bao loi.
        /// Tu dien rong nghia la hop le. Giao dien dung ket qua nay cho ErrorProvider.
        /// </summary>
        public Dictionary<string, string> Validate()
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(MaSV))
                errors["MaSV"] = "Mã sinh viên không được để trống.";
            else if (!Regex.IsMatch(MaSV, @"^SV\d{6}$"))
                errors["MaSV"] = "Mã sinh viên phải có dạng SV + 6 chữ số (VD: SV000123).";

            if (string.IsNullOrWhiteSpace(HoTen))
                errors["HoTen"] = "Họ tên không được để trống.";
            else if (HoTen.Trim().Length < 2 || HoTen.Any(char.IsDigit))
                errors["HoTen"] = "Họ tên không hợp lệ (ít nhất 2 ký tự, không chứa số).";

            if (NgaySinh > DateTime.Today.AddYears(-15))
                errors["NgaySinh"] = "Sinh viên phải từ 15 tuổi trở lên.";

            if (GioiTinh != "Nam" && GioiTinh != "Nữ")
                errors["GioiTinh"] = "Giới tính chỉ được là Nam hoặc Nữ.";

            if (string.IsNullOrWhiteSpace(Email))
                errors["Email"] = "Email không được để trống.";
            else if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errors["Email"] = "Email không đúng định dạng.";

            if (string.IsNullOrWhiteSpace(DienThoai))
                errors["DienThoai"] = "Điện thoại không được để trống.";
            else if (!Regex.IsMatch(DienThoai, @"^0\d{9}$"))
                errors["DienThoai"] = "Điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.";

            if (Diem < 0 || Diem > 10)
                errors["Diem"] = "Điểm phải nằm trong khoảng 0 - 10.";

            if (string.IsNullOrWhiteSpace(MaLop))
                errors["MaLop"] = "Vui lòng chọn lớp học.";

            return errors;
        }

        /// <summary>Danh sach thong bao loi (giu lai cho tuong thich BTLTNC1.3).</summary>
        public List<string> IsInValid()
        {
            return Validate().Values.ToList();
        }
    }
}
