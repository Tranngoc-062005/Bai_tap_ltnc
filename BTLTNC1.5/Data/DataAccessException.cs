using System;

namespace QuanLySinhVien.Data
{
    /// <summary>
    /// Ngoai le cua tang DataAccess: loi ket noi, loi cau lenh SQL, vi pham rang buoc...
    /// </summary>
    public class DataAccessException : Exception
    {
        public DataAccessException(string message) : base(message) { }
        public DataAccessException(string message, Exception inner) : base(message, inner) { }
    }
}
