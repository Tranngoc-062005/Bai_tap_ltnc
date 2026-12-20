using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Data.Entity
{
    /// <summary>
    /// Lop thuc the Sinh vien (bang SinhVien). Quy tac kiem tra dat bang DataAnnotations.
    /// </summary>
    public class SinhVien
    {
        [Required(ErrorMessage = "Mã sinh viên không được để trống.")]
        [RegularExpression(@"^SV\d{6}$", ErrorMessage = "Mã sinh viên phải có dạng SV + 6 chữ số (VD: SV000123).")]
        public string MaSV { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống.")]
        [RegularExpression(@"^[^\d]{2,100}$", ErrorMessage = "Họ tên từ 2 ký tự trở lên và không chứa số.")]
        public string HoTen { get; set; }

        public DateTime NgaySinh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giới tính.")]
        [RegularExpression("^(Nam|Nữ)$", ErrorMessage = "Giới tính chỉ được là Nam hoặc Nữ.")]
        public string GioiTinh { get; set; }

        [Required(ErrorMessage = "Email không được để trống.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Điện thoại không được để trống.")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.")]
        public string SoDienThoai { get; set; }

        [Range(0.0, 10.0, ErrorMessage = "Điểm phải nằm trong khoảng 0 - 10.")]
        public double Diem { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn lớp học.")]
        public string MaLop { get; set; }

        /// <summary>
        /// Kiem tra du lieu. Moi ValidationResult co MemberNames = ten thuoc tinh bi sai,
        /// de tang View gan loi vao dung dieu khien bang ErrorProvider.
        /// </summary>
        public List<ValidationResult> IsInValid()
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(this, new ValidationContext(this), results, true);

            // Quy tac khong viet duoc bang attribute: tuoi toi thieu
            if (NgaySinh > DateTime.Today.AddYears(-15))
                results.Add(new ValidationResult("Sinh viên phải từ 15 tuổi trở lên.", new[] { "NgaySinh" }));

            return results;
        }
    }
}
