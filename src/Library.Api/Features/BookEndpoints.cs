using Library.Application.Books;

namespace Library.Api.Features;

public static class BookEndpoints
{
    public static void MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var books = app.MapGroup("/api/books").RequireAuthorization();

        books.MapPost("/", async (
            SaveBookRequest request,
            CreateBook createBook,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title) ||
                string.IsNullOrWhiteSpace(request.Isbn) ||
                request.PublishedDate is not DateOnly publishedDate ||
                request.AuthorId <= 0)
            {
                return Results.BadRequest(new
                {
                    error = "Provide a title, ISBN, published date, and positive author ID."
                });
            }

            var (status, book) = await createBook.ExecuteAsync(
                request.Title, request.Isbn, publishedDate,
                request.AuthorId, cancellationToken);

            if (status == SaveBookStatus.DuplicateIsbn)
                return Results.Conflict(new { error = "This ISBN already exists." });

            if (status == SaveBookStatus.AuthorNotFound)
                return Results.BadRequest(new { error = "The author does not exist." });

            return Results.Created($"/api/books/{book!.Id}", book);
        });





        books.MapGet("/{id:int}", async (
        int id,
        GetBookById getBookById,
        CancellationToken cancellationToken) =>
    {
        var book = await getBookById.ExecuteAsync(id, cancellationToken);

        return book is null ? Results.NotFound() : Results.Ok(book);
    });
    books.MapGet("/", async (
    GetAllBooks getAllBooks,
    CancellationToken cancellationToken) =>
{
    var results = await getAllBooks.ExecuteAsync(cancellationToken);
    return Results.Ok(results);
});


books.MapPut("/{id:int}", async (
    int id,
    SaveBookRequest request,
    UpdateBook updateBook,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) ||
        string.IsNullOrWhiteSpace(request.Isbn) ||
        request.PublishedDate is not DateOnly publishedDate ||
        request.AuthorId <= 0)
    {
        return Results.BadRequest(new
        {
            error = "Provide a title, ISBN, published date, and positive author ID."
        });
    }

    var (status, book) = await updateBook.ExecuteAsync(
        id, request.Title, request.Isbn, publishedDate,
        request.AuthorId, cancellationToken);

    return status switch
    {
        SaveBookStatus.Saved => Results.Ok(book),
        SaveBookStatus.BookNotFound => Results.NotFound(),
        SaveBookStatus.DuplicateIsbn => Results.Conflict(
            new { error = "This ISBN already exists." }),
        SaveBookStatus.AuthorNotFound => Results.BadRequest(
            new { error = "The author does not exist." }),
        _ => Results.Problem()
    };
});

books.MapDelete("/{id:int}", async (
    int id,
    DeleteBook deleteBook,
    CancellationToken cancellationToken) =>
{
    var deleted = await deleteBook.ExecuteAsync(id, cancellationToken);

    return deleted ? Results.NoContent() : Results.NotFound();
});

}
    
}

public sealed record SaveBookRequest(
    string? Title, string? Isbn, DateOnly? PublishedDate, int AuthorId);