using Mailbox.Domain.Interfaces.Services;

namespace Mailbox.Domain.Factories;
public sealed record AppServices(
    IUserSession Session,
    IAuthService Auth,
    IFolderService Folders,
    IMailService Mail);
