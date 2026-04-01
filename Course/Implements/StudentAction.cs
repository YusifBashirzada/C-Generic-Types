using Course.Interface;
using Course.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Implements
{
    public class StudentAction : IAction<Student>
    {
        List<Student> Students = new List<Student>();
        public void Create(Student model)
        {
            Students.Add(model);
            Console.WriteLine($"{model.firstname} Student added succesfully!");
        }

        public void Delete(int id)
        {
            var student = Students.FirstOrDefault(s => s.id == id);
            Console.WriteLine($"{student.firstname} Student removed succesfully!");
            Students.Remove(student);
        }

        public List<Student> GetAll()
        {
            return Students;
        }

        public Student GetById(int id)
        {
            return Students.FirstOrDefault(s => s.id == id);
        }
    }
}
