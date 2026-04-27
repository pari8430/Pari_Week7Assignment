using System.ComponentModel.DataAnnotations;
namespace BECSystem.Models
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public int Cost { get; set; }

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
