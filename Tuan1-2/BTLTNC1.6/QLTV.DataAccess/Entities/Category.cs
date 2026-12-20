using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLTV.DataAccess.Entities
{
    /// <summary>Loai sach / nganh dao tao (Ma loai, Mo ta).</summary>
    public class Category
    {
        [Key]
        [MaxLength(10)]
        public string CategoryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
