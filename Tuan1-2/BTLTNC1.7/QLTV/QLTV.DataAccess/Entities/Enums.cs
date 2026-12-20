namespace QLTV.DataAccess.Entities
{
    /// <summary>Tinh trang ban sao sach.</summary>
    public enum CopyStatus
    {
        Available = 0,  // Con trong thu vien
        Borrowed = 1,   // Da cho muon
        Damaged = 2     // Hong
    }

    /// <summary>Loai doc gia.</summary>
    public enum ReaderType
    {
        Student = 0,    // Sinh vien
        Lecturer = 1    // Can bo, giang vien
    }

    /// <summary>Tinh trang phieu muon.</summary>
    public enum TicketStatus
    {
        Borrowing = 0,  // Dang muon
        Returned = 1    // Da tra
    }
}
