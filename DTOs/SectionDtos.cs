using System.ComponentModel.DataAnnotations;

namespace Course.DTOs
{
    public class SectionDtos
    {
        [Required(ErrorMessage = "Section name is required")]
        [StringLength(20, ErrorMessage = "Section name cannot exceed 20 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Room is required")]
        [StringLength(30, ErrorMessage = "Room cannot exceed 30 characters")]
        public string? Room { get; set; }

        [Required(ErrorMessage = "Day is required")]
        [StringLength(30, ErrorMessage = "Day cannot exceed 30 characters")]
        public string? Day { get; set; }

        [Required(ErrorMessage = "CourseId is required")]
        public int CourseId { get; set; }
    }

    public class UpdateSectionDto
    {
        [Required(ErrorMessage = "Section name is required")]
        [StringLength(20, ErrorMessage = "Section name cannot exceed 20 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Room is required")]
        [StringLength(30, ErrorMessage = "Room cannot exceed 30 characters")]
        public string? Room { get; set; }

        [Required(ErrorMessage = "Day is required")]
        [StringLength(30, ErrorMessage = "Day cannot exceed 30 characters")]
        public string? Day { get; set; }

        [Required(ErrorMessage = "CourseId is required")]
        public int CourseId { get; set; }
    }

    public class SectionCourseDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Room { get; set; }
        public string? Day { get; set; }
        public int CourseId { get; set; }
    }
}
