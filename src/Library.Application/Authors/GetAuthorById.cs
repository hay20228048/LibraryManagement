namespace Library.Application.Authors;

public sealed class GetAuthorById(IAuthorRepository authors)
{
    public async Task<AuthorResponse?> ExecuteAsync(
        int id, CancellationToken cancellationToken)
    {
        var author = await authors.GetByIdAsync(id, cancellationToken);

        return author is null
            ? null
            : new AuthorResponse(author.Id, author.Name, author.Bio);
    }
}