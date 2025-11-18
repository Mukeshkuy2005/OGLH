namespace OGLH.Domain.Entities;

public class Badge
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string BadgeName { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime EarnedAt { get; set; }

    public User? User { get; set; }
}