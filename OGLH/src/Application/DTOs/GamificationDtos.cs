namespace OGLH.Application.DTOs
{
    public class BadgeDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
    }

    public class LeaderboardDto
    {
        public int UserId { get; set; }
        public int Points { get; set; }
        public int Level { get; set; }
        public int Rank { get; set; }
        public DateTime? LastUpdated { get; set; }
    }

    public class BadgeAwardRequestDto
    {
        public int UserId { get; set; }
        public int BadgeId { get; set; }
        public DateTime AwardedAt { get; set; }
        public string Criteria { get; set; } = string.Empty;
    }

    public class PointsUpdateRequestDto
    {
        public int UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public int Points { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
