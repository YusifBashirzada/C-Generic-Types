using Course.Implements;
using Course.Interface;
using Course.Models;

namespace Course
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAction<Student> action = new StudentAction();
            Student student = new Student()
            {
                id = 1,
                firstname = "Yusif"
            };

            Student student1 = new Student()
            {
                id = 2,
                firstname = "Huseyin"
            };

            action.Create(student);
            action.Create(student1);
            action.Delete(2);

            IAction<Teacher> action1 = new TeacherAction();
            Teacher teacher = new Teacher()
            {
                id = 1,
                firstname = "Amin"
            };

            Teacher teacher1 = new Teacher()
            {
                id = 2,
                firstname = "Vahid"
            };

            action.Create(teacher);
            action.Create(teacher1);
            action.Delete(2);
        }
    }
}
