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
                Id = 1,
                firstname = "Yusif"
            };

            Student student1 = new Student()
            {
                Id = 2,
                firstname = "Huseyin"
            };

            action.Create(student);
            action.Create(student1);
            action.Delete(2);

            Console.WriteLine("_________________________________");
            Console.WriteLine();

            IAction<Teacher> action1 = new TeacherAction();
            Teacher teacher = new Teacher()
            {
                Id = 1,
                firstname = "Amin"
            };

            Teacher teacher1 = new Teacher()
            {
                Id = 2,
                firstname = "Vahid"
            };

            action1.Create(teacher);
            action1.Create(teacher1);
            action1.Delete(2);

            Console.WriteLine("_________________________________");
            Console.WriteLine();

            IAction<Subject> action2 = new SubjectAction();
            Subject subject = new Subject()
            {
                Id = 1,
                name = "Math"
            };

            Subject subject1 = new Subject()
            {
                Id = 2,
                name = "Physics"
            };

            action2.Create(subject);
            action2.Create(subject1);
            action2.Delete(1);

            Console.WriteLine("_________________________________");
            Console.WriteLine();

            IAction<Group> action3 = new GroupAction();
            Group group = new Group()
            {
                Id = 1,
                name = "Apa103"
            };

            Group group1 = new Group()
            {
                Id = 2,
                name = "Apa101"
            };

            action3.Create(group);
            action3.Create(group1);
            action3.Delete(2);
        }
    }
}
