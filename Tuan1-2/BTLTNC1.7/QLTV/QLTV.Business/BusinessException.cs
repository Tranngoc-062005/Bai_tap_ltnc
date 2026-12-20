using System;

namespace QLTV.Business
{
    /// <summary>
    /// Ngoai le nghiep vu (du lieu sai, vi pham quy dinh thu vien...).
    /// Field: ten truong bi loi (neu co) de giao dien hien ErrorProvider dung o.
    /// </summary>
    public class BusinessException : Exception
    {
        public string Field { get; private set; }

        public BusinessException(string message, string field = null) : base(message)
        {
            Field = field;
        }
    }
}
