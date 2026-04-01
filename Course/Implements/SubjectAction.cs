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
        public void Create(Subject model)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Subject> GetAll()
        {
            throw new NotImplementedException();
        }

        public Subject GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
