using QLTV.DataAccess.Entities;

namespace QLTV.DataAccess.Repositories
{
    /// <summary>
    /// Gom cac repository cua mot phien lam viec; SaveChanges() luu tat ca thay doi trong mot giao dich.
    /// Tang Business chi phu thuoc vao interface nay (Dependency Injection).
    /// </summary>
    public interface IUnitOfWork
    {
        IRepository<Category> Categories { get; }
        IRepository<Book> Books { get; }
        IRepository<BookCopy> BookCopies { get; }
        IRepository<Reader> Readers { get; }
        IRepository<Librarian> Librarians { get; }
        IRepository<BorrowTicket> BorrowTickets { get; }
        IRepository<ImportReceipt> ImportReceipts { get; }

        int SaveChanges();
    }
}
