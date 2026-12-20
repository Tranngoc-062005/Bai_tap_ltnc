using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.DataAccess.Entities
{
    /// <summary>Dau sach (ma dau sach, tieu de, nha xuat ban, tac gia, so luong).</summary>
    public class Book
    {
        [Key]
        [MaxLength(10)]
        public string BookId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [MaxLength(100)]
        public string Publisher { get; set; }

        [MaxLength(100)]
        public string Author { get; set; }

        /// <summary>So ban sao hien co (cap nhat khi nhap sach).</summary>
        public int Quantity { get; set; }

        [Required]
        [MaxLength(10)]
        public string CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public virtual ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    }
}
