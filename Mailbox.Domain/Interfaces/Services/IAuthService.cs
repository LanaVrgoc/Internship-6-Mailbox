using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services;

public interface IAuthService
{
    ResponseResult ValidateFirstName(string fullName);
    ResponseResult ValidateLastName(string fullName);
    ResponseResult ValidateEmail(string email, int? excludeUserId = null);
    ResponseResult ValidatePassword(string password);
    ResponseResult ValidatePasswordConfirmation(string password, string confirmation);
    ResponseResult Register(string fullName, string email, string password, string confirmPassword);
    ResponseResult Login(string email, string password);
    void Logout();
}
