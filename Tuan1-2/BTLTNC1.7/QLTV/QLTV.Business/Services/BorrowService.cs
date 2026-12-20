using System;
using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    /// <summary>Mot dong hien thi phieu muon (kem ten doc gia, tieu de sach).</summary>
    public class TicketView
    {
        public int TicketId { get; set; }
        public string ReaderId { get; set; }
        public string ReaderName { get; set; }
        public string Course { get; set; }
        public string CopyId { get; set; }
        public string Title { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string StatusText { get; set; }
        public int DaysOverdue { get; set; }
    }

    public interface IBorrowService
    {
        BorrowTicket Borrow(string readerId, string copyId, int days);
        void Return(int ticketId, bool damaged);
        int CountBorrowing(string readerId);
        List<TicketView> GetTickets(string readerId, bool borrowingOnly);
    }

    /// <summary>
    /// Quan ly muon tra: moi doc gia muon toi da 3 cuon cung luc, thoi gian muon toi da 14 ngay.
    /// </summary>
    public class BorrowService : IBorrowService
    {
        public const int MaxBooksPerReader = 3;
        public const int MaxBorrowDays = 14;

        private readonly IUnitOfWork uow;
        private readonly UserSession session;

        public BorrowService(IUnitOfWork uow, UserSession session)
        {
            this.uow = uow;
            this.session = session;
        }

        public BorrowTicket Borrow(string readerId, string copyId, int days)
        {
            string librarianId = session.RequireLibrarianId();

            Reader reader = string.IsNullOrWhiteSpace(readerId) ? null : uow.Readers.Find(readerId.Trim().ToUpper());
            if (reader == null) throw new BusinessException("Không tìm thấy độc giả.", "ReaderId");

            BookCopy copy = string.IsNullOrWhiteSpace(copyId) ? null : uow.BookCopies.Find(copyId.Trim().ToUpper());
            if (copy == null) throw new BusinessException("Không tìm thấy mã bản sao.", "CopyId");
            if (copy.Status == CopyStatus.Borrowed) throw new BusinessException("Cuốn sách này đang được người khác mượn.", "CopyId");
            if (copy.Status == CopyStatus.Damaged) throw new BusinessException("Cuốn sách này bị hỏng, không cho mượn.", "CopyId");

            if (days < 1 || days > MaxBorrowDays)
                throw new BusinessException("Thời gian mượn từ 1 đến " + MaxBorrowDays + " ngày.", "Days");
            if (CountBorrowing(reader.ReaderId) >= MaxBooksPerReader)
                throw new BusinessException("Độc giả đã mượn đủ " + MaxBooksPerReader + " cuốn, cần trả bớt trước khi mượn thêm.", "ReaderId");

            var ticket = new BorrowTicket
            {
                CopyId = copy.CopyId, ReaderId = reader.ReaderId, LibrarianId = librarianId,
                BorrowDate = DateTime.Today, DueDate = DateTime.Today.AddDays(days), Status = TicketStatus.Borrowing
            };
            copy.Status = CopyStatus.Borrowed;
            uow.BookCopies.Update(copy);
            uow.BorrowTickets.Add(ticket);
            uow.SaveChanges();
            return ticket;
        }

        public void Return(int ticketId, bool damaged)
        {
            BorrowTicket t = uow.BorrowTickets.Find(ticketId);
            if (t == null) throw new BusinessException("Không tìm thấy phiếu mượn.");
            if (t.Status == TicketStatus.Returned) throw new BusinessException("Phiếu mượn này đã trả sách.");

            t.Status = TicketStatus.Returned;
            t.ReturnDate = DateTime.Today;
            uow.BorrowTickets.Update(t);

            BookCopy copy = uow.BookCopies.Find(t.CopyId);
            if (copy != null)
            {
                copy.Status = damaged ? CopyStatus.Damaged : CopyStatus.Available;
                uow.BookCopies.Update(copy);
            }
            uow.SaveChanges();
        }

        public int CountBorrowing(string readerId)
        {
            return uow.BorrowTickets.Query().Count(t => t.ReaderId == readerId && t.Status == TicketStatus.Borrowing);
        }

        public List<TicketView> GetTickets(string readerId, bool borrowingOnly)
        {
            IQueryable<BorrowTicket> q = uow.BorrowTickets.Query();
            if (!string.IsNullOrWhiteSpace(readerId))
            {
                string id = readerId.Trim().ToUpper();
                q = q.Where(t => t.ReaderId == id);
            }
            if (borrowingOnly) q = q.Where(t => t.Status == TicketStatus.Borrowing);
            return ToViews(uow, q.ToList());
        }

        /// <summary>Ghep phieu muon voi ten doc gia va tieu de sach.</summary>
        internal static List<TicketView> ToViews(IUnitOfWork uow, List<BorrowTicket> tickets)
        {
            List<string> readerIds = tickets.Select(t => t.ReaderId).Distinct().ToList();
            List<string> copyIds = tickets.Select(t => t.CopyId).Distinct().ToList();
            Dictionary<string, Reader> readers = uow.Readers.Query().Where(r => readerIds.Contains(r.ReaderId)).ToList()
                .ToDictionary(r => r.ReaderId);
            Dictionary<string, string> copyToBook = uow.BookCopies.Query().Where(c => copyIds.Contains(c.CopyId)).ToList()
                .ToDictionary(c => c.CopyId, c => c.BookId);
            List<string> bookIds = copyToBook.Values.Distinct().ToList();
            Dictionary<string, string> titles = uow.Books.Query().Where(b => bookIds.Contains(b.BookId)).ToList()
                .ToDictionary(b => b.BookId, b => b.Title);

            return tickets.OrderByDescending(t => t.BorrowDate).ThenByDescending(t => t.TicketId).Select(t =>
            {
                Reader r;
                readers.TryGetValue(t.ReaderId, out r);
                string bookId;
                string title = copyToBook.TryGetValue(t.CopyId, out bookId) && titles.ContainsKey(bookId) ? titles[bookId] : "";
                int overdue = t.Status == TicketStatus.Borrowing ? Math.Max(0, (DateTime.Today - t.DueDate.Date).Days) : 0;
                return new TicketView
                {
                    TicketId = t.TicketId, ReaderId = t.ReaderId, ReaderName = r == null ? "" : r.Name,
                    Course = r == null ? "" : r.Course, CopyId = t.CopyId, Title = title,
                    BorrowDate = t.BorrowDate, DueDate = t.DueDate, ReturnDate = t.ReturnDate,
                    StatusText = t.Status == TicketStatus.Returned ? "Đã trả" : (overdue > 0 ? "Quá hạn" : "Đang mượn"),
                    DaysOverdue = overdue
                };
            }).ToList();
        }
    }
}
