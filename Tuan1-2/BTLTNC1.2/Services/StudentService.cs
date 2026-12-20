using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Services
{
    /// <summary>
    /// Xu ly nghiep vu: luu tru (trong bo nho), them, sua, xoa, tim kiem, kiem tra du lieu.
    /// </summary>
    public class StudentService
    {
        private readonly List<SchoolClass> classes = new List<SchoolClass>();
        private readonly List<Student> students = new List<Student>();

        public static readonly string[] Statuses = { "Đang học", "Bảo lưu", "Đã tốt nghiệp", "Thôi học" };

        public StudentService()
        {
            SeedData();
        }

        public List<SchoolClass> GetClasses()
        {
            return classes.ToList();
        }

        public List<Student> GetAll()
        {
            return students.OrderBy(s => s.StudentId).ToList();
        }

        public Student FindById(string id)
        {
            return students.FirstOrDefault(s =>
                string.Equals(s.StudentId, id, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Tra ve chuoi loi, hoac null neu du lieu hop le.</summary>
        public string Validate(Student s)
        {
            if (string.IsNullOrWhiteSpace(s.StudentId)) return "Vui lòng nhập mã sinh viên.";
            if (!Regex.IsMatch(s.StudentId, @"^SV\d{6}$")) return "Mã sinh viên phải có dạng SV + 6 chữ số (VD: SV000123).";
            if (string.IsNullOrWhiteSpace(s.FullName)) return "Vui lòng nhập họ và tên.";
            if (s.SchoolClass == null) return "Vui lòng chọn lớp học.";
            if (s.DateOfBirth > DateTime.Today.AddYears(-15)) return "Sinh viên phải từ 15 tuổi trở lên.";
            if (string.IsNullOrWhiteSpace(s.Email)) return "Vui lòng nhập email.";
            if (!Regex.IsMatch(s.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return "Email không hợp lệ.";
            if (string.IsNullOrWhiteSpace(s.Phone)) return "Vui lòng nhập điện thoại.";
            if (!Regex.IsMatch(s.Phone, @"^0\d{9}$")) return "Điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.";
            if (s.Score < 0 || s.Score > 10) return "Điểm phải nằm trong khoảng 0 - 10.";
            return null;
        }

        public string Add(Student s)
        {
            string error = Validate(s);
            if (error != null) return error;
            if (FindById(s.StudentId) != null) return "Mã sinh viên đã tồn tại.";

            s.ClassId = s.SchoolClass.ClassId;
            students.Add(s);
            s.SchoolClass.Students.Add(s); // cap nhat phia lop
            return null;
        }

        public string Update(Student s)
        {
            string error = Validate(s);
            if (error != null) return error;
            Student old = FindById(s.StudentId);
            if (old == null) return "Không tìm thấy sinh viên cần sửa (không được đổi mã SV).";

            // Neu doi lop thi chuyen sinh vien sang lop moi
            if (old.SchoolClass != s.SchoolClass)
            {
                old.SchoolClass.Students.Remove(old);
                s.SchoolClass.Students.Add(old);
            }
            old.FullName = s.FullName;
            old.DateOfBirth = s.DateOfBirth;
            old.Gender = s.Gender;
            old.Email = s.Email;
            old.Phone = s.Phone;
            old.Score = s.Score;
            old.Status = s.Status;
            old.SchoolClass = s.SchoolClass;
            old.ClassId = s.SchoolClass.ClassId;
            return null;
        }

        public bool Delete(string id)
        {
            Student s = FindById(id);
            if (s == null) return false;
            students.Remove(s);
            if (s.SchoolClass != null) s.SchoolClass.Students.Remove(s);
            return true;
        }

        /// <summary>Tim theo tu khoa (ma, ten, email, dien thoai), loc theo lop va diem toi thieu.</summary>
        public List<Student> Search(string keyword, SchoolClass schoolClass, double minScore)
        {
            string kw = (keyword ?? "").Trim().ToLower();
            IEnumerable<Student> q = schoolClass == null ? students : schoolClass.Students;
            return q.Where(s =>
                        (kw == "" ||
                         s.StudentId.ToLower().Contains(kw) ||
                         s.FullName.ToLower().Contains(kw) ||
                         s.Email.ToLower().Contains(kw) ||
                         s.Phone.Contains(kw)) &&
                        s.Score >= minScore)
                    .OrderBy(s => s.StudentId)
                    .ToList();
        }

        private void SeedData()
        {
            var ktpm = new SchoolClass("KTPM01", "Kỹ thuật phần mềm 01");
            var ttnt = new SchoolClass("TTNT01", "Trí tuệ nhân tạo 01");
            var khdl = new SchoolClass("KHDL01", "Khoa học dữ liệu 01");
            classes.AddRange(new[] { ktpm, ttnt, khdl });

            Add(Make("SV000123", "Nguyễn Văn An", new DateTime(2006, 8, 15), "Nam", "an.nv@vju.ac.vn", "0912345678", 8.5, ktpm));
            Add(Make("SV000124", "Trần Minh Anh", new DateTime(2006, 1, 22), "Nữ", "anh.tm@vju.ac.vn", "0987654321", 9.0, ttnt));
            Add(Make("SV000125", "Lê Hoàng Bình", new DateTime(2006, 5, 9), "Nam", "binh.lh@vju.ac.vn", "0355556677", 7.4, ktpm));
            Add(Make("SV000126", "Đỗ Thị Hồng", new DateTime(2006, 11, 30), "Nữ", "hong.dt@vju.ac.vn", "0777888999", 8.1, khdl));
        }

        private static Student Make(string id, string name, DateTime dob, string gender,
                                    string email, string phone, double score, SchoolClass c)
        {
            return new Student
            {
                StudentId = id, FullName = name, DateOfBirth = dob, Gender = gender,
                Email = email, Phone = phone, Score = score, Status = Statuses[0], SchoolClass = c
            };
        }
    }
}
