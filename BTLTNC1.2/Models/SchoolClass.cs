using System.Collections.Generic;

namespace QuanLySinhVien.Models
{
    /// <summary>
    /// Lop thuc the Lop hoc. Mot lop co nhieu sinh vien (quan he 1 - n).
    /// </summary>
    public class SchoolClass
    {
        public string ClassId { get; set; }
        public string ClassName { get; set; }

        // Danh sach sinh vien thuoc lop (phia "n" cua quan he)
        public List<Student> Students { get; private set; }

        public SchoolClass(string classId, string className)
        {
            ClassId = classId;
            ClassName = className;
            Students = new List<Student>();
        }

        public override string ToString()
        {
            return ClassName; // hien thi trong ComboBox
        }
    }
}
