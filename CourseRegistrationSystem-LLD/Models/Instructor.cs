using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Models
{
    public class Instructor
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; }

        public Instructor(string name)
        {
            Name = name;
        }
    }
}
