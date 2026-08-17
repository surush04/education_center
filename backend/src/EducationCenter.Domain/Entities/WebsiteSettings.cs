namespace EducationCenter.Domain.Entities;

public class WebsiteSettings
{
    public int Id { get; set; } = 1;
    public int? SatisfactionPercent { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
