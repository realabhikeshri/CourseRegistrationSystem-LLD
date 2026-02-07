using CourseRegistrationSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Repositories
{
    public interface ICourseRepository
    {
        void AddCourse(Course course);
        Course? GetCourse(Guid courseId);
    }
}
