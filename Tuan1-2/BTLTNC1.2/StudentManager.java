import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/**
 * BTLTNC1.2 - Lop quan ly danh sach sinh vien va diem mon hoc
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class StudentManager {
    private final List<Student> students = new ArrayList<>();
    private final List<SubjectStudent> scores = new ArrayList<>();

    // ===== Quan ly sinh vien =====
    public boolean addStudent(Student s) {
        if (findStudent(s.getId()) != null) return false; // trung ma
        students.add(s);
        return true;
    }

    public Student findStudent(String id) {
        for (Student s : students) {
            if (s.getId().equalsIgnoreCase(id)) return s;
        }
        return null;
    }

    public List<Student> searchByName(String keyword) {
        List<Student> result = new ArrayList<>();
        for (Student s : students) {
            if (s.getName().toLowerCase().contains(keyword.toLowerCase())) result.add(s);
        }
        return result;
    }

    public boolean removeStudent(String id) {
        Student s = findStudent(id);
        if (s == null) return false;
        students.remove(s);
        scores.removeIf(sc -> sc.getStudentId().equalsIgnoreCase(id)); // xoa luon diem
        return true;
    }

    public List<Student> getStudents() {
        return students;
    }

    // ===== Quan ly diem mon hoc =====
    public boolean addScore(SubjectStudent sc) {
        if (findStudent(sc.getStudentId()) == null) return false; // SV khong ton tai
        for (SubjectStudent x : scores) {
            if (x.getStudentId().equalsIgnoreCase(sc.getStudentId())
                    && x.getSubjectCode().equalsIgnoreCase(sc.getSubjectCode())) {
                return false; // da co diem mon nay
            }
        }
        scores.add(sc);
        return true;
    }

    public List<SubjectStudent> getScoresOf(String studentId) {
        List<SubjectStudent> result = new ArrayList<>();
        for (SubjectStudent sc : scores) {
            if (sc.getStudentId().equalsIgnoreCase(studentId)) result.add(sc);
        }
        return result;
    }

    /** Diem trung binh tich luy (co trong so tin chi) */
    public double getGPA(String studentId) {
        int totalCredits = 0;
        double total = 0;
        for (SubjectStudent sc : getScoresOf(studentId)) {
            total += sc.getAverage() * sc.getCredits();
            totalCredits += sc.getCredits();
        }
        return totalCredits == 0 ? 0 : Math.round(total / totalCredits * 100) / 100.0;
    }

    /** Danh sach sinh vien sap xep theo GPA giam dan */
    public List<Student> sortByGPA() {
        List<Student> sorted = new ArrayList<>(students);
        sorted.sort(Comparator.comparingDouble((Student s) -> getGPA(s.getId())).reversed());
        return sorted;
    }
}
