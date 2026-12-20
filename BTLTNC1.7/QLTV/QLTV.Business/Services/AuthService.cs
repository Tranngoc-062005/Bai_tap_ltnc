using System.Linq;
using System.Security.Cryptography;
using System.Text;
using QLTV.DataAccess.Entities;
using QLTV.DataAccess.Repositories;

namespace QLTV.Business.Services
{
    public interface IAuthService
    {
        Librarian Login(string librarianId, string password);
        void Logout();
        void ChangePassword(string oldPassword, string newPassword);
    }

    /// <summary>Dang nhap / doi mat khau cho thu thu.</summary>
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork uow;
        private readonly UserSession session;

        public AuthService(IUnitOfWork uow, UserSession session)
        {
            this.uow = uow;
            this.session = session;
        }

        public Librarian Login(string librarianId, string password)
        {
            if (string.IsNullOrWhiteSpace(librarianId))
                throw new BusinessException("Vui lòng nhập mã thủ thư.", "LibrarianId");
            if (string.IsNullOrEmpty(password))
                throw new BusinessException("Vui lòng nhập mật khẩu.", "Password");

            string id = librarianId.Trim();
            Librarian lib = uow.Librarians.Query().FirstOrDefault(l => l.LibrarianId == id);
            if (lib == null || lib.PasswordHash != HashPassword(password))
                throw new BusinessException("Mã thủ thư hoặc mật khẩu không đúng.", "Password");

            session.CurrentLibrarian = lib;
            return lib;
        }

        public void Logout()
        {
            session.CurrentLibrarian = null;
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            string id = session.RequireLibrarianId();
            Librarian lib = uow.Librarians.Find(id);
            if (lib.PasswordHash != HashPassword(oldPassword))
                throw new BusinessException("Mật khẩu cũ không đúng.", "OldPassword");
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                throw new BusinessException("Mật khẩu mới phải có ít nhất 6 ký tự.", "NewPassword");

            lib.PasswordHash = HashPassword(newPassword);
            uow.Librarians.Update(lib);
            uow.SaveChanges();
        }

        /// <summary>Bam SHA-256, tra ve chuoi hex chu thuong.</summary>
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
