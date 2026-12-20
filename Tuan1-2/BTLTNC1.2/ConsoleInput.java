import java.util.Scanner;

/**
 * BTLTNC1.2 - Ham nhap lieu an toan tu ban phim
 * Tac gia: Tran Hong Ngoc - 23110205
 */
public class ConsoleInput {
    private static final Scanner sc = new Scanner(System.in);

    public static String readLine(String msg) {
        System.out.print(msg);
        return sc.nextLine().trim();
    }

    public static int readInt(String msg) {
        while (true) {
            try {
                return Integer.parseInt(readLine(msg));
            } catch (NumberFormatException e) {
                System.out.println("Vui long nhap so nguyen.");
            }
        }
    }

    public static double readDouble(String msg) {
        while (true) {
            try {
                return Double.parseDouble(readLine(msg));
            } catch (NumberFormatException e) {
                System.out.println("Vui long nhap so.");
            }
        }
    }
}
