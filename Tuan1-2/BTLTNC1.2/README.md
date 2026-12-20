# BTLTNC1.2 – Lớp SubjectStudent và ứng dụng Quản lý sinh viên

**Đề bài:** Xây dựng lớp `SubjectStudent` (điểm môn học của sinh viên) và chương trình quản lý sinh viên.

| File | Nội dung |
|---|---|
| `Student.java` | Lớp thực thể sinh viên (dùng lại từ BTLTNC1.1) |
| `SubjectStudent.java` | Lớp thực thể điểm môn: mã SV, mã môn, tên môn, tín chỉ, điểm GK/CK, điểm tổng kết (40% GK + 60% CK), xếp loại A–F |
| `StudentManager.java` | Thêm / tìm / xoá sinh viên, nhập điểm, tính GPA theo tín chỉ, sắp xếp theo GPA |
| `ConsoleInput.java` | Hàm nhập liệu an toàn (chuỗi, số nguyên, số thực) |
| `StudentMenu.java` | Các chức năng của menu: thêm SV, nhập điểm, xem bảng điểm, xếp hạng |
| `Main.java` | Vòng lặp menu console + dữ liệu mẫu |

**Chức năng:** thêm SV, hiển thị danh sách, tìm theo tên, xoá SV, nhập điểm môn, xem bảng điểm + GPA, xếp hạng theo GPA.

**Chạy:**
```
javac *.java
java Main
```
