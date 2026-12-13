using System.ComponentModel.DataAnnotations;
namespace Course.DTOs
{
    public class CourseDtos
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(20, ErrorMessage = "Course code cannot exceed 20 characters")]
        public string? CourseCode { get; set; }

        [Required(ErrorMessage = "Course type is required")]
        [RegularExpression("^(theory|lab)$", ErrorMessage = "Type must be 'theory' or 'lab'")]
        public string? Type { get; set; }

        [Required(ErrorMessage = "Credit is required")]
        [Range(0.5, 6.0, ErrorMessage = "Credit must be between 0.5 and 6.0")]
        public decimal Credit { get; set; }

        [Required(ErrorMessage = "SemesterId is required")]
        [Range(1, 12, ErrorMessage = "SemesterId must be between 1 and 12")]
        public int SemesterId { get; set; }
    }

    public class UpdateCourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Course code is required")]
        [StringLength(20, ErrorMessage = "Course code cannot exceed 20 characters")]
        public string? CourseCode { get; set; }

        [Required(ErrorMessage = "Course type is required")]
        [RegularExpression("^(theory|lab)$", ErrorMessage = "Type must be 'theory' or 'lab'")]
        public string? Type { get; set; }

        [Required(ErrorMessage = "Credit is required")]
        [Range(0.5, 6.0, ErrorMessage = "Credit must be between 0.5 and 6.0")]
        public decimal Credit { get; set; }

        [Required(ErrorMessage = "SemesterId is required")]
        [Range(1, 12, ErrorMessage = "SemesterId must be between 1 and 12")]
        public int SemesterId { get; set; }
    }

    public class CreateCourseDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CourseCode { get; set; }
        public string? Type { get; set; }
        public decimal Credit { get; set; }
        public int SemesterId { get; set; }
        public List<SectionCourseDto> Sections { get; set; } = new List<SectionCourseDto>();
    }
}
