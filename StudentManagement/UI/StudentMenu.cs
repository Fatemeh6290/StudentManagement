using StudentManagment.Model;
using StudentManagment.Service;

namespace StudentManagment.UI;

public class StudentMenu
{
    private readonly StudentService _studentService;

    public StudentMenu(StudentService studentService)
    {
        _studentService = studentService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("================");
            Console.WriteLine("1-Add Student");
            Console.WriteLine("2-Show Student");
            Console.WriteLine("3-Delete Student");
            Console.WriteLine("4-Search Student");
            Console.WriteLine("5-Update Student");
            Console.WriteLine("6-Exit");
            Console.WriteLine("===============");
            if (!int.TryParse(Console.ReadLine(), out int read))
            {
                Console.WriteLine("invalid input");
                continue;
            }
            switch (read)
            {
                case 1:
                    AddStudent();
                    break;
                case 2:
                    ShowStudent();
                    break;
                case 3:
                    DeleteStudent();
                    break;
                case 4:
                    SearchStudent();
                    break;
                case 5:
                    UpdateStudent();
                    break;
                case 6:
                    return;
            }
        }
    }

    public void AddStudent()
    {
        Console.WriteLine("Enter name:");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("invalid name");
            return;
        }
        Console.WriteLine("Enter age:");
        if (!int.TryParse(Console.ReadLine(), out int age))
        {
            Console.WriteLine("Invalid Alter");
            return;
        }
        Console.WriteLine("Enter gender:");
        var gender = Convert.ToString(Console.ReadLine());
        _studentService.AddStudent(name, age, gender);
    }

    public void ShowStudent()
    {
        _studentService.ShowStudent();
    }
    public void DeleteStudent()
    {
        Console.WriteLine("Delete by ID:");
        if (!int.TryParse(Console.ReadLine(), out int idRemove))
        {
            Console.WriteLine("invalid ID");
            return;
        }
        bool deleted = _studentService.DeleteStudent(idRemove);
        if(deleted)
            Console.WriteLine("The student was deleted successfully");
        else
            Console.WriteLine("The student does not exist");
    }
    public void UpdateStudent()
    {
        Console.WriteLine("Enter ID:");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID");
            return;
        }
        Student? student = _studentService.GetStudentById(id);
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
                        _studentService.UpdateName(student, newName);
                    updated = true;
                    break;
                case 2:
                    Console.WriteLine("Enter new age:");
                    if (int.TryParse(Console.ReadLine(), out int newAge))
                        _studentService.UpdateAge(student, newAge);
                    updated = true;
                    break;
                case 3:
                    Console.WriteLine("Enter new gender:");
                    string? newGender = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(newGender))
                        _studentService.UpdateGender(student, newGender);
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

    public void SearchStudent()
    {
        Console.WriteLine("Search by name:");
        var search = Console.ReadLine();
        if (search != null)
        {
            var students = _studentService.SearchStudent(search);
            foreach (var item in students)
            {
                Console.WriteLine($"Name: {item.Name}");
                Console.WriteLine($"Age: {item.Age}");
                Console.WriteLine($"Gender: {item.Gender}");
                Console.WriteLine("----------------");                
            }

            if (students.Count == 0)
                Console.WriteLine("No students found");
        }
    }
}