namespace Mailbox.Data.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    private string _email = null!;
    private string _password = null!;

}
