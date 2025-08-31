using TaskManager.Domain.Models;

namespace TaskManager.Domain.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult?> LoginAsync(string login, string password);
        Task<AuthResult> RegisterAsync(string username, string email, string password);
    }
}
