using System;
using Microsoft.EntityFrameworkCore;
using QLTV.DataAccess.Entities;

namespace QLTV.DataAccess.Repositories
{
    /// <summary>Unit of Work dung chung mot QLTVDBContext cho tat ca repository.</summary>
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly QLTVDBContext context;

        public EfUnitOfWork(QLTVDBContext context)
        {
            this.context = context;
            Categories = new EfRepository<Category>(context);
            Books = new EfRepository<Book>(context);
            BookCopies = new EfRepository<BookCopy>(context);
            Readers = new EfRepository<Reader>(context);
            Librarians = new EfRepository<Librarian>(context);
            BorrowTickets = new EfRepository<BorrowTicket>(context);
            ImportReceipts = new EfRepository<ImportReceipt>(context);
        }

        public IRepository<Category> Categories { get; private set; }
        public IRepository<Book> Books { get; private set; }
        public IRepository<BookCopy> BookCopies { get; private set; }
        public IRepository<Reader> Readers { get; private set; }
        public IRepository<Librarian> Librarians { get; private set; }
        public IRepository<BorrowTicket> BorrowTickets { get; private set; }
        public IRepository<ImportReceipt> ImportReceipts { get; private set; }

        public int SaveChanges()
        {
            try
            {
                return context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                // Huy cac thay doi chua luu de lan sau khong bi loi lap lai
                foreach (var entry in context.ChangeTracker.Entries())
                    entry.State = EntityState.Detached;
                throw new DataAccessException("Không lưu được dữ liệu: " + (ex.InnerException ?? ex).Message, ex);
            }
        }
    }

    /// <summary>Ngoai le cua tang DataAccess.</summary>
    public class DataAccessException : Exception
    {
        public DataAccessException(string message, Exception inner) : base(message, inner) { }
    }
}
