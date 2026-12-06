using System.ComponentModel.DataAnnotations;

namespace SDCoursesApi.Models
{
    public class Department
    {
        [Key]
        public int stID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}

