using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTV.DataAccess.Entities
{
    /// <summary>
    /// Phieu muon (ma ban sao muon, ma doc gia, ma thu thu cho muon, ngay muon, han tra, ngay tra, tinh trang).
    /// </summary>
    public class BorrowTicket
    {
        [Key]
        public int TicketId { get; set; }

        [Required]
        [MaxLength(20)]
        public string CopyId { get; set; }

        [Required]
        [MaxLength(10)]
        public string ReaderId { get; set; }

        [Required]
        [MaxLength(10)]
        public string LibrarianId { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public TicketStatus Status { get; set; }

        [ForeignKey("CopyId")]
        public virtual BookCopy Copy { get; set; }

        [ForeignKey("ReaderId")]
        public virtual Reader Reader { get; set; }

        [ForeignKey("LibrarianId")]
        public virtual Librarian Librarian { get; set; }
    }
}
