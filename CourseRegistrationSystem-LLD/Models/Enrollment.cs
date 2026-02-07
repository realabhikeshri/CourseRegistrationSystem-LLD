using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseRegistrationSystem_LLD.Models
{
    public enum EnrollmentStatus
    {
        Enrolled,
        Waitlisted,
        Dropped,
        Completed
    }

    public class Enrollment
    {
        public Guid Id { get; } = Guid.NewGuid();

        public Guid StudentId { get; }
        public Guid CourseId { get; }

        public EnrollmentStatus Status { get; private set; }

        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; private set; }

        public Enrollment(Guid studentId, Guid courseId, EnrollmentStatus status)
        {
            StudentId = studentId;
            CourseId = courseId;
            Status = status;
        }

        public void UpdateStatus(EnrollmentStatus newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
