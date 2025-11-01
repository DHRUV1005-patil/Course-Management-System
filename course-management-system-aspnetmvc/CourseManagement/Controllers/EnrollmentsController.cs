using Microsoft.AspNetCore.Mvc;
using CourseManagement.Models;
using CourseManagement.Services;

namespace CourseManagement.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICourseService _courseService;

        public EnrollmentsController(IEnrollmentService enrollmentService, ICourseService courseService)
        {
            _enrollmentService = enrollmentService;
            _courseService = courseService;
        }

        public IActionResult Index()
        {
            var enrollments = _enrollmentService.GetAll();
            return View(enrollments);
        }

        public IActionResult Create(int courseId)
        {
            ViewBag.Course = _courseService.GetById(courseId);
            return View(new Enrollment { CourseId = courseId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Course = _courseService.GetById(enrollment.CourseId);
                return View(enrollment);
            }
            _enrollmentService.Create(enrollment);
            return RedirectToAction("Details", "Courses", new { id = enrollment.CourseId });
        }

        public IActionResult Cancel(int id)
        {
            var e = _enrollment_service.GetById(id);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost, ActionName("CancelConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult CancelConfirmed(int id)
        {
            var enrollment = _enrollmentService.GetById(id);
            if (enrollment == null) return NotFound();
            _enrollmentService.Cancel(id);
            return RedirectToAction("Details", "Courses", new { id = enrollment.CourseId });
        }
    }
}
