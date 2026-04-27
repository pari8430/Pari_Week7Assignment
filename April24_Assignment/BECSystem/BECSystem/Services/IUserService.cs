using BECSystem.Models;

namespace BECSystem.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(ApplicationUser user, string password);
        Task<string> LoginAsync(string email, string password);
    }
}
