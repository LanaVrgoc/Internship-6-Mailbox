using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;

namespace Mailbox.Domain.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private static List<User> _users = [];
    private static int _nextUserId = 1;

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public User? GetByEmail(string email)
    {
        return _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public bool EmailExists(string email, int? excludeUserId = null)
    {
        var query = _users.AsEnumerable();

        if (excludeUserId.HasValue)
            query = query.Where(u => u.Id != excludeUserId.Value);

        return query.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public List<User> GetAllOrderedByEmail()
    {
        return _users.OrderBy(u => u.Email).ToList();
    }

    public List<User> GetByEmails(IEnumerable<string> emails)
    {
        var emailSet = new HashSet<string>(emails, StringComparer.OrdinalIgnoreCase);
        return _users.Where(u => emailSet.Contains(u.Email)).ToList();
    }

    public ResponseResultType Add(User user)
    {
        if (EmailExists(user.Email))
            return ResponseResultType.AlreadyExists;

        user.Id = _nextUserId++;
        _users.Add(user);
        return ResponseResultType.Success;
    }

    public ResponseResultType Update(User user)
    {
        var existingUser = GetById(user.Id);
        if (existingUser == null)
            return ResponseResultType.NotFound;

        var index = _users.IndexOf(existingUser);
        _users[index] = user;
        return ResponseResultType.Success;
    }

    public ResponseResultType Delete(int userId)
    {
        var user = GetById(userId);
        if (user == null)
            return ResponseResultType.NotFound;

        _users.Remove(user);
        return ResponseResultType.Success;
    }
}