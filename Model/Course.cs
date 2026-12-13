using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Course.Model
{
    [Table("Courses")]
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Course name cannot exceed 100 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Course Code is required")]
        [StringLength(10, ErrorMessage = "Course Code cannot exceed 10 characters")]
        public string? CourseCode { get; set; }


        [Required]
        [RegularExpression("^(theory|lab)$", ErrorMessage = "Type must be either 'theory' or 'lab'.")]
        public string?  Type { get; set; }

        [Range(12, 15, ErrorMessage = "Credit must be between 12 and 15.")]
        public int Credit { get; set; }
        [Range(1, 12, ErrorMessage = "SemesterId must be between 1 and 12.")]
        public int SemesterId { get; set; }

        public ICollection<Section> Sections { get; set; } = new List<Section>();
    }
}
