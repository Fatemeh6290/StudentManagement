using StudentManagment.Model;
using StudentManagment.Service;

var studentService = new StudentService();
while (true)
{
    Console.WriteLine("================");
    Console.WriteLine("1-Add Student");
    Console.WriteLine("2-Show Student");
    Console.WriteLine("3-Delete Student");
    Console.WriteLine("4-Search Student");
    Console.WriteLine("5-Search Student");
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
            Console.WriteLine("Enter name:");
            var name = Convert.ToString(Console.ReadLine());
            Console.WriteLine("Enter age:");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid Alter");
                continue;
            }
            Console.WriteLine("Enter gender:");
            var gender = Convert.ToString(Console.ReadLine());
            studentService.AddStudent(name, age, gender);
            break;
        case 2:
            Console.WriteLine("The Student name is:");
            studentService.ShowStudent();
            break;
        case 3:
            Console.WriteLine("Delete bei ID:");
            var remove = Convert.ToInt32(Console.ReadLine());
            studentService.DeleteStudent(remove);
            if(remove != 0)
                Console.WriteLine("The student was deleted successfully");
            break;
        case 4:
            Console.WriteLine("Search bei name:");
            var search = Console.ReadLine();
                if (search != null)
                {
                    var student = studentService.FindStudents(search);
                    foreach (var item in student)
                    {
                        Console.WriteLine($"Name: {item.Name}");
                        Console.WriteLine($"Age: {item.Age}");
                        Console.WriteLine($"Gender: {item.Gender}");
                        Console.WriteLine("----------------");                
                    }
                }
                break;
        case 5:
            Console.WriteLine("Enter ID:");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID");
                continue;
            }
            studentService.UpdateStudent(id);
            break;
        case 6:
            return;
    }
}


