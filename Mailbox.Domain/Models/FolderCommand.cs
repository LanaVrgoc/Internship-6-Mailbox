namespace Mailbox.Domain.Models;

public enum FolderCommandKind
{
    Create,
    Delete
}
public record FolderCommand(FolderCommandKind Kind, string FolderName);
