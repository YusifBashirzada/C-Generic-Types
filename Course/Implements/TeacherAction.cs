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
        List<Teacher> Teachers = new List<Teacher>();
        public void Create(Teacher model)
        {
            Teachers.Add(model);
            Console.WriteLine($"{model.firstname} Teacher added succesfully!");
        }

        public void Delete(int id)
        {
            var teacher = Teachers.FirstOrDefault(t => t.id == id);
            Console.WriteLine($"{teacher.firstname} Teacher removed succesfully!");
            Teachers.Remove(teacher);
        }

        public List<Teacher> GetAll()
        {
            return Teachers;
        }

        public Teacher GetById(int id)
        {
            return Teachers.FirstOrDefault(t => t.id == id);
        }
    }
}
