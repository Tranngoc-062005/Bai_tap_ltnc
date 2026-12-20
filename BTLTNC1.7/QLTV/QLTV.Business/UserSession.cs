using QLTV.DataAccess.Entities;

namespace QLTV.Business
{
    /// <summary>
    /// Luu thu thu dang dang nhap. Dang ky Singleton trong DI de moi service dung chung.
    /// </summary>
    public class UserSession
    {
        public Librarian CurrentLibrarian { get; set; }

        public bool IsLoggedIn
        {
            get { return CurrentLibrarian != null; }
        }

        /// <summary>Ma thu thu hien tai; nem loi neu chua dang nhap.</summary>
        public string RequireLibrarianId()
        {
            if (CurrentLibrarian == null)
                throw new BusinessException("Bạn cần đăng nhập để thực hiện chức năng này.");
            return CurrentLibrarian.LibrarianId;
        }
    }
}
