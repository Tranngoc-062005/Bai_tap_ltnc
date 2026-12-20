using System;

namespace QuanLySinhVien.Models
{
    /// <summary>
    /// Lop thuc the Sinh vien. Moi sinh vien thuoc dung 1 lop hoc.
    /// </summary>
    public class Student
    {
        public string StudentId { get; set; }
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }      // "Nam" / "Nu"
        public string Email { get; set; }
        public string Phone { get; set; }
        public double Score { get; set; }
        public string Status { get; set; }      // Dang hoc, Bao luu, ...

        // Khoa ngoai + tham chieu toi lop (phia "1" cua quan he)
        public string ClassId { get; set; }
        public SchoolClass SchoolClass { get; set; }

        public string ClassName
        {
            get { return SchoolClass == null ? "" : SchoolClass.ClassName; }
        }

        public Student Clone()
        {
            return (Student)MemberwiseClone();
        }
    }
}
