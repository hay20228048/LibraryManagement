using Library.Domain;

namespace Library.Application.Authors;

public sealed record AuthorResponse(int Id, string Name, string? Bio);

public sealed class CreateAuthor
{
    private readonly IAuthorRepository _authors;

    public CreateAuthor(IAuthorRepository authors)
    {
        _authors = authors;
    }

    public async Task<AuthorResponse> ExecuteAsync(
        string name,
        string? bio,
        CancellationToken cancellationToken)
    {
        var author = new Author(name, bio);

        await _authors.AddAsync(author, cancellationToken);

        return new AuthorResponse(author.Id, author.Name, author.Bio);
    }
}