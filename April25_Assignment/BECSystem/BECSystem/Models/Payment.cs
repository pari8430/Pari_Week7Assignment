using System.ComponentModel.DataAnnotations;
namespace BECSystem.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int TotalAmount { get; set; }
        public string Status { get; set; }
        public DateTime PaymentDate { get; set; }
        public string ModeOfPayment { get; set; }
    }
}
