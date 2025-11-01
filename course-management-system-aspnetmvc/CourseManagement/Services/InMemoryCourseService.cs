using System.Collections.Generic;
using System.Linq;
using CourseManagement.Models;

namespace CourseManagement.Services
{
    public class InMemoryCourseService : ICourseService
    {
        private readonly List<Course> _courses = new();
        private int _nextId = 1;

        public InMemoryCourseService()
        {
            Create(new Course { Title = "Introduction to C#", Description = "Basics of C# programming", DurationWeeks = 6 });
            Create(new Course { Title = "Web Development with ASP.NET Core", Description = "Build web apps using ASP.NET Core MVC", DurationWeeks = 8 });
        }

        public Course Create(Course course)
        {
            course.Id = _nextId++;
            _courses.Add(course);
            return course;
        }

        public bool Delete(int id)
        {
            var c = _courses.FirstOrDefault(x => x.Id == id);
            if (c == null) return false;
            _courses.Remove(c);
            return true;
        }

        public IEnumerable<Course> GetAll() => _courses;

        public Course? GetById(int id) => _courses.FirstOrDefault(x => x.Id == id);

        public bool Update(Course course)
        {
            var existing = _courses.FirstOrDefault(x => x.Id == course.Id);
            if (existing == null) return false;
            existing.Title = course.Title;
            existing.Description = course.Description;
            existing.DurationWeeks = course.DurationWeeks;
            return true;
        }
    }
}
