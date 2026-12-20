namespace QuanLySinhVien.Data.Entity
{
    /// <summary>
    /// Lop thuc the Lop hoc (phia 1 cua quan he LopHoc 1 - n SinhVien).
    /// </summary>
    public class LopHoc
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }

        public override string ToString()
        {
            return TenLop; // hien thi trong ComboBox
        }
    }
}
