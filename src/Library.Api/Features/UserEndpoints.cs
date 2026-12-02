using System.ComponentModel.DataAnnotations;
using Library.Application.Users;

namespace Library.Api.Features;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/api/users").RequireAuthorization();



        users.MapPost("/", async (
    RegisterUserRequest request,
    RegisterUser registerUser,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        !new EmailAddressAttribute().IsValid(request.Email.Trim()))
    {
        return Results.BadRequest(new
        {
            error = "Provide a name and a valid email address."
        });
    }

    if (request.Password is not { Length: >= 15 and <= 128 } ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new
        {
            error = "Provide a password between 15 and 128 characters."
        });
    }

    var user = await registerUser.ExecuteAsync(
        request.Name, request.Email, request.Password, cancellationToken);

    return user is null
        ? Results.Conflict(new { error = "This email is already registered." })
        : Results.Created($"/api/users/{user.Id}", user);
})
        .AllowAnonymous()
        .RequireRateLimiting("credentials");


         

            app.MapPost("/api/auth/login", async (
            LoginRequest request,
            LoginUser login,
            HttpContext http,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                request.Password is not { Length: >= 1 and <= 128 })
            {
                return Results.Unauthorized();
            }

            var token = await login.ExecuteAsync(
                request.Email, request.Password, cancellationToken);

            if (token is null)
                return Results.Unauthorized();

            http.Response.Headers.CacheControl = "no-store";
            return Results.Ok(token);
        })
        .AllowAnonymous()
        .RequireRateLimiting("credentials");




users.MapGet("/{id:int}", async (
    int id,
    ClaimsPrincipal caller,
    UserProfiles profiles,
    CancellationToken cancellationToken) =>
{
    if (!OwnsProfile(caller, id))
        return Results.Forbid();

    var profile = await profiles.GetAsync(id, cancellationToken);
    return profile is null ? Results.NotFound() : Results.Ok(profile);
});

users.MapPut("/{id:int}", async (
    int id,
    UpdateProfileRequest request,
    ClaimsPrincipal caller,
    UserProfiles profiles,
    CancellationToken cancellationToken) =>
{
    if (!OwnsProfile(caller, id))
        return Results.Forbid();

    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        !new EmailAddressAttribute().IsValid(request.Email.Trim()))
    {
        return Results.BadRequest(new
        {
            error = "Provide a name and a valid email address."
        });
    }

    var (status, profile) = await profiles.UpdateAsync(
        id, request.Name, request.Email, cancellationToken);

    return status switch
    {
        SaveProfileStatus.Saved => Results.Ok(profile),
        SaveProfileStatus.NotFound => Results.NotFound(),
        SaveProfileStatus.DuplicateEmail => Results.Conflict(
            new { error = "This email is already registered." }),
        _ => Results.Problem()
    };
});
        }

private static bool OwnsProfile(ClaimsPrincipal caller, int id) =>
    caller.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ==
    id.ToString(CultureInfo.InvariantCulture);
}

public sealed record RegisterUserRequest(string? Name, string? Email, string? Password);
public sealed record LoginRequest(string? Email, string? Password);
public sealed record UpdateProfileRequest(string? Name, string? Email);