using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace QuanLySinhVien.BUL
{
    /// <summary>
    /// Ngoai le nghiep vu: du lieu khong hop le, ma da ton tai, khong tim thay...
    /// Errors chua loi theo tung truong (MemberNames) de View hien bang ErrorProvider.
    /// </summary>
    public class BusinessException : Exception
    {
        public List<ValidationResult> Errors { get; private set; }

        public BusinessException(string message) : this(message, (string)null) { }

        public BusinessException(string message, string memberName) : base(message)
        {
            Errors = new List<ValidationResult>
            {
                new ValidationResult(message, memberName == null ? new string[0] : new[] { memberName })
            };
        }

        public BusinessException(List<ValidationResult> errors)
            : base("Dữ liệu không hợp lệ:\n- " + string.Join("\n- ", errors.Select(e => e.ErrorMessage)))
        {
            Errors = errors;
        }
    }
}
