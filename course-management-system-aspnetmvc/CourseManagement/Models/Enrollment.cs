using System;
using System.ComponentModel.DataAnnotations;

namespace CourseManagement.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string? StudentName { get; set; }

        [Required]
        [EmailAddress]
        public string? StudentEmail { get; set; }

        public DateTime EnrolledOn { get; set; } = DateTime.Now;
    }
}
