using BECSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BECSystem.Data
{
    public class CourseEnquiryDbContext : IdentityDbContext<ApplicationUser>
    {
        public CourseEnquiryDbContext(DbContextOptions<CourseEnquiryDbContext> options) : base(options)
        {
        }
        //public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses{ get; set; }
        public DbSet<Enquiry> Enquiries { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ErrorLog> ErrorLogs { get; set; }
    }
}
