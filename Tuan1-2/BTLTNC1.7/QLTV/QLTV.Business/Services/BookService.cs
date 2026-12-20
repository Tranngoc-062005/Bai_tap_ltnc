using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    public interface IBookService
    {
        List<Book> Search(string keyword, string categoryId);
        Book Get(string bookId);
        void Add(Book book);
        void Update(Book book);
        void Delete(string bookId);
        List<BookCopy> GetCopies(string bookId);
        BookCopy GetCopy(string copyId);
        void SetCopyStatus(string copyId, CopyStatus status);
    }

    /// <summary>Quan ly dau sach va tinh trang ban sao.</summary>
    public class BookService : IBookService
    {
        private readonly IUnitOfWork uow;

        public BookService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public List<Book> Search(string keyword, string categoryId)
        {
            string kw = (keyword ?? "").Trim().ToLower();
            IQueryable<Book> q = uow.Books.Query();
            if (!string.IsNullOrEmpty(categoryId)) q = q.Where(b => b.CategoryId == categoryId);
            if (kw.Length > 0)
                q = q.Where(b => b.BookId.ToLower().Contains(kw) || b.Title.ToLower().Contains(kw) ||
                                 (b.Author != null && b.Author.ToLower().Contains(kw)) ||
                                 (b.Publisher != null && b.Publisher.ToLower().Contains(kw)));
            return q.OrderBy(b => b.BookId).ToList();
        }

        public Book Get(string bookId)
        {
            return string.IsNullOrWhiteSpace(bookId) ? null : uow.Books.Find(bookId.Trim().ToUpper());
        }

        public void Add(Book book)
        {
            Validate(book);
            if (uow.Books.Find(book.BookId) != null)
                throw new BusinessException("Mã đầu sách đã tồn tại.", "BookId");

            book.Quantity = 0; // so luong tang khi nhap sach (phieu nhap)
            uow.Books.Add(book);
            uow.SaveChanges();
        }

        public void Update(Book book)
        {
            Validate(book);
            Book old = uow.Books.Find(book.BookId);
            if (old == null) throw new BusinessException("Không tìm thấy đầu sách cần sửa.", "BookId");

            old.Title = book.Title;
            old.Author = book.Author;
            old.Publisher = book.Publisher;
            old.CategoryId = book.CategoryId;
            uow.Books.Update(old);
            uow.SaveChanges();
        }

        /// <summary>Chi xoa duoc khi thu vien chua nhap ve cuon nao cua dau sach nay.</summary>
        public void Delete(string bookId)
        {
            Book old = uow.Books.Find(bookId);
            if (old == null) throw new BusinessException("Không tìm thấy đầu sách cần xóa.", "BookId");
            if (uow.BookCopies.Query().Any(c => c.BookId == bookId) ||
                uow.ImportReceipts.Query().Any(r => r.BookId == bookId))
                throw new BusinessException("Không thể xóa: đầu sách đã có sách nhập về thư viện.");

            uow.Books.Remove(old);
            uow.SaveChanges();
        }

        public List<BookCopy> GetCopies(string bookId)
        {
            return uow.BookCopies.Query().Where(c => c.BookId == bookId).OrderBy(c => c.CopyId).ToList();
        }

        public BookCopy GetCopy(string copyId)
        {
            return string.IsNullOrWhiteSpace(copyId) ? null : uow.BookCopies.Find(copyId.Trim().ToUpper());
        }

        /// <summary>Danh dau ban sao hong / con dung (khong ap dung cho ban dang cho muon).</summary>
        public void SetCopyStatus(string copyId, CopyStatus status)
        {
            BookCopy copy = uow.BookCopies.Find(copyId);
            if (copy == null) throw new BusinessException("Không tìm thấy bản sao.", "CopyId");
            if (copy.Status == CopyStatus.Borrowed || status == CopyStatus.Borrowed)
                throw new BusinessException("Trạng thái 'Đã cho mượn' chỉ thay đổi qua chức năng mượn / trả.");

            copy.Status = status;
            uow.BookCopies.Update(copy);
            uow.SaveChanges();
        }

        private void Validate(Book b)
        {
            if (b == null) throw new BusinessException("Chưa có thông tin đầu sách.");
            b.BookId = (b.BookId ?? "").Trim().ToUpper();
            b.Title = (b.Title ?? "").Trim();
            b.Author = (b.Author ?? "").Trim();
            b.Publisher = (b.Publisher ?? "").Trim();

            if (b.BookId.Length == 0 || b.BookId.Length > 10)
                throw new BusinessException("Mã đầu sách không được trống và tối đa 10 ký tự.", "BookId");
            if (b.Title.Length == 0)
                throw new BusinessException("Tiêu đề không được để trống.", "Title");
            if (b.Author.Length == 0)
                throw new BusinessException("Tác giả không được để trống.", "Author");
            if (string.IsNullOrEmpty(b.CategoryId) || uow.Categories.Find(b.CategoryId) == null)
                throw new BusinessException("Vui lòng chọn loại sách hợp lệ.", "CategoryId");
        }
    }
}
