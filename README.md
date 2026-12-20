# Bai_tap_ltnc

Bài tập hằng tuần lập trình nâng cao của Trần Hồng Ngọc 23110205

Mỗi bài nằm trong một thư mục riêng, đặt tên theo mã bài `BTLTNC1.<số bài>`.

## Danh sách bài tập

| Mã bài | Nội dung | Ngôn ngữ | Thư mục |
|---|---|---|---|
| BTLTNC1.1 | Lớp thực thể `Student` | Java | [BTLTNC1.1](BTLTNC1.1) |
| BTLTNC1.2 | Windows Forms quản lý sinh viên theo lớp (SchoolClass 1 — n Student) | C# | [BTLTNC1.2](BTLTNC1.2) |
| BTLTNC1.3 | Quản lý sinh viên theo mô hình 3 lớp Entity – DAL – BUL | C# | [BTLTNC1.3](BTLTNC1.3) |
| BTLTNC1.4 | Tách layer: ComboBox lớp, tra mã sinh viên, ErrorProvider | C# | [BTLTNC1.4](BTLTNC1.4) |
| BTLTNC1.5 | ADO.NET + SQL Server, xử lý ngoại lệ giữa các tầng | C# | [BTLTNC1.5](BTLTNC1.5) |
| BTLTNC1.6 | Tầng DataAccess thư viện bằng Entity Framework Core Code First (QLTVDBContext) | C# | [BTLTNC1.6](BTLTNC1.6) |
| BTLTNC1.7 | Ứng dụng quản lý thư viện ĐH Việt Nhật: 3 lớp, EF Core, Dependency Injection | C# | [BTLTNC1.7](BTLTNC1.7) |

## Cách chạy
- **Bài Java:** mở thư mục của bài, chạy `javac *.java` rồi `java Main`.
- **Bài C#:** mở file `.csproj` (hoặc `.sln`) bằng Visual Studio 2022 rồi nhấn F5 (cần .NET 8).
  - BTLTNC1.5: chạy file `Database/QLSV.sql` trên SQL Server trước.
  - BTLTNC1.6, BTLTNC1.7: chạy migration EF Core trước, lệnh có trong README của từng bài.
