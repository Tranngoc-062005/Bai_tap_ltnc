using System.Collections.Generic;
using QuanLySinhVien.Data.DAL;
using QuanLySinhVien.Data.Entity;

namespace QuanLySinhVien.BUL
{
    /// <summary>
    /// Tang nghiep vu Lop hoc.
    /// </summary>
    public class LopBUL
    {
        private readonly LopDAL lopDAL;

        public LopBUL()
        {
            lopDAL = new LopDAL();
        }

        public List<LopHoc> GetAllLopHoc()
        {
            return lopDAL.GetAllLopHoc();
        }

        public LopHoc GetLopHocById(string maLop)
        {
            return lopDAL.GetLopHocById(maLop);
        }
    }
}
