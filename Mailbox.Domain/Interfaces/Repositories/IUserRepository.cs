using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;

namespace Mailbox.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    User? GetById(int id);
    User? GetByEmail(string email);
    bool EmailExists(string email, int? excludeUserId = null);
    List<User> GetAllOrderedByEmail();
    List<User> GetByEmails(IEnumerable<string> emails);
    ResponseResultType Add(User user);
    ResponseResultType Update(User user);
    ResponseResultType Delete(int userId);
}
