using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.DataAccess.Entities
{
    /// <summary>
    /// Phieu nhap sach: moi phieu nhap mot dau sach voi so luong ban sao.
    /// Khi luu, he thong tu tao cac ban sao (BookCopy) tuong ung.
    /// </summary>
    public class ImportReceipt
    {
        [Key]
        public int ReceiptId { get; set; }

        [Required]
        [MaxLength(10)]
        public string BookId { get; set; }

        public int Quantity { get; set; }
        public DateTime ImportDate { get; set; }

        [MaxLength(100)]
        public string Supplier { get; set; }

        [Required]
        [MaxLength(10)]
        public string LibrarianId { get; set; }

        [ForeignKey("BookId")]
        public virtual Book Book { get; set; }

        [ForeignKey("LibrarianId")]
        public virtual Librarian Librarian { get; set; }

        public virtual ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    }
}
