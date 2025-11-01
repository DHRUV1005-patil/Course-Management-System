using System.Collections.Generic;
using CourseManagement.Models;

namespace CourseManagement.Services
{
    public interface ICourseService
    {
        IEnumerable<Course> GetAll();
        Course? GetById(int id);
        Course Create(Course course);
        bool Update(Course course);
        bool Delete(int id);
    }
}
