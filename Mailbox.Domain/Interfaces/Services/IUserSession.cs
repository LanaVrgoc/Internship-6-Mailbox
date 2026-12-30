using System;
using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Services;
public interface IUserSession
{
    public User? CurrentUser { get; set; }
    public bool IsLoggedIn => CurrentUser is not null;

    public User RequireUser() =>
        CurrentUser ?? throw new InvalidOperationException("Korisnik nije prijavljen.");
    public void Login(User user) => CurrentUser = user;
    public void Logout() => CurrentUser = null;
}
