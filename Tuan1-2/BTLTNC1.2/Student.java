/**
 * BTLTNC1.2 - Lop thuc the Student (dung lai tu BTLTNC1.1)
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class Student {
    private String id;
    private String name;
    private int birthYear;
    private String gender;
    private String className;

    public Student() {
    }

    public Student(String id, String name, int birthYear, String gender, String className) {
        this.id = id;
        this.name = name;
        this.birthYear = birthYear;
        this.gender = gender;
        this.className = className;
    }

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public int getBirthYear() { return birthYear; }
    public void setBirthYear(int birthYear) { this.birthYear = birthYear; }

    public String getGender() { return gender; }
    public void setGender(String gender) { this.gender = gender; }

    public String getClassName() { return className; }
    public void setClassName(String className) { this.className = className; }

    @Override
    public String toString() {
        return String.format("%-10s | %-25s | %4d | %-4s | %-10s",
                id, name, birthYear, gender, className);
    }
}
