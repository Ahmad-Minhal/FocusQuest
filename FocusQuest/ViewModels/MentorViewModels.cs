using System.ComponentModel.DataAnnotations;

namespace FocusQuest.ViewModels;

public class CreateChallengeViewModel
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(600)]
    public string? Description { get; set; }

    [Range(10, 5000)]
    public int TargetXp { get; set; } = 150;

    [Required]
    public DateTime EndDate { get; set; } = DateTime.Now.AddDays(7);
}

public class CreateAnnouncementViewModel
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Message { get; set; } = string.Empty;
}
