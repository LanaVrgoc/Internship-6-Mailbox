using System;
using Mailbox.Data.Entities;

namespace Mailbox.Domain.Interfaces.Services;
public interface IUserSession
{
    User? CurrentUser { get; }
    bool IsLoggedIn { get; }

    User RequireUser();
    void Login(User user);
    void Logout();
}
