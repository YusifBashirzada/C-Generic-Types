using Course.Interface;
using Course.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Course.Implements
{
    public class TeacherAction : IAction<Teacher>
    {
        List<Teacher> _teachers = new List<Teacher>();
        public void Create(Teacher model)
        {
            _teachers.Add(model);
            Console.WriteLine($"{model.firstname} Teacher added succesfully!");
        }

        public void Delete(int id)
        {
            var teacher = _teachers.FirstOrDefault(t => t.Id == id);
            Console.WriteLine($"{teacher.firstname} Teacher removed succesfully!");
            _teachers.Remove(teacher);
        }

        public List<Teacher> GetAll()
        {
            return _teachers;
        }

        public Teacher GetById(int id)
        {
            return _teachers.FirstOrDefault(t => t.Id == id);
        }
    }
}
