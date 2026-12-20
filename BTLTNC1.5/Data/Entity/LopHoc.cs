namespace QuanLySinhVien.Data.Entity
{
    /// <summary>
    /// Lop thuc the Lop hoc (bang LopHoc).
    /// </summary>
    public class LopHoc
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }

        public override string ToString()
        {
            return TenLop;
        }
    }
}
