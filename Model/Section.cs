using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Course.Model
{
    [Table("Sections")]
    public class Section
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Section name is required")]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Room is required")]
        public int Room { get; set; }

        [Required(ErrorMessage = "Day is required")]
        public int Day { get; set; }

        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

    }
}
