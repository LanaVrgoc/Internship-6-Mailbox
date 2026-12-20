namespace Mailbox.Domain.Enums;

public enum ResponseResultType
{
    Success,
    NotFound,
    AlreadyExists,
    NoChanges,
    ValidationError,
    DatabaseError
}