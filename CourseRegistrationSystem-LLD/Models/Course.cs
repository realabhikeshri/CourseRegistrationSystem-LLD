using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Models
{
    public class Course
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Title { get; }
        public int Capacity { get; }

        private readonly ConcurrentDictionary<Guid, Student> _enrolledStudents = new();
        private readonly Queue<Student> _waitlist = new();

        private readonly object _lock = new();

        public Course(string title, int capacity)
        {
            Title = title;
            Capacity = capacity;
        }

        public ICollection<Student> EnrolledStudents => _enrolledStudents.Values;

        public bool TryEnroll(Student student)
        {
            lock (_lock)
            {
                if (_enrolledStudents.ContainsKey(student.Id))
                    return true;

                if (_enrolledStudents.Count < Capacity)
                {
                    _enrolledStudents.TryAdd(student.Id, student);
                    return true;
                }

                _waitlist.Enqueue(student);
                return false;
            }
        }

        public void Drop(Student student)
        {
            lock (_lock)
            {
                _enrolledStudents.TryRemove(student.Id, out _);

                if (_waitlist.Count > 0)
                {
                    var next = _waitlist.Dequeue();
                    _enrolledStudents.TryAdd(next.Id, next);
                }
            }
        }
    }
}
