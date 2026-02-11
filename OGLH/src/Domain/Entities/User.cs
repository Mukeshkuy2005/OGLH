using OGLH.Domain.ValueObjects;
using OGLH.Domain.Enums;
using System;
using System.Reflection.Metadata;
using System.Security.Cryptography;

namespace OGLH.Domain.Entities
{
    public class User
    {
        public int Id { get; private set; }
        public string Username { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public string PasswordSalt { get; private set; } = null!;
        public Role Role { get; private set; } = Role.Student;
        public int? SchoolId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Class>? Classes { get; private set; }
        public ICollection<Progress>? ProgressRecords { get; private set; }
        public ICollection<Badge>? Badges { get; private set; }

        // For ORM
        public User() { }

        public User(string username, string email, string passwordHash, string passwordSalt, Role role = Role.Student, int? schoolId = null)
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            Role = role;
            SchoolId = schoolId;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetSchoolId(int? schoolId)
        {
            SchoolId = schoolId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetPassword(string passwordHash, string passwordSalt)
        {
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetRole(Role role)
        {
            Role = role;
            UpdatedAt = DateTime.UtcNow;
        }
    }
// Need to adjust repository methods to handle Email VO(GetByEmailAsync, AddAsync).

// Need to update DTO mapping(Email.Value) when sending responses.

// Slight learning curve and refactoring, but improves long-term maintainability.

    //public class User
    //{
    //    public Guid Id { get; private set; } = Guid.NewGuid();
    //    public string Username { get; private set; } = null!;
    //    public Email Email { get; private set; } = null!;  // <-- Email VO
    //    public string PasswordHash { get; private set; } = null!;
    //    public string PasswordSalt { get; private set; } = null!;

    //    public User(string username, string email, string passwordHash, string passwordSalt)
    //    {
    //        Username = username;
    //        Email = new Email(email); // <-- wraps string into VO
    //        PasswordHash = passwordHash;
    //        PasswordSalt = passwordSalt;
    //    }
    //}
}
