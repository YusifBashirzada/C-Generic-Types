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
        List<Student> _students = new List<Student>();
        public void Create(Student model)
        {
            _students.Add(model);
            Console.WriteLine($"{model.firstname} Student added succesfully!");
        }

        public void Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            Console.WriteLine($"{student.firstname} Student removed succesfully!");
            _students.Remove(student);
        }

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
    }
}
