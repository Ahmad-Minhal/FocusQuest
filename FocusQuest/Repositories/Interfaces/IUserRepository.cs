using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int userId);
    Task<Student?> GetStudentByIdAsync(int studentId);
    Task<User?> GetByEmailAsync(string normalizedEmail);
    Task<bool> EmailExistsAsync(string normalizedEmail);
    Task<List<User>> GetAllUsersAsync();
    Task<List<Student>> GetAllStudentsWithProgressAsync();
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
