namespace TaskManager.Domain.Models
{
    public record AuthResult(string Token, DateTime ExpiresAtUtc, string Username, string Email, Guid UserId);
}
