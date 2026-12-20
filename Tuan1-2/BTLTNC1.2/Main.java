/**
 * BTLTNC1.2 - Ung dung Quan ly sinh vien (menu console)
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class Main {
    private static final StudentManager manager = new StudentManager();
    private static final StudentMenu menu = new StudentMenu(manager);

    public static void main(String[] args) {
        seedData();
        int choice;
        do {
            System.out.println("\n========== QUAN LY SINH VIEN ==========");
            System.out.println("1. Them sinh vien");
            System.out.println("2. Hien thi danh sach sinh vien");
            System.out.println("3. Tim sinh vien theo ten");
            System.out.println("4. Xoa sinh vien");
            System.out.println("5. Nhap diem mon hoc cho sinh vien");
            System.out.println("6. Xem bang diem cua sinh vien");
            System.out.println("7. Sap xep sinh vien theo GPA");
            System.out.println("0. Thoat");
            choice = ConsoleInput.readInt("Chon: ");
            switch (choice) {
                case 1 -> menu.addStudent();
                case 2 -> menu.printStudents(manager.getStudents());
                case 3 -> menu.printStudents(manager.searchByName(ConsoleInput.readLine("Nhap ten can tim: ")));
                case 4 -> System.out.println(manager.removeStudent(ConsoleInput.readLine("Nhap ma SV can xoa: "))
                        ? "Da xoa." : "Khong tim thay sinh vien.");
                case 5 -> menu.addScore();
                case 6 -> menu.showScores();
                case 7 -> menu.showRanking();
                case 0 -> System.out.println("Tam biet!");
                default -> System.out.println("Lua chon khong hop le.");
            }
        } while (choice != 0);
    }

    /** Du lieu mau de chay thu */
    private static void seedData() {
        manager.addStudent(new Student("23110205", "Tran Hong Ngoc", 2005, "Nu", "23110CL1"));
        manager.addStudent(new Student("23110001", "Nguyen Van An", 2005, "Nam", "23110CL1"));
        manager.addScore(new SubjectStudent("23110205", "LTNC", "Lap trinh nang cao", 3, 8.5, 9.0));
        manager.addScore(new SubjectStudent("23110205", "CTDL", "Cau truc du lieu", 4, 8.0, 8.5));
        manager.addScore(new SubjectStudent("23110001", "LTNC", "Lap trinh nang cao", 3, 7.0, 6.5));
    }
}
