using Library.Domain;

namespace Library.Application.Users;

public sealed class UserProfiles(IUserRepository users, TimeProvider clock)
{
    public async Task<UserResponse?> GetAsync(
        int id, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToResponse(user);
    }

    public async Task<(SaveProfileStatus Status, UserResponse? Profile)> UpdateAsync(
        int id, string name, string email, CancellationToken cancellationToken)
    {
        var user = await users.GetForUpdateAsync(id, cancellationToken);

        if (user is null)
            return (SaveProfileStatus.NotFound, null);

        user.UpdateProfile(name, email, clock.GetUtcNow());
        var status = await users.SaveProfileAsync(user, cancellationToken);

        return (status, status == SaveProfileStatus.Saved ? ToResponse(user) : null);
    }

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Name, user.Email);
}