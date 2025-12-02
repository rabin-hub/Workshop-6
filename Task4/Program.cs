using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        NumberService numberService = new NumberService();
        var squared = numberService.GetSquaredNumbers(numbers);
        Console.WriteLine("Squared Numbers:");
        numberService.PrintNumbers(squared);

        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Guide", Price = 800 },
            new Book { Title = "Advanced Programming", Price = 1500 },
            new Book { Title = "Data Structures", Price = 1200 },
            new Book { Title = "Novel", Price = 500 }
        };
        BookService bookService = new BookService();
        var premium = bookService.GetPremiumBooks(books);
        Console.WriteLine("\nPremium Books:");
        bookService.PrintBooks(premium);

        List<Student> students = new List<Student>
        {
            new Student { Name = "Rabin" },
            new Student { Name = "Aayush" },
            new Student { Name = "Bibek" },
            new Student { Name = "Kritika" },
            new Student { Name = "Saurav" },
            new Student { Name = "Pramish" },
            new Student { Name = "Supriya" },
            new Student { Name = "Nikita" },
            new Student { Name = "Manish" },
            new Student { Name = "Anish" }
        };
        StudentService studentService = new StudentService();
        var sorted = studentService.GetStudentsSorted(students);
        Console.WriteLine("\nStudents Sorted Alphabetically:");
        studentService.PrintStudents(sorted);
    }
}
