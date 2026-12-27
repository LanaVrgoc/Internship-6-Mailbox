namespace Mailbox.Data.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    private string _email = null!;
    private string _password = null!;

    public string Email
    {
        get => _email;
        set => _email = value.ToLowerInvariant();
    }

    public string Password
    {
        get => _password;
        set => _password = value;
    }

    public User(string firstName, string lastName, string email, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
    }

    public void PrintUser()
    {
        Console.WriteLine($"First Name: {FirstName}");
        Console.WriteLine($"Last Name: {LastName}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Password: {Password}");
    }
}
