using StudentManagment.Model;

namespace StudentManagment.Service;

public class StudentService
{
    private List<Student> _students = new();

    public void AddStudent(string name, int age,string gender)
    {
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

    public void DeleteStudent(int id)
    {
        Student? student = _students.FirstOrDefault(x => x.ID == id);
        if (student != null)
        {
            _students.Remove(student);
            Console.WriteLine($"{student.ID} has been deleted");                
        }
        else
            Console.WriteLine($"{id} not found");
    }
    
    public List<Student> FindStudents(string name)
    {
        List<Student> students = new List<Student>();
        foreach (var item in _students)
        {
            if (item.Name == name)
                students.Add(item);
        }

        return students;
    }
}