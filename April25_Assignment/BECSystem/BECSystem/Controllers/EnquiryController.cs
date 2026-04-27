using BECSystem.Data;
using BECSystem.DTOs;
using BECSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BECSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnquiryController : ControllerBase
    {
        private readonly CourseEnquiryDbContext _context;

        public EnquiryController(CourseEnquiryDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> AddEnquiry([FromBody] EnquiryDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var today = DateTime.UtcNow.Date;

            var enquiryCount = await _context.Enquiries
                .Where(e => e.UserId == userId && e.EnquiryDate.Date == today)
                .CountAsync();

            if (enquiryCount >= 5)
            {
                return BadRequest("You can only submit 5 enquiries per day.");
            }

            var enquiry = new Enquiry
            {
                Title = dto.Title,
                Description = dto.Description,
                EnquiryType = dto.EnquiryType,
                UserId = userId,
                EnquiryDate = DateTime.UtcNow,
                Status = "Pending"
            };

            await _context.Enquiries.AddAsync(enquiry);
            await _context.SaveChangesAsync();

            return Ok(enquiry);
        }
        [HttpGet("my")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyEnquiries()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enquiries = await _context.Enquiries
                .Where(e => e.UserId == userId)
                .ToListAsync();

            return Ok(enquiries);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteEnquiry(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var enquiry = await _context.Enquiries
                .FirstOrDefaultAsync(e => e.EnquiryID == id && e.UserId == userId);

            if (enquiry == null)
                return NotFound();

            _context.Enquiries.Remove(enquiry);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllEnquiries()
        {
            var enquiries = await _context.Enquiries.ToListAsync();
            return Ok(enquiries);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var enquiry = await _context.Enquiries.FindAsync(id);

            if (enquiry == null)
                return NotFound();

            enquiry.Status = status;

            await _context.SaveChangesAsync();

            return Ok(enquiry);
        }
    }
}
