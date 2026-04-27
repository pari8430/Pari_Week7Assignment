using BECSystem.Data;
using BECSystem.Models;
using System.Net;

namespace BECSystem.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, CourseEnquiryDbContext db)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var error = new ErrorLog
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    CreatedAt = DateTime.UtcNow
                };

                db.ErrorLogs.Add(error);
                await db.SaveChangesAsync();

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsync("Something went wrong.");
            }
        }
    }
}