namespace OGLH.Domain.Entities;

public class ClassJoinCode
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string Code { get; set; } = null!;
    public DateTime? ExpiresAt { get; set; }
    public int? MaxUses { get; set; }
    public DateTime CreatedAt { get; set; }

    public Class? Class { get; set; }
}