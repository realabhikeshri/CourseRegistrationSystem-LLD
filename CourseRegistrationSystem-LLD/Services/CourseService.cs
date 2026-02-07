using CourseRegistrationSystem_LLD.Models;
using CourseRegistrationSystem_LLD.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Services
{

    public class CourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public Course CreateCourse(string title, int capacity)
        {
            var course = new Course(title, capacity);
            _courseRepository.AddCourse(course);
            return course;
        }
    }
}
