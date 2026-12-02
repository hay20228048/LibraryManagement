using Library.Domain;

namespace Library.Application.Users;

public sealed record UserResponse(int Id, string Name, string Email);

public sealed class RegisterUser(IUserRepository users, IPasswordHasher passwords)
{
    public async Task<UserResponse?> ExecuteAsync(
        string name, string email, string password,
        CancellationToken cancellationToken)
    {
        var user = new User(name, email, passwords.Hash(password));

        if (!await users.TryAddAsync(user, cancellationToken))
            return null;

        return new UserResponse(user.Id, user.Name, user.Email);
    }
}