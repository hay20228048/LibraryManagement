namespace Library.Application.Users;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string storedHash);
}