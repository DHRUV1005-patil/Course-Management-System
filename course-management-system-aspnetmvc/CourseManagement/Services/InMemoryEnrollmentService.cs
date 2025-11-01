using System.Collections.Generic;
using System.Linq;
using CourseManagement.Models;

namespace CourseManagement.Services
{
    public class InMemoryEnrollmentService : IEnrollmentService
    {
        private readonly List<Enrollment> _enrollments = new();
        private int _nextId = 1;

        public IEnumerable<Enrollment> GetAll() => _enrollments;

        public IEnumerable<Enrollment> GetByCourseId(int courseId) => _enrollments.Where(e => e.CourseId == courseId);

        public Enrollment? GetById(int id) => _enrollments.FirstOrDefault(e => e.Id == id);

        public Enrollment Create(Enrollment enrollment)
        {
            enrollment.Id = _nextId++;
            _enrollments.Add(enrollment);
            return enrollment;
        }

        public bool Cancel(int id)
        {
            var e = _enrollments.FirstOrDefault(x => x.Id == id);
            if (e == null) return false;
            _enrollments.Remove(e);
            return true;
        }
    }
}
