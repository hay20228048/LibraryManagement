namespace Library.Application.Authors;

public sealed class GetAllAuthors(IAuthorRepository authors)
{
    public async Task<IReadOnlyList<AuthorResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        var results = await authors.GetAllAsync(cancellationToken);

        return results
            .Select(author => new AuthorResponse(author.Id, author.Name, author.Bio))
            .ToList();
    }
}