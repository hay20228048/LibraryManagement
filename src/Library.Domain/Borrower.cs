namespace Library.Domain;

public sealed class Borrower
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ModifiedAt { get; private set; }

    public Borrower(string name, string email, string phone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        Phone = phone.Trim();
    }



   public void UpdateDetails(
    string name, string email, string phone, DateTimeOffset modifiedAt)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentException.ThrowIfNullOrWhiteSpace(email);
    ArgumentException.ThrowIfNullOrWhiteSpace(phone);

    name = name.Trim();
    email = email.Trim().ToLowerInvariant();
    phone = phone.Trim();

    if (Name == name && Email == email && Phone == phone)
        return;

    Name = name;
    Email = email;
    Phone = phone;
    ModifiedAt = modifiedAt;
} 
}