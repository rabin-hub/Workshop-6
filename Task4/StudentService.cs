using System;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public string Name { get; set; }
}

public class StudentService
{
    public List<Student> GetStudentsSorted(List<Student> students)
        => students.OrderBy(s => s.Name).ToList();

    public void PrintStudents(List<Student> students)
    {
        foreach (var s in students)
            Console.WriteLine(s.Name);
    }
}
