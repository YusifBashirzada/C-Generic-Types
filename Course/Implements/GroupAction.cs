using Course.Interface;
using Course.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Implements
{
    public class GroupAction : IAction<Group>
    {
        List<Group> _groups = new List<Group>();
        public void Create(Group model)
        {
            _groups.Add(model);
            Console.WriteLine($"{model.name} Group added succesfully!");
        }

        public void Delete(int id)
        {
            var group = _groups.FirstOrDefault(g => g.Id == id);
            Console.WriteLine($"{group.name} Group removed succesfully!");
            _groups.Remove(group);
        }

        public List<Group> GetAll()
        {
            return _groups;
        }

        public Group GetById(int id)
        {
            return _groups.FirstOrDefault(g => g.Id == id);
        }
    }
}
