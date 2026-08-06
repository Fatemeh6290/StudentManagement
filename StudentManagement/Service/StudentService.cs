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

    public bool DeleteStudent(int id)
    {
        Student? student = _students.FirstOrDefault(x => x.ID == id);
        if (student == null)
            return false;
        
        _students.Remove(student);
        return true;
    }
    
    public List<Student> SearchStudent(string name)
    {
        return _students.Where(x => x.Name == name).ToList();
    }

    public Student? GetStudentById(int id)
    {
        return _students.FirstOrDefault(x => x.ID == id);
    }

    public void UpdateName(Student student, string name)
    {
        student.Name = name;
    }
    
    public void UpdateAge(Student student, int age)
    {
        student.Age = age;
    }
    
    public void UpdateGender(Student student, string gender)
    {
        student.Gender = gender;
    }

    public List<Student> GetStudents()
    {
        return _students;
    }
}