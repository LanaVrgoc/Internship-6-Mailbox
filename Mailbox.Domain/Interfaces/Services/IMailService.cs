using Mailbox.Data.Entities;
using Mailbox.Domain.Models;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Interfaces.Services;

public interface IMailService
{
    List<MailListItem> GetFolderMails(int userId, Folder folder);
    MailDetails? OpenMail(int userId, int messageId);
    ResponseResult ValidateRecipients(int senderId, string input, out List<User> recipients);
    ResponseResult ValidateSubject(string subject);
    ResponseResult ValidateBody(string body);
    ResponseResult SendMail(int senderId, IReadOnlyCollection<int> recipientIds, string subject, string body);
    ResponseResult ReplyToMail(int userId, int parentMessageId, string body);
    string BuildReplySubject(string subject);
    ResponseResult ToggleStar(int userId, int messageId);
    ResponseResult MoveMail(int userId, int messageId, int targetFolderId);
    ResponseResult DeleteMail(int userId, int messageId);
}
