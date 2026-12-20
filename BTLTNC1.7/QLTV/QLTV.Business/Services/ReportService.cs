using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    /// <summary>Mot dong thong ke luot muon theo dau sach.</summary>
    public class BookBorrowStat
    {
        public int Rank { get; set; }
        public string BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int BorrowCount { get; set; }
    }

    public interface IReportService
    {
        List<BookBorrowStat> TopBorrowedBooks(int top);
        List<TicketView> ReadersOwingBooks(string readerId, string course, bool overdueOnly);
    }

    /// <summary>Thong ke sach muon nhieu nhat, danh sach doc gia con no sach.</summary>
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork uow;

        public ReportService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        /// <summary>Cac dau sach co luot muon cao nhat, lay so luong theo yeu cau.</summary>
        public List<BookBorrowStat> TopBorrowedBooks(int top)
        {
            if (top < 1 || top > 100)
                throw new BusinessException("Số lượng thống kê phải từ 1 đến 100.", "Top");

            var countByBook = (from t in uow.BorrowTickets.Query()
                               join c in uow.BookCopies.Query() on t.CopyId equals c.CopyId
                               group t by c.BookId into g
                               select new { BookId = g.Key, Count = g.Count() })
                              .OrderByDescending(x => x.Count).ThenBy(x => x.BookId)
                              .Take(top).ToList();

            List<string> ids = countByBook.Select(x => x.BookId).ToList();
            Dictionary<string, Book> books = uow.Books.Query().Where(b => ids.Contains(b.BookId)).ToList()
                .ToDictionary(b => b.BookId);

            int rank = 1;
            return countByBook.Select(x => new BookBorrowStat
            {
                Rank = rank++, BookId = x.BookId,
                Title = books.ContainsKey(x.BookId) ? books[x.BookId].Title : "",
                Author = books.ContainsKey(x.BookId) ? books[x.BookId].Author : "",
                BorrowCount = x.Count
            }).ToList();
        }

        /// <summary>Doc gia con no sach (dang muon), loc theo ma doc gia va / hoac khoa hoc.</summary>
        public List<TicketView> ReadersOwingBooks(string readerId, string course, bool overdueOnly)
        {
            IQueryable<BorrowTicket> q = uow.BorrowTickets.Query().Where(t => t.Status == TicketStatus.Borrowing);
            if (!string.IsNullOrWhiteSpace(readerId))
            {
                string id = readerId.Trim().ToUpper();
                q = q.Where(t => t.ReaderId == id);
            }
            if (!string.IsNullOrWhiteSpace(course))
            {
                string k = course.Trim();
                List<string> idsOfCourse = uow.Readers.Query().Where(r => r.Course == k).Select(r => r.ReaderId).ToList();
                q = q.Where(t => idsOfCourse.Contains(t.ReaderId));
            }

            List<TicketView> result = BorrowService.ToViews(uow, q.ToList());
            if (overdueOnly) result = result.Where(v => v.DaysOverdue > 0).ToList();
            return result.OrderBy(v => v.ReaderId).ThenBy(v => v.DueDate).ToList();
        }
    }
}
