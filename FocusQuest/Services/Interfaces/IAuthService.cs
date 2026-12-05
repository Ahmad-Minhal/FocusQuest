using FocusQuest.Models;

namespace FocusQuest.Services.Interfaces;

public interface IAuthService
{
    Task<User> RegisterAsync(string name, string email, string password, string role = "Student");
    Task<User> LoginAsync(string email, string password);
    Task<bool> HasAnyAdminAsync();
}
