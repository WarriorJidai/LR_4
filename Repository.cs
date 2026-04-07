using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR_3
{
    using System.Collections.Generic;
    using System.Linq;

    public class Repository
    {
        private List<Student> students = new List<Student>();

        public void Add(Student s) => students.Add(s);

        public void Remove(Student s) => students.Remove(s);

        public Student GetById(int id) =>
            students.FirstOrDefault(x => x.Id == id);

        public List<Student> GetAll() => students;
    }

}
