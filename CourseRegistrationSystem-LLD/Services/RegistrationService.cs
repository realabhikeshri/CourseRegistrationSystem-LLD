using CourseRegistrationSystem_LLD.Exceptions;
using CourseRegistrationSystem_LLD.Models;
using CourseRegistrationSystem_LLD.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Services
{
    public class RegistrationService
    {
        private readonly ICourseRepository _courseRepository;

        public RegistrationService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public void Register(Student student, Guid courseId)
        {
            var course = _courseRepository.GetCourse(courseId)
                         ?? throw new ArgumentException("Course not found");

            var enrolled = course.TryEnroll(student);

            if (!enrolled)
                throw new CourseFullException("Course is full. Student added to waitlist.");
        }

        public void Drop(Student student, Guid courseId)
        {
            var course = _courseRepository.GetCourse(courseId)
                         ?? throw new ArgumentException("Course not found");

            course.Drop(student);
        }
    }
}
