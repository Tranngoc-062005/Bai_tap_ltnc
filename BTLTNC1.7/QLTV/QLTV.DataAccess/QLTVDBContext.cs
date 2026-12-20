using System;
using Microsoft.EntityFrameworkCore;
using QLTV.DataAccess.Entities;

namespace QLTV.DataAccess
{
    /// <summary>
    /// DbContext cua ung dung Quan ly thu vien (Code First).
    /// Moi DbSet tuong ung mot bang trong co so du lieu QLTV.
    /// </summary>
    public class QLTVDBContext : DbContext
    {
        // Sua Server cho dung may cua ban, VD: LAPTOP-XXX\SQLEXPRESS hoac (localdb)\MSSQLLocalDB
        public const string DefaultConnectionString =
            @"Server=.\SQLEXPRESS; Database=QLTV; Integrated Security=True; TrustServerCertificate=True";

        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Librarian> Librarians { get; set; }
        public DbSet<BorrowTicket> BorrowTickets { get; set; }
        public DbSet<ImportReceipt> ImportReceipts { get; set; }

        public QLTVDBContext()
        {
        }

        public QLTVDBContext(DbContextOptions<QLTVDBContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Chi dung chuoi mac dinh khi chua duoc cau hinh tu ben ngoai (DI)
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(DefaultConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Khong cho xoa day chuyen: xoa loai / dau sach / doc gia phai do tang Business kiem tra truoc
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category).WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookCopy>()
                .HasOne(c => c.Book).WithMany(b => b.Copies)
                .HasForeignKey(c => c.BookId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookCopy>()
                .HasOne(c => c.ImportReceipt).WithMany(r => r.Copies)
                .HasForeignKey(c => c.ImportReceiptId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowTicket>()
                .HasOne(t => t.Reader).WithMany(r => r.BorrowTickets)
                .HasForeignKey(t => t.ReaderId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowTicket>()
                .HasOne(t => t.Copy).WithMany()
                .HasForeignKey(t => t.CopyId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BorrowTicket>()
                .HasOne(t => t.Librarian).WithMany()
                .HasForeignKey(t => t.LibrarianId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImportReceipt>()
                .HasOne(r => r.Librarian).WithMany()
                .HasForeignKey(r => r.LibrarianId).OnDelete(DeleteBehavior.Restrict);

            SeedData(modelBuilder);
        }

        /// <summary>Du lieu mau duoc dua vao CSDL khi chay update-database.</summary>
        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Tai khoan mac dinh: admin / 123456 (gia tri bam SHA-256 cua "123456")
            modelBuilder.Entity<Librarian>().HasData(
                new Librarian
                {
                    LibrarianId = "admin", Name = "Quản trị thư viện",
                    PasswordHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"
                });

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = "CNTT", Description = "Công nghệ thông tin" },
                new Category { CategoryId = "KT", Description = "Kinh tế" },
                new Category { CategoryId = "NN", Description = "Ngoại ngữ" });

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = "B001", Title = "Lập trình C# căn bản", Publisher = "NXB Giáo dục", Author = "Nguyễn Văn A", Quantity = 0, CategoryId = "CNTT" },
                new Book { BookId = "B002", Title = "Cơ sở dữ liệu", Publisher = "NXB Khoa học", Author = "Trần Thị B", Quantity = 0, CategoryId = "CNTT" },
                new Book { BookId = "B003", Title = "Kinh tế vi mô", Publisher = "NXB Kinh tế", Author = "Lê Văn C", Quantity = 0, CategoryId = "KT" },
                new Book { BookId = "B004", Title = "Tiếng Nhật sơ cấp", Publisher = "NXB Trẻ", Author = "Phạm Thị D", Quantity = 0, CategoryId = "NN" });

            modelBuilder.Entity<Reader>().HasData(
                new Reader { ReaderId = "R001", ReaderType = ReaderType.Student, Name = "Trần Hồng Ngọc", Course = "K2023" },
                new Reader { ReaderId = "R002", ReaderType = ReaderType.Student, Name = "Nguyễn Văn An", Course = "K2024" },
                new Reader { ReaderId = "R003", ReaderType = ReaderType.Lecturer, Name = "TS. Lê Minh Hoàng", Course = "" });
        }
    }
}
