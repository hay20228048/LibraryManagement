namespace Library.Domain;

public sealed class Author
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Bio { get; private set; }


    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ModifiedAt { get; private set; }


    public Author(string name, string? bio = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        Bio = bio?.Trim();
    }


    public void UpdateDetails(string name, string? bio, DateTimeOffset modifiedAt)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(name);

    var newName = name.Trim();
    var newBio = bio?.Trim();

    if (Name == newName && Bio == newBio)
        return;

    Name = newName;
    Bio = newBio;
    ModifiedAt = modifiedAt;
}
}