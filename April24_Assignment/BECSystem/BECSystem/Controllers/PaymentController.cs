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
    public class PaymentController : ControllerBase
    {
        private readonly CourseEnquiryDbContext _context;

        public PaymentController(CourseEnquiryDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MakePayment([FromBody] PaymentDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var course = await _context.Courses.FindAsync(dto.CourseId);

            if (course == null)
                return NotFound("Course not found");

            var payment = new Payment
            {
                CourseId = dto.CourseId,
                UserId = userId,
                TotalAmount = course.Cost,
                Status = "Completed",
                PaymentDate = DateTime.UtcNow,
                ModeOfPayment = dto.ModeOfPayment
            };

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                payment.PaymentID,
                payment.CourseId,
                payment.TotalAmount,
                payment.Status,
                payment.PaymentDate,
                payment.ModeOfPayment
            });
        }
        [HttpGet("my")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyPayments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var payments = await _context.Payments
                .Where(p => p.UserId == userId)
                .Include(p => p.Course)
                .ToListAsync();

            return Ok(payments);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _context.Payments
                .Include(p => p.Course)
                .Include(p => p.User)
                .ToListAsync();

            return Ok(payments);
        }
    }
}
