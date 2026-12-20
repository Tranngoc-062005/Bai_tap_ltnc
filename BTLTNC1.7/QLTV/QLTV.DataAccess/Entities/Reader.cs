using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLTV.DataAccess.Entities
{
    /// <summary>Doc gia (ma doc gia, loai doc gia, ten, khoa hoc).</summary>
    public class Reader
    {
        [Key]
        [MaxLength(10)]
        public string ReaderId { get; set; }

        public ReaderType ReaderType { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>Khoa hoc (VD: K2023). Can bo / giang vien co the de trong.</summary>
        [MaxLength(20)]
        public string Course { get; set; }

        public virtual ICollection<BorrowTicket> BorrowTickets { get; set; } = new List<BorrowTicket>();
    }
}
