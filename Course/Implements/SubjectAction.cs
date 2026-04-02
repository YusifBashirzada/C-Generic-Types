using Course.Interface;
using Course.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Implements
{
    public class SubjectAction : IAction<Subject>
    {
        List<Subject> _subjects = new List<Subject>();
        public void Create(Subject model)
        {
            _subjects.Add(model);
            Console.WriteLine($"{model.name} subject added succesfully!");
        }

        public void Delete(int id)
        {
            var subject = _subjects.FirstOrDefault(s => s.Id == id);
            Console.WriteLine($"{subject.name} removed succesfully!");
            _subjects.Remove(subject);
        }

        public List<Subject> GetAll()
        {
            return _subjects;
        }

        public Subject GetById(int id)
        {
            return _subjects.FirstOrDefault(s => s.Id == id);
        }
    }
}
