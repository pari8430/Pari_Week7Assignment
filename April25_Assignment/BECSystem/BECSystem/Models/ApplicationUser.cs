using Microsoft.AspNetCore.Identity;

namespace BECSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Enquiry> Enquiries { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
