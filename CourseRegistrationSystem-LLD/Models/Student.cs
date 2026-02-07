using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Models
{
    public class Student
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; }

        public Student(string name)
        {
            Name = name;
        }
    }
}
