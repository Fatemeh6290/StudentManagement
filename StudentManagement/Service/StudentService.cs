using StudentManagment.Model;

namespace StudentManagment.Service;

public class StudentService
{
    private List<Student> _students = new();

    public void AddStudent(string name, int age,string gender)
    {
        int index = 0;
        Student student = new Student()
        {
            ID = _students.Count + 1,
            Name = name,
            Age = age,
            Gender = gender
        };
        _students.Add(student);
    }

    public void ShowStudent()
    {
        foreach (var item in _students)
        {
            Console.WriteLine($"ID: {item.ID}");
            Console.WriteLine($"Name: {item.Name}");
            Console.WriteLine($"Gender: {item.Gender}");
            Console.WriteLine($"Age: {item.Age}");
            Console.WriteLine();
        }
    }
}