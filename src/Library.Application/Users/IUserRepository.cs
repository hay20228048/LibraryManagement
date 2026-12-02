using Library.Domain;

namespace Library.Application.Users;

public enum SaveProfileStatus
{
    Saved,
    NotFound,
    DuplicateEmail
}
public interface IUserRepository
{
    Task<bool> TryAddAsync(User user, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<User?> GetForUpdateAsync(int id, CancellationToken cancellationToken);
    Task<SaveProfileStatus> SaveProfileAsync(
    User user, CancellationToken cancellationToken);


}