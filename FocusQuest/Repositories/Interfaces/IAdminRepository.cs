using FocusQuest.Models;

namespace FocusQuest.Repositories.Interfaces;

public interface IAdminRepository
{
    Task<SystemRuleConfig> GetRuleConfigAsync();
    Task<List<AuditLog>> GetRecentAuditLogsAsync(int take = 50);
    Task AddAuditLogAsync(AuditLog log);
    Task SaveChangesAsync();
}
