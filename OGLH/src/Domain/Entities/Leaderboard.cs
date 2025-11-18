namespace OGLH.Domain.Entities;

public class Leaderboard
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int UserId { get; set; }
    public int Score { get; set; }
    public int Rank { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Class? Class { get; set; }
    public User? User { get; set; }
}