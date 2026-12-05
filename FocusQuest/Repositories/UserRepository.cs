using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByIdAsync(int userId) =>
        _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);

    public Task<Student?> GetStudentByIdAsync(int studentId) =>
        _db.Students
            .Include(s => s.Courses)
            .Include(s => s.ExamBosses)
            .Include(s => s.UserBadges)
                .ThenInclude(ub => ub.Badge)
            .FirstOrDefaultAsync(s => s.UserId == studentId);

    public Task<User?> GetByEmailAsync(string normalizedEmail) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

    public Task<bool> EmailExistsAsync(string normalizedEmail) =>
        _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);

    public Task<List<User>> GetAllUsersAsync() =>
        _db.Users.OrderByDescending(u => u.CreatedAtUtc).ToListAsync();

    public Task<List<Student>> GetAllStudentsWithProgressAsync() =>
        _db.Students
            .Include(s => s.Courses)
                .ThenInclude(c => c.Topics)
                    .ThenInclude(t => t.Quests)
            .Include(s => s.ExamBosses)
            .Include(s => s.FocusSessions)
            .Include(s => s.UserBadges)
            .OrderByDescending(s => s.Xp)
            .ToListAsync();

    public async Task AddAsync(User user)
    {
        await _db.Users.AddAsync(user);
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
