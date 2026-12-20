-- =============================================================
-- BTLTNC1.5 - Tao co so du lieu QLSV cho SQL Server
-- Chay file nay trong SQL Server Management Studio (SSMS)
-- =============================================================
IF DB_ID(N'QLSV') IS NULL
    CREATE DATABASE QLSV;
GO
USE QLSV;
GO

IF OBJECT_ID(N'dbo.SinhVien', N'U') IS NOT NULL DROP TABLE dbo.SinhVien;
IF OBJECT_ID(N'dbo.LopHoc', N'U') IS NOT NULL DROP TABLE dbo.LopHoc;
GO

CREATE TABLE dbo.LopHoc
(
    MaLop  VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.SinhVien
(
    MaSV        VARCHAR(10)   NOT NULL PRIMARY KEY,
    MaLop       VARCHAR(10)   NOT NULL REFERENCES dbo.LopHoc(MaLop),
    HoTen       NVARCHAR(100) NOT NULL,
    GioiTinh    NVARCHAR(5)   NOT NULL,
    NgaySinh    DATE          NOT NULL,
    Diem        FLOAT         NOT NULL CHECK (Diem BETWEEN 0 AND 10),
    SoDienThoai VARCHAR(15)   NOT NULL,
    Email       VARCHAR(100)  NOT NULL
);
GO

INSERT INTO dbo.LopHoc (MaLop, TenLop) VALUES
('CSE0001', N'Khoa học máy tính 01'),
('CSE0002', N'Khoa học máy tính 02'),
('CSE0003', N'Khoa học máy tính 03');

INSERT INTO dbo.SinhVien (MaSV, MaLop, HoTen, GioiTinh, NgaySinh, Diem, SoDienThoai, Email) VALUES
('SV000123', 'CSE0001', N'Nguyễn Văn An', N'Nam', '2006-08-15', 8.5, '0912345678', 'an.nv@vju.ac.vn'),
('SV000124', 'CSE0002', N'Trần Minh Anh', N'Nữ',  '2006-01-22', 9.0, '0987654321', 'anh.tm@vju.ac.vn'),
('SV000125', 'CSE0001', N'Lê Hoàng Bình', N'Nam', '2006-05-09', 7.4, '0355556677', 'binh.lh@vju.ac.vn'),
('SV000126', 'CSE0003', N'Đỗ Thị Hồng',   N'Nữ',  '2006-11-30', 8.1, '0777888999', 'hong.dt@vju.ac.vn');
GO
