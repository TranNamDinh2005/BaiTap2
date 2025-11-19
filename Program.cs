using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public void Display()
    {
        Console.WriteLine("Id: {0} | Ten: {1} | Tuoi: {2}", Id, Name, Age);
    }
}

public class Program
{
    public static void DisplayStudents(List<Student> students, string title)
    {
        Console.WriteLine();
        Console.WriteLine("--- {0} ---", title);
        if (students == null || students.Count == 0)
        {
            Console.WriteLine("Khong tim thay hoc sinh nao");
            return;
        }
        foreach (Student s in students)
        {
            s.Display();
        }
    }

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Chi su dung 5 sinh vien theo yeu cau
        List<Student> studentList = new List<Student>()
        {
            new Student(101, "An", 16),
            new Student(102, "Binh", 18),
            new Student(103, "Cuong", 15),
            new Student(104, "Dat", 17),
            new Student(105, "Anh", 16)
        };

        Console.WriteLine(" KET QUA TRUY VAN LINQ TREN 5 SV ");

        // a. In danh sach toan bo hoc sinh
        DisplayStudents(studentList, "a. Danh sach toan bo hoc sinh");

        // b. Tim va in ra danh sach cac hoc sinh co tuoi tu 15 den 18
        var studentsAge15to18 = studentList
            .Where(s => s.Age >= 15 && s.Age <= 18)
            .ToList();
        DisplayStudents(studentsAge15to18, "b. Hoc sinh co tuoi tu 15 den 18");

        // c. Tim va in ra hoc sinh co ten bat dau bang chu "A"
        var studentsNameA = studentList
            .Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
            .ToList();
        DisplayStudents(studentsNameA, "c. Hoc sinh co ten bat dau bang chu 'A'");

        // d. Tinh tong tuoi cua tat ca hoc sinh trong danh sach
        Console.WriteLine();
        Console.WriteLine("--- d. Tinh tong tuoi cua tat ca hoc sinh ---");
        int totalAge = studentList.Sum(s => s.Age);
        Console.WriteLine("Tong tuoi cua tat ca hoc sinh la: {0}", totalAge);

        // e. Tim va in ra hoc sinh co tuoi lon nhat
        Console.WriteLine();
        Console.WriteLine("--- e. Hoc sinh co tuoi lon nhat ---");
        int maxAge = studentList.Max(s => s.Age);
        var oldestStudents = studentList
            .Where(s => s.Age == maxAge)
            .ToList();
        Console.WriteLine("Tuoi lon nhat la: {0}", maxAge);
        DisplayStudents(oldestStudents, "Ket qua tim kiem");

        // f. Sap xep danh sach hoc sinh theo tuoi tang dan
        var sortedByAge = studentList
            .OrderBy(s => s.Age)
            .ToList();
        DisplayStudents(sortedByAge, "f. Danh sach hoc sinh sap xep theo tuoi tang dan");
    }
}