namespace OGLH.Application.Services;

public record PasswordHashResult(string Hash, string Salt);

public interface IPasswordHasher
{
    PasswordHashResult Hash(string plain);
    bool Verify(string plain, string hash, string salt);
}