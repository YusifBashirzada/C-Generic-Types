using Course.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Interface
{
    public interface IAction<T> where T: class
    {
        void Create(T model);
        List<T> GetAll();
        T GetById(int id);
        void Delete(int id);
        void Create(Teacher teacher1);
    }
}
