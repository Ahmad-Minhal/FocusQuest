using FocusQuest.Data;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FocusQuest.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly AppDbContext _db;

    public AdminRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<SystemRuleConfig> GetRuleConfigAsync()
    {
        var config = await _db.SystemRuleConfigs.OrderBy(r => r.RuleConfigId).FirstOrDefaultAsync();
        if (config is null)
        {
            config = new SystemRuleConfig();
            await _db.SystemRuleConfigs.AddAsync(config);
            await _db.SaveChangesAsync();
        }

        return config;
    }

    public Task<List<AuditLog>> GetRecentAuditLogsAsync(int take = 50) =>
        _db.AuditLogs
            .Include(a => a.Admin)
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(take)
            .ToListAsync();

    public async Task AddAuditLogAsync(AuditLog log) => await _db.AuditLogs.AddAsync(log);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
