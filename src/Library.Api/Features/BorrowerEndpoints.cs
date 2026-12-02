using System.ComponentModel.DataAnnotations;
using Library.Application.Borrowers;

namespace Library.Api.Features;

public static class BorrowerEndpoints
{
    public static void MapBorrowerEndpoints(this IEndpointRouteBuilder app)
    {
        var borrowers = app.MapGroup("/api/borrowers").RequireAuthorization();

        borrowers.MapPost("/", async (
            SaveBorrowerRequest request,
            CreateBorrower createBorrower,
            CancellationToken cancellationToken) =>
        {

            if (!IsValid(request))

            {
                return Results.BadRequest(new
                {
                    error = "Provide a name, a valid email address, and a phone number."
                });
            }

            var borrower = await createBorrower.ExecuteAsync(
            request.Name!, request.Email!,  request.Phone!, cancellationToken);

            return borrower is null
                ? Results.Conflict(new { error = "This email already exists." })
                : Results.Created($"/api/borrowers/{borrower.Id}", borrower);
        });
    
    borrowers.MapGet("/", async (
    BorrowerQueries queries,
    CancellationToken cancellationToken) =>
{
    return Results.Ok(await queries.GetAllAsync(cancellationToken));
});

    borrowers.MapGet("/{id:int}", async (
        int id,
        BorrowerQueries queries,
        CancellationToken cancellationToken) =>
    {
        var borrower = await queries.GetByIdAsync(id, cancellationToken);
        return borrower is null ? Results.NotFound() : Results.Ok(borrower);
    });

borrowers.MapPut("/{id:int}", async (
    int id,
    SaveBorrowerRequest request,
    BorrowerCommands commands,
    CancellationToken cancellationToken) =>
{
    if (!IsValid(request))
    {
        return Results.BadRequest(new
        {
            error = "Provide a name, a valid email address, and a phone number."
        });
    }

    var (status, borrower) = await commands.UpdateAsync(
        id, request.Name!, request.Email!, request.Phone!, cancellationToken);

    return status switch
    {
        BorrowerUpdateStatus.Saved => Results.Ok(borrower),
        BorrowerUpdateStatus.NotFound => Results.NotFound(),
        BorrowerUpdateStatus.DuplicateEmail => Results.Conflict(
            new { error = "This email already exists." }),
        _ => Results.Problem()
    };
});

borrowers.MapDelete("/{id:int}", async (
    int id,
    BorrowerCommands commands,
    CancellationToken cancellationToken) =>
{
    var deleted = await commands.DeleteAsync(id, cancellationToken);
    return deleted ? Results.NoContent() : Results.NotFound();
});
}

private static bool IsValid(SaveBorrowerRequest request) =>
    !string.IsNullOrWhiteSpace(request.Name) &&
    !string.IsNullOrWhiteSpace(request.Email) &&
    !string.IsNullOrWhiteSpace(request.Phone) &&
    new EmailAddressAttribute().IsValid(request.Email.Trim());
}

public sealed record SaveBorrowerRequest(string? Name, string? Email, string? Phone);