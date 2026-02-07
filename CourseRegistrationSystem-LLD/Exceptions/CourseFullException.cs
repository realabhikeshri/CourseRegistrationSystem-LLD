using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Exceptions
{
    public class CourseFullException : Exception
    {
        public CourseFullException(string message) : base(message) { }
    }
}
