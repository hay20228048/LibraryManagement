using Library.Application.Authors;

namespace Library.Api.Features;

public static class AuthorEndpoints
{
    public static void MapAuthorEndpoints(this IEndpointRouteBuilder app)
    {
        var authors = app.MapGroup("/api/authors").RequireAuthorization();

        authors.MapPost("/", async (
            CreateAuthorRequest request,
            CreateAuthor createAuthor,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["name"] = ["Author name is required."]
                });
            }

            var author = await createAuthor.ExecuteAsync(
                request.Name, request.Bio, cancellationToken);

            return Results.Created($"/api/authors/{author.Id}", author);
        });


        authors.MapGet("/{id:int}", async (
    int id,
    GetAuthorById getAuthorById,
    CancellationToken cancellationToken) =>
{
    var author = await getAuthorById.ExecuteAsync(id, cancellationToken);

    return author is null ? Results.NotFound() : Results.Ok(author);
});



authors.MapGet("/", async (
    GetAllAuthors getAllAuthors,
    CancellationToken cancellationToken) =>
{
    var results = await getAllAuthors.ExecuteAsync(cancellationToken);
    return Results.Ok(results);
});




authors.MapPut("/{id:int}", async (
    int id,
    UpdateAuthorRequest request,
    UpdateAuthor updateAuthor,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = ["Author name is required."]
        });
    }

    var author = await updateAuthor.ExecuteAsync(
        id, request.Name, request.Bio, cancellationToken);

    return author is null ? Results.NotFound() : Results.Ok(author);
});

authors.MapDelete("/{id:int}", async (
    int id,
    DeleteAuthor deleteAuthor,
    CancellationToken cancellationToken) =>
{
    var deleted = await deleteAuthor.ExecuteAsync(id, cancellationToken);

    return deleted ? Results.NoContent() : Results.NotFound();
});
    }
}

public sealed record CreateAuthorRequest(string? Name, string? Bio);
public sealed record UpdateAuthorRequest(string? Name, string? Bio);


