using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 52)]
        public int DurationWeeks { get; set; }
    }
}
