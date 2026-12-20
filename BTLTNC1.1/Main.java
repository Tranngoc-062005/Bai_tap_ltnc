/**
 * BTLTNC1.1 - Chuong trinh kiem tra lop Student
 */
public class Main {
    public static void main(String[] args) {
        Student s1 = new Student("23110205", "Tran Hong Ngoc", 2005, "Nu", "23110CL1");
        Student s2 = new Student();
        s2.setId("23110001");
        s2.setName("Nguyen Van An");
        s2.setBirthYear(2005);
        s2.setGender("Nam");
        s2.setClassName("23110CL1");

        System.out.println("===== DANH SACH SINH VIEN =====");
        System.out.println(s1);
        System.out.println(s2);
    }
}
