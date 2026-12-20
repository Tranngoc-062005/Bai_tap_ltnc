using System.Collections.Generic;
using System.Linq;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    public interface IReaderService
    {
        List<Reader> Search(string keyword);
        Reader Get(string readerId);
        void Add(Reader reader);
        void Update(Reader reader);
        void Delete(string readerId);
    }

    /// <summary>Quan ly doc gia (sinh vien, can bo giang vien).</summary>
    public class ReaderService : IReaderService
    {
        private readonly IUnitOfWork uow;

        public ReaderService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public List<Reader> Search(string keyword)
        {
            string kw = (keyword ?? "").Trim().ToLower();
            IQueryable<Reader> q = uow.Readers.Query();
            if (kw.Length > 0)
                q = q.Where(r => r.ReaderId.ToLower().Contains(kw) || r.Name.ToLower().Contains(kw) ||
                                 (r.Course != null && r.Course.ToLower().Contains(kw)));
            return q.OrderBy(r => r.ReaderId).ToList();
        }

        public Reader Get(string readerId)
        {
            return string.IsNullOrWhiteSpace(readerId) ? null : uow.Readers.Find(readerId.Trim().ToUpper());
        }

        public void Add(Reader reader)
        {
            Validate(reader);
            if (uow.Readers.Find(reader.ReaderId) != null)
                throw new BusinessException("Mã độc giả đã tồn tại.", "ReaderId");

            uow.Readers.Add(reader);
            uow.SaveChanges();
        }

        public void Update(Reader reader)
        {
            Validate(reader);
            Reader old = uow.Readers.Find(reader.ReaderId);
            if (old == null) throw new BusinessException("Không tìm thấy độc giả cần sửa.", "ReaderId");

            old.Name = reader.Name;
            old.ReaderType = reader.ReaderType;
            old.Course = reader.Course;
            uow.Readers.Update(old);
            uow.SaveChanges();
        }

        /// <summary>Chi xoa duoc doc gia chua tung muon sach cua thu vien.</summary>
        public void Delete(string readerId)
        {
            Reader old = uow.Readers.Find(readerId);
            if (old == null) throw new BusinessException("Không tìm thấy độc giả cần xóa.", "ReaderId");
            if (uow.BorrowTickets.Query().Any(t => t.ReaderId == readerId))
                throw new BusinessException("Không thể xóa: độc giả đã từng mượn sách của thư viện.");

            uow.Readers.Remove(old);
            uow.SaveChanges();
        }

        private static void Validate(Reader r)
        {
            if (r == null) throw new BusinessException("Chưa có thông tin độc giả.");
            r.ReaderId = (r.ReaderId ?? "").Trim().ToUpper();
            r.Name = (r.Name ?? "").Trim();
            r.Course = (r.Course ?? "").Trim();

            if (r.ReaderId.Length == 0 || r.ReaderId.Length > 10)
                throw new BusinessException("Mã độc giả không được trống và tối đa 10 ký tự.", "ReaderId");
            if (r.Name.Length < 2 || r.Name.Any(char.IsDigit))
                throw new BusinessException("Tên độc giả không hợp lệ (ít nhất 2 ký tự, không chứa số).", "Name");
            if (r.ReaderType == ReaderType.Student && r.Course.Length == 0)
                throw new BusinessException("Sinh viên phải có khóa học (VD: K2023).", "Course");
        }
    }
}
