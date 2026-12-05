using FocusQuest.Exceptions;
using FocusQuest.Models;
using FocusQuest.Repositories.Interfaces;
using FocusQuest.Services.Interfaces;

namespace FocusQuest.Services;

/// <summary>
/// Manages Mentor challenges and student enrollment rules (BR-15: cannot join expired challenges).
/// </summary>
public class ChallengeService : IChallengeService
{
    private readonly IGamificationRepository _gamificationRepository;

    public ChallengeService(IGamificationRepository gamificationRepository)
    {
        _gamificationRepository = gamificationRepository;
    }

    public Task<List<Challenge>> GetAllChallengesAsync() =>
        _gamificationRepository.GetAllChallengesWithMembersAsync();

    public async Task<Challenge> CreateChallengeAsync(
        int mentorId,
        string title,
        string? description,
        int targetXp,
        DateTime endDateUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Challenge title is required.", nameof(title));

        if (targetXp < 10)
            throw new ValidationException("Target XP must be at least 10.", nameof(targetXp));

        if (endDateUtc <= DateTime.UtcNow)
            throw new RuleViolationException(
                "Challenge end date must be in the future.",
                "INVALID_CHALLENGE_END_DATE");

        var challenge = new Challenge
        {
            MentorId = mentorId,
            Title = title.Trim(),
            Description = description?.Trim(),
            TargetXp = targetXp,
            StartDateUtc = DateTime.UtcNow,
            EndDateUtc = endDateUtc
        };

        await _gamificationRepository.AddChallengeAsync(challenge);
        await _gamificationRepository.SaveChangesAsync();
        return challenge;
    }

    public async Task JoinChallengeAsync(int studentId, int challengeId)
    {
        var challenge = await _gamificationRepository.GetChallengeByIdAsync(challengeId);
        if (challenge is null)
            throw new RecordNotFoundException("Challenge", challengeId);

        if (challenge.IsExpired(DateTime.UtcNow))
            throw new RuleViolationException(
                "This challenge has already ended and can no longer be joined.",
                "CHALLENGE_EXPIRED");

        if (challenge.Members.Any(m => m.UserId == studentId))
            throw new RuleViolationException(
                "You have already joined this challenge.",
                "ALREADY_JOINED_CHALLENGE");

        await _gamificationRepository.AddChallengeMemberAsync(new ChallengeMember
        {
            ChallengeId = challenge.ChallengeId,
            UserId = studentId,
            JoinedAtUtc = DateTime.UtcNow
        });

        await _gamificationRepository.AddNotificationAsync(new Notification
        {
            UserId = studentId,
            Title = "Joined Challenge",
            Message = $"You joined '{challenge.Title}' (Target: {challenge.TargetXp} XP).",
            Category = "Challenge",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _gamificationRepository.SaveChangesAsync();
    }
}
