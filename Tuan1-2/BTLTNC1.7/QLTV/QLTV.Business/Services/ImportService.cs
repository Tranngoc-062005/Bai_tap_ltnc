using System;
using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    public interface IImportService
    {
        List<ImportReceipt> GetAll();
        ImportReceipt Add(string bookId, int quantity, DateTime importDate, string supplier);
        void Update(int receiptId, int quantity, DateTime importDate, string supplier);
        void Delete(int receiptId);
    }

    /// <summary>
    /// Quan ly phieu nhap: nhap moi hoac nhap bo sung mot dau sach.
    /// Moi cuon nhap ve la mot ban sao (BookCopy) co ma dang BookId-001, BookId-002...
    /// </summary>
    public class ImportService : IImportService
    {
        private readonly IUnitOfWork uow;
        private readonly UserSession session;

        public ImportService(IUnitOfWork uow, UserSession session)
        {
            this.uow = uow;
            this.session = session;
        }

        public List<ImportReceipt> GetAll()
        {
            return uow.ImportReceipts.Query().OrderByDescending(r => r.ImportDate).ThenByDescending(r => r.ReceiptId).ToList();
        }

        public ImportReceipt Add(string bookId, int quantity, DateTime importDate, string supplier)
        {
            string librarianId = session.RequireLibrarianId();
            Book book = FindBook(bookId);
            ValidateQuantityAndDate(quantity, importDate);

            var receipt = new ImportReceipt
            {
                BookId = book.BookId, Quantity = quantity, ImportDate = importDate.Date,
                Supplier = (supplier ?? "").Trim(), LibrarianId = librarianId
            };
            uow.ImportReceipts.Add(receipt);
            uow.SaveChanges(); // lay ReceiptId tu CSDL

            AddCopies(book, receipt.ReceiptId, quantity);
            uow.SaveChanges();
            return receipt;
        }

        /// <summary>
        /// Sua phieu nhap. Tang so luong: tao them ban sao.
        /// Giam so luong: chi bot duoc cac ban sao cua phieu nay dang con trong thu vien.
        /// </summary>
        public void Update(int receiptId, int quantity, DateTime importDate, string supplier)
        {
            ImportReceipt receipt = uow.ImportReceipts.Find(receiptId);
            if (receipt == null) throw new BusinessException("Không tìm thấy phiếu nhập.");
            ValidateQuantityAndDate(quantity, importDate);
            Book book = FindBook(receipt.BookId);

            int diff = quantity - receipt.Quantity;
            if (diff > 0)
            {
                AddCopies(book, receipt.ReceiptId, diff);
            }
            else if (diff < 0)
            {
                List<BookCopy> available = uow.BookCopies.Query()
                    .Where(c => c.ImportReceiptId == receiptId && c.Status == CopyStatus.Available)
                    .OrderByDescending(c => c.CopyId).ToList();
                if (available.Count < -diff)
                    throw new BusinessException("Không thể giảm số lượng: chỉ còn " + available.Count +
                                                " cuốn của phiếu này đang ở thư viện.", "Quantity");
                foreach (BookCopy c in available.Take(-diff)) uow.BookCopies.Remove(c);
                book.Quantity += diff;
                uow.Books.Update(book);
            }

            receipt.Quantity = quantity;
            receipt.ImportDate = importDate.Date;
            receipt.Supplier = (supplier ?? "").Trim();
            uow.ImportReceipts.Update(receipt);
            uow.SaveChanges();
        }

        /// <summary>Xoa phieu nhap khi moi cuon cua phieu deu con trong thu vien va chua tung duoc muon.</summary>
        public void Delete(int receiptId)
        {
            ImportReceipt receipt = uow.ImportReceipts.Find(receiptId);
            if (receipt == null) throw new BusinessException("Không tìm thấy phiếu nhập.");

            List<BookCopy> copies = uow.BookCopies.Query().Where(c => c.ImportReceiptId == receiptId).ToList();
            List<string> copyIds = copies.Select(c => c.CopyId).ToList();
            if (copies.Any(c => c.Status == CopyStatus.Borrowed) ||
                uow.BorrowTickets.Query().Any(t => copyIds.Contains(t.CopyId)))
                throw new BusinessException("Không thể xóa: đã có sách của phiếu nhập này được cho mượn.");

            Book book = FindBook(receipt.BookId);
            foreach (BookCopy c in copies) uow.BookCopies.Remove(c);
            book.Quantity -= copies.Count;
            uow.Books.Update(book);
            uow.ImportReceipts.Remove(receipt);
            uow.SaveChanges();
        }

        private void AddCopies(Book book, int receiptId, int count)
        {
            int next = uow.BookCopies.Query().Where(c => c.BookId == book.BookId)
                .Select(c => c.CopyId).ToList()
                .Select(id => ParseSequence(id)).DefaultIfEmpty(0).Max() + 1;

            for (int i = 0; i < count; i++)
            {
                uow.BookCopies.Add(new BookCopy
                {
                    CopyId = book.BookId + "-" + (next + i).ToString("000"),
                    BookId = book.BookId, Status = CopyStatus.Available, ImportReceiptId = receiptId
                });
            }
            book.Quantity += count;
            uow.Books.Update(book);
        }

        private static int ParseSequence(string copyId)
        {
            int dash = copyId.LastIndexOf('-');
            int n;
            return dash >= 0 && int.TryParse(copyId.Substring(dash + 1), out n) ? n : 0;
        }

        private Book FindBook(string bookId)
        {
            Book book = string.IsNullOrWhiteSpace(bookId) ? null : uow.Books.Find(bookId.Trim().ToUpper());
            if (book == null) throw new BusinessException("Vui lòng chọn đầu sách hợp lệ.", "BookId");
            return book;
        }

        private static void ValidateQuantityAndDate(int quantity, DateTime importDate)
        {
            if (quantity <= 0 || quantity > 1000)
                throw new BusinessException("Số lượng nhập phải từ 1 đến 1000.", "Quantity");
            if (importDate.Date > DateTime.Today)
                throw new BusinessException("Ngày nhập không được sau ngày hôm nay.", "ImportDate");
        }
    }
}
