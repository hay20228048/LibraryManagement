namespace Library.Application.Users;

public sealed record TokenResponse(
    string AccessToken, string TokenType, int ExpiresIn);

public interface ITokenIssuer
{
    TokenResponse Issue(int userId);
}

public sealed class LoginUser(
    IUserRepository users,
    IPasswordHasher passwords,
    ITokenIssuer tokens)
{
    public async Task<TokenResponse?> ExecuteAsync(
        string email, string password, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(
            email.Trim().ToLowerInvariant(), cancellationToken);

        if (user is null)
        {
            // Do comparable hashing work for an unknown account.
            _ = passwords.Hash(password);
            return null;
        }

        return passwords.Verify(password, user.PasswordHash)
            ? tokens.Issue(user.Id)
            : null;
    }
}