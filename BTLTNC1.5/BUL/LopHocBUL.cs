using System.Collections.Generic;
using QuanLySinhVien.Data.DAL;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.BUL
{
    /// <summary>
    /// Tang Business cho Lop hoc. DataAccessException tu DAL duoc nem tiep len View.
    /// </summary>
    public class LopHocBUL
    {
        private readonly LopHocDAL lopDAL = new LopHocDAL();

        public List<LopHoc> GetAllLopHoc()
        {
            return lopDAL.GetAllLopHoc();
        }

        public LopHoc GetLopHocById(string maLop)
        {
            if (string.IsNullOrWhiteSpace(maLop))
                throw new BusinessException("Mã lớp không được để trống.", "MaLop");
            return lopDAL.GetLopHocById(maLop);
        }
    }
}
