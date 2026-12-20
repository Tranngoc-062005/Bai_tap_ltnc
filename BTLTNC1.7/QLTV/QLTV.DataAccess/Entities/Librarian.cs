using System.ComponentModel.DataAnnotations;

namespace QLTV.DataAccess.Entities
{
    /// <summary>Thu thu (ma thu thu, ten, mat khau). Mat khau luu duoi dang bam SHA-256.</summary>
    public class Librarian
    {
        [Key]
        [MaxLength(10)]
        public string LibrarianId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(64)]
        public string PasswordHash { get; set; }
    }
}
