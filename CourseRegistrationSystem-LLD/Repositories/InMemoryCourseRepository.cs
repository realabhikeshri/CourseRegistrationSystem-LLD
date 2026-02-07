using CourseRegistrationSystem_LLD.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Repositories
{
    public class InMemoryCourseRepository : ICourseRepository
    {
        private readonly ConcurrentDictionary<Guid, Course> _courses = new();

        public void AddCourse(Course course)
        {
            _courses.TryAdd(course.Id, course);
        }

        public Course? GetCourse(Guid courseId)
        {
            _courses.TryGetValue(courseId, out var course);
            return course;
        }
    }
}
