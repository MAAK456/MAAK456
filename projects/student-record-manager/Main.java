import java.io.*;
import java.nio.file.*;
import java.util.*;

/** Console student record manager with CSV persistence. */
public class Main {
    private static final Path DATA = Paths.get("students.csv");
    private static final Map<String, Student> students = new LinkedHashMap<>();

    static class Student {
        final String id;
        final String name;
        final double marks;

        Student(String id, String name, double marks) {
            this.id = id;
            this.name = name;
            this.marks = marks;
        }
    }

    private static void load() {
        if (!Files.exists(DATA)) return;
        try {
            for (String line : Files.readAllLines(DATA)) {
                String[] p = line.split(",", 3);
                if (p.length == 3) {
                    students.put(p[0], new Student(p[0], p[1],
                            Double.parseDouble(p[2])));
                }
            }
        } catch (IOException | NumberFormatException ex) {
            System.out.println("Could not read the student file: " + ex.getMessage());
        }
    }

    private static void save() {
        List<String> lines = new ArrayList<>();
        for (Student s : students.values()) {
            String safeName = s.name.replace(",", " ");
            lines.add(s.id + "," + safeName + "," + s.marks);
        }
        try {
            Files.write(DATA, lines);
        } catch (IOException ex) {
            System.out.println("Could not save records: " + ex.getMessage());
        }
    }

    private static void add(Scanner in) {
        System.out.print("Student ID: ");
        String id = in.nextLine().trim();
        if (id.isEmpty() || students.containsKey(id)) {
            System.out.println("ID is empty or already exists.");
            return;
        }
        System.out.print("Student name: ");
        String name = in.nextLine().trim();
        if (name.isEmpty()) {
            System.out.println("Name cannot be empty.");
            return;
        }
        System.out.print("Marks (0-100): ");
        try {
            double marks = Double.parseDouble(in.nextLine().trim());
            if (marks < 0 || marks > 100) {
                System.out.println("Marks must be between 0 and 100.");
                return;
            }
            students.put(id, new Student(id, name, marks));
            save();
            System.out.println("Student saved.");
        } catch (NumberFormatException ex) {
            System.out.println("Please enter a valid number.");
        }
    }

    private static void list() {
        if (students.isEmpty()) {
            System.out.println("No student records yet.");
            return;
        }
        System.out.printf("%-12s %-28s %8s%n", "ID", "NAME", "MARKS");
        for (Student s : students.values()) {
            System.out.printf("%-12s %-28s %8.2f%n", s.id, s.name, s.marks);
        }
    }

    private static void search(Scanner in) {
        System.out.print("Enter student ID: ");
        Student s = students.get(in.nextLine().trim());
        if (s == null) System.out.println("Student not found.");
        else System.out.printf("%s | %s | %.2f marks%n", s.id, s.name, s.marks);
    }

    private static void average() {
        if (students.isEmpty()) {
            System.out.println("No records to calculate.");
            return;
        }
        double sum = students.values().stream().mapToDouble(s -> s.marks).sum();
        System.out.printf("Class average: %.2f%n", sum / students.size());
    }

    public static void main(String[] args) {
        load();
        try (Scanner in = new Scanner(System.in)) {
            while (true) {
                System.out.println("\n=== STUDENT RECORD MANAGER ===");
                System.out.println("1. Add student\n2. List students\n3. Search by ID");
                System.out.println("4. Class average\n5. Exit");
                System.out.print("Choose: ");
                switch (in.nextLine().trim()) {
                    case "1": add(in); break;
                    case "2": list(); break;
                    case "3": search(in); break;
                    case "4": average(); break;
                    case "5": System.out.println("Goodbye!"); return;
                    default: System.out.println("Choose a number from 1 to 5.");
                }
            }
        }
    }
}
