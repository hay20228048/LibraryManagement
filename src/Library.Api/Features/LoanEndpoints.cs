using Library.Application.Loans;

namespace Library.Api.Features;

public static class LoanEndpoints
{
    public static void MapLoanEndpoints(this IEndpointRouteBuilder app)
    {
        var loans = app.MapGroup("/api/loans").RequireAuthorization();

        loans.MapPost("/", async (
            BorrowBookRequest request,
            BorrowBook borrowBook,
            CancellationToken cancellationToken) =>
        {
            if (request.BookId <= 0 || request.BorrowerId <= 0)
                return Results.BadRequest(new { error = "Provide positive book and borrower IDs." });

            var (status, loan) = await borrowBook.ExecuteAsync(
                request.BookId, request.BorrowerId, cancellationToken);

            return status switch
            {
                CreateLoanStatus.Created => Results.Created($"/api/loans/{loan!.Id}", loan),
                CreateLoanStatus.BookUnavailable => Results.Conflict(
                    new { error = "This book already has an active loan." }),
                CreateLoanStatus.BookNotFound => Results.BadRequest(
                    new { error = "The book does not exist." }),
                CreateLoanStatus.BorrowerNotFound => Results.BadRequest(
                    new { error = "The borrower does not exist." }),
                _ => Results.Problem()
            };
        });


    loans.MapGet("/", async (
    LoanOperations operations,
    CancellationToken cancellationToken) =>
{
    return Results.Ok(await operations.GetAllAsync(cancellationToken));
});

    loans.MapGet("/{id:int}", async (
        int id,
        LoanOperations operations,
        CancellationToken cancellationToken) =>
    {
        var loan = await operations.GetByIdAsync(id, cancellationToken);
        return loan is null ? Results.NotFound() : Results.Ok(loan);
    });

    loans.MapPut("/{id:int}", async (
        int id,
        LoanOperations operations,
        CancellationToken cancellationToken) =>
    {
        var loan = await operations.ReturnAsync(id, cancellationToken);
        return loan is null ? Results.NotFound() : Results.Ok(loan);
    });

    }



}

public sealed record BorrowBookRequest(int BookId, int BorrowerId);