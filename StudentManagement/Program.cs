using StudentManagment.Model;
using StudentManagment.Service;
using StudentManagment.UI;

var studentService = new StudentService();
var menu = new StudentMenu(studentService);
menu.ShowMenu();



