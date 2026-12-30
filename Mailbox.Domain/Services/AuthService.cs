using Mailbox.Data.Constants;
using Mailbox.Data.Entities;
using Mailbox.Domain.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services;

public class AuthService : IAuthService
{
    private const int MinPasswordLength = 8;

    private readonly IUserRepository _userRepository;
    private readonly IUserSession _session;

    public AuthService(IUserRepository userRepository, IUserSession session)
    {
        _userRepository = userRepository;
        _session = session;
    }

    public ResponseResult ValidateFirstName(string firstName)
    {
        if (!Validator.IsNotEmpty(firstName))
            return ResponseResult.ValidationError("Ime ne smije biti prazno.");

        if (!Validator.IsWithinLength(firstName.Trim(), 100))
            return ResponseResult.ValidationError($"Ime smije imati najviše 100 znakova.");

        return ResponseResult.Valid();
    }
    public ResponseResult ValidateLastName(string lastName)
    {
        if (!Validator.IsNotEmpty(lastName))
            return ResponseResult.ValidationError("Prezime ne smije biti prazno.");

        if (!Validator.IsWithinLength(lastName.Trim(), 100))
            return ResponseResult.ValidationError($"Prezime smije imati najviše 100 znakova.");

        return ResponseResult.Valid();
    }

    public ResponseResult ValidateEmail(string email, int? excludeUserId = null)
    {
        if (!Validator.IsNotEmpty(email))
            return ResponseResult.ValidationError("Email ne smije biti prazan.");

        if (!EmailValidator.IsValidEmail(email))
            return ResponseResult.ValidationError(
                "Neispravan format emaila. Očekivani format: nesto@domena.com " +
                "(najmanje 1 znak prije @, 2 znaka domene i 3 znaka nakon točke).");

        if (!Validator.IsWithinLength(email.Trim(), 100))
            return ResponseResult.ValidationError($"Email smije imati najviše 100 znakova.");

        return _userRepository.EmailExists(EmailValidator.NormalizeEmail(email), excludeUserId)
            ? ResponseResult.Error(ResponseResultType.AlreadyExists, "Korisnik s tom email adresom već postoji.")
            : ResponseResult.Valid();
    }

    public ResponseResult ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            return ResponseResult.ValidationError("Lozinka ne smije biti prazna.");

        if (!PasswordValidator.IsValidPassword(password))
            return ResponseResult.ValidationError($"Krivo unesena lozinka.");

        return ResponseResult.Valid();
    }

    public ResponseResult ValidatePasswordConfirmation(string password, string confirmation) =>
        password == confirmation
            ? ResponseResult.Valid()
            : ResponseResult.ValidationError("Potvrdna lozinka mora biti identična novoj lozinci.");

    public ResponseResult Register(string firstName, string lastName, string email, string password, string confirmPassword)
    {
        var failure = FirstFailure(
            ValidateFirstName(firstName),
            ValidateLastName(lastName),
            ValidatePassword(password),
            ValidatePasswordConfirmation(password, confirmPassword),
            ValidateEmail(email));

        if (failure is not null)
            return failure;

        var user = User.Create(firstName, lastName, EmailValidator.NormalizeEmail(email), password);
        var result = _userRepository.Add(user);

        return result == ResponseResultType.AlreadyExists
            ? ResponseResult.Error(ResponseResultType.AlreadyExists, "Korisnik s tom email adresom već postoji.")
            : ResponseResult.FromRepository(result, "Registracija uspješna! Sada se možeš prijaviti.");
    }

    public ResponseResult Login(string email, string password)
    {
        if (!Validator.IsNotEmpty(email))
            return ResponseResult.ValidationError("Email ne smije biti prazan.");

        if (!Validator.IsNotEmpty(password))
            return ResponseResult.ValidationError("Lozinka ne smije biti prazna.");

        var user = _userRepository.GetByEmail(EmailValidator.NormalizeEmail(email));

        if (user == null)
            return ResponseResult.ValidationError("Korisnik s tom email adresom nije pronađen.");

        if (user.Password != password)
            return ResponseResult.ValidationError("Lozinka je pogrešna.");

        _session.Login(user);
        return ResponseResult.Success($"Dobrodošao/la, {user.FirstName} {user.LastName}!");
    }

    public void Logout() => _session.Logout();

    private static ResponseResult? FirstFailure(params ResponseResult[] results) =>
        results.FirstOrDefault(r => !r.IsSuccess);
}
