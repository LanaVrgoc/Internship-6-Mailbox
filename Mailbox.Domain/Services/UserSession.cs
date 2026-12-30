using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Services;

namespace Mailbox.Domain.Services;

public class UserSession : IUserSession
{
    public User? CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser is not null;
    public User RequireUser() =>
        CurrentUser ?? throw new InvalidOperationException("Korisnik nije prijavljen.");
    public void Login(User user) => CurrentUser = user;
    public void Logout() => CurrentUser = null;
}