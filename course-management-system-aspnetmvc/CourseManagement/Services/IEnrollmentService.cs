using System.Collections.Generic;
using CourseManagement.Models;

namespace CourseManagement.Services
{
    public interface IEnrollmentService
    {
        IEnumerable<Enrollment> GetAll();
        IEnumerable<Enrollment> GetByCourseId(int courseId);
        Enrollment? GetById(int id);
        Enrollment Create(Enrollment enrollment);
        bool Cancel(int id);
    }
}
