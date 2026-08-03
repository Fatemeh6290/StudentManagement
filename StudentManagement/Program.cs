using StudentManagment.Model;
using StudentManagment.Service;

var studentService = new StudentService();
while (true)
{
    Console.WriteLine("================");
    Console.WriteLine("1-Add Student");
    Console.WriteLine("2-View Student");
    Console.WriteLine("3-Exit");
    Console.WriteLine("=============");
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
            return;
    }
}


