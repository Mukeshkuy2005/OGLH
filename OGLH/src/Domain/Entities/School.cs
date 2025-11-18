namespace OGLH.Domain.Entities;

public class School
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public ICollection<Class>? Classes { get; set; }
    public Subscription? CurrentSubscription { get; set; }

    public class Subscription
    {
        public int Id { get; set; }
        public int SchoolId { get; set; }
        public string Type { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = null!;

        // Navigation property
        public School? School { get; set; }
    }
}