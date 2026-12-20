using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.DataAccess.Entities
{
    /// <summary>Ban sao cua mot dau sach (ma dau sach, ma ban sao, tinh trang).</summary>
    public class BookCopy
    {
        [Key]
        [MaxLength(20)]
        public string CopyId { get; set; }

        [Required]
        [MaxLength(10)]
        public string BookId { get; set; }

        public CopyStatus Status { get; set; }

        /// <summary>Phieu nhap da dua ban sao nay vao thu vien.</summary>
        public int? ImportReceiptId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("ImportReceiptId")]
        public virtual ImportReceipt ImportReceipt { get; set; }
    }
}
