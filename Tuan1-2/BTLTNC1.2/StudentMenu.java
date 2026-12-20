import java.util.List;

/**
 * BTLTNC1.2 - Cac chuc nang cua menu (nhap / hien thi)
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class StudentMenu {
    private final StudentManager manager;

    public StudentMenu(StudentManager manager) {
        this.manager = manager;
    }

    public void addStudent() {
        String id = ConsoleInput.readLine("Ma SV: ");
        String name = ConsoleInput.readLine("Ho ten: ");
        int year = ConsoleInput.readInt("Nam sinh: ");
        String gender = ConsoleInput.readLine("Gioi tinh: ");
        String cls = ConsoleInput.readLine("Lop: ");
        boolean ok = manager.addStudent(new Student(id, name, year, gender, cls));
        System.out.println(ok ? "Them thanh cong." : "Ma SV da ton tai!");
    }

    public void addScore() {
        String id = ConsoleInput.readLine("Ma SV: ");
        if (manager.findStudent(id) == null) {
            System.out.println("Khong tim thay sinh vien.");
            return;
        }
        String code = ConsoleInput.readLine("Ma mon: ");
        String subject = ConsoleInput.readLine("Ten mon: ");
        int credits = ConsoleInput.readInt("So tin chi: ");
        try {
            double mid = ConsoleInput.readDouble("Diem giua ky: ");
            double fin = ConsoleInput.readDouble("Diem cuoi ky: ");
            boolean ok = manager.addScore(new SubjectStudent(id, code, subject, credits, mid, fin));
            System.out.println(ok ? "Nhap diem thanh cong." : "Sinh vien da co diem mon nay!");
        } catch (IllegalArgumentException e) {
            System.out.println("Loi: " + e.getMessage());
        }
    }

    public void showScores() {
        String id = ConsoleInput.readLine("Ma SV: ");
        Student s = manager.findStudent(id);
        if (s == null) {
            System.out.println("Khong tim thay sinh vien.");
            return;
        }
        System.out.println("Sinh vien: " + s.getName());
        List<SubjectStudent> list = manager.getScoresOf(id);
        if (list.isEmpty()) System.out.println("(Chua co diem)");
        for (SubjectStudent x : list) System.out.println(x);
        System.out.println("GPA: " + manager.getGPA(id));
    }

    public void showRanking() {
        System.out.println("===== XEP HANG THEO GPA =====");
        int i = 1;
        for (Student s : manager.sortByGPA()) {
            System.out.printf("%2d. %s | GPA: %.2f%n", i++, s, manager.getGPA(s.getId()));
        }
    }

    public void printStudents(List<Student> list) {
        if (list.isEmpty()) {
            System.out.println("(Danh sach trong)");
            return;
        }
        System.out.printf("%-10s | %-25s | %4s | %-4s | %-10s%n", "Ma SV", "Ho ten", "NS", "GT", "Lop");
        for (Student s : list) System.out.println(s);
    }
}
