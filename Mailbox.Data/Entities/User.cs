using Mailbox.Data.Enums;

namespace Mailbox.Data.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsAdmin => Role == UserRole.Admin;
    public ICollection<Folder> Folders { get; set; } = [];
    public User(string firstName, string lastName, string email, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
    }
    public static User Create(string firstName, string lastName, string email, string password, UserRole role = UserRole.User)
    {
        var user = new User(firstName, lastName, email, password)
        {
            Role = role
        };

        user.Folders.Add(Folder.CreateSystem(FolderType.Inbox));
        user.Folders.Add(Folder.CreateSystem(FolderType.Sent));
        user.Folders.Add(Folder.CreateSystem(FolderType.Starred));
        user.Folders.Add(Folder.CreateSystem(FolderType.Trash));

        return user;
    }
    public void PrintUser()
    {
        Console.WriteLine($"First Name: {FirstName}");
        Console.WriteLine($"Last Name: {LastName}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Password: {Password}");
    }
}
