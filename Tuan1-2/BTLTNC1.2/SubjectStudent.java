/**
 * BTLTNC1.2 - Lop thuc the SubjectStudent (Diem mon hoc cua sinh vien)
 * Moi doi tuong la ket qua cua 1 sinh vien o 1 mon hoc.
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class SubjectStudent {
    private String studentId;   // Ma sinh vien (lien ket voi Student)
    private String subjectCode; // Ma mon hoc
    private String subjectName; // Ten mon hoc
    private int credits;        // So tin chi
    private double midScore;    // Diem giua ky
    private double finalScore;  // Diem cuoi ky

    public SubjectStudent() {
    }

    public SubjectStudent(String studentId, String subjectCode, String subjectName,
                          int credits, double midScore, double finalScore) {
        this.studentId = studentId;
        this.subjectCode = subjectCode;
        this.subjectName = subjectName;
        this.credits = credits;
        setMidScore(midScore);
        setFinalScore(finalScore);
    }

    /** Diem tong ket mon = 40% giua ky + 60% cuoi ky */
    public double getAverage() {
        return Math.round((midScore * 0.4 + finalScore * 0.6) * 100) / 100.0;
    }

    /** Xep loai theo diem tong ket */
    public String getRank() {
        double avg = getAverage();
        if (avg >= 8.5) return "A";
        if (avg >= 7.0) return "B";
        if (avg >= 5.5) return "C";
        if (avg >= 4.0) return "D";
        return "F";
    }

    private static void checkScore(double score) {
        if (score < 0 || score > 10) {
            throw new IllegalArgumentException("Diem phai nam trong khoang 0 - 10");
        }
    }

    // ===== Getter / Setter =====
    public String getStudentId() { return studentId; }
    public void setStudentId(String studentId) { this.studentId = studentId; }

    public String getSubjectCode() { return subjectCode; }
    public void setSubjectCode(String subjectCode) { this.subjectCode = subjectCode; }

    public String getSubjectName() { return subjectName; }
    public void setSubjectName(String subjectName) { this.subjectName = subjectName; }

    public int getCredits() { return credits; }
    public void setCredits(int credits) { this.credits = credits; }

    public double getMidScore() { return midScore; }
    public void setMidScore(double midScore) { checkScore(midScore); this.midScore = midScore; }

    public double getFinalScore() { return finalScore; }
    public void setFinalScore(double finalScore) { checkScore(finalScore); this.finalScore = finalScore; }

    @Override
    public String toString() {
        return String.format("%-10s | %-8s | %-25s | %2d TC | GK: %5.2f | CK: %5.2f | TK: %5.2f | %s",
                studentId, subjectCode, subjectName, credits,
                midScore, finalScore, getAverage(), getRank());
    }
}
