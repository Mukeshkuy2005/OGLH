namespace OGLH.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public int StudentId { get; set; }
    public DateTime EnrolledAt { get; set; }

    public Class? Class { get; set; }
    public User? Student { get; set; }
}