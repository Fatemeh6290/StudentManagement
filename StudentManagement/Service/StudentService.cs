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

    public void UpdateStudent(int id)
    {
        Student? student = _students.FirstOrDefault(x => x.ID == id);
        if (student != null)
        {
            Console.WriteLine($"ID = {student.ID}, Name = {student.Name}, Age = {student.Age}, Gender = {student.Gender}");
            Console.WriteLine("What do you want to update?");
            Console.WriteLine("1 - Name");
            Console.WriteLine("2 - Age");
            Console.WriteLine("3 - Gender");
            Console.WriteLine("4 - Cancle");
            if (!int.TryParse(Console.ReadLine(), out int input))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            bool updated = false;
            switch (input)
            {
                case 1:
                    Console.WriteLine("Enter new name:");
                    string? newName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newName))
                        student.Name = newName;
                    updated = true;
                    break;
                case 2:
                    Console.WriteLine("Enter new age:");
                    if (int.TryParse(Console.ReadLine(), out int newAge))
                        student.Age = newAge;
                    updated = true;
                    break;
                case 3:
                    Console.WriteLine("Enter new gender:");
                    string? newGender = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newGender))
                        student.Gender = newGender;
                    updated = true;
                    break;
                case 4:
                    break;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
            if (updated)
                Console.WriteLine("update success");
        }
    }
}