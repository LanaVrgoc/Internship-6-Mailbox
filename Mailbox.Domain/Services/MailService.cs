using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Models;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services;

public class MailService : IMailService
{
    private readonly IUserRepository _userRepository;
    private const int MaxSubjectLength = 200;
    private const int MaxBodyLength = 5000;

    public MailService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<MailListItem> GetFolderMails(int userId, Folder folder)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return [];

        return folder.Items
            .Select(item => new MailListItem(
                id: item.Id,
                participants: item.Message.Sender.Email,
                subject: item.Message.Subject,
                sentAt: DateTime.Now,
                isRead: item.IsRead,
                isStarred: item.IsStarred
            ))
            .ToList();
    }

    public MailDetails? OpenMail(int userId, int messageId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return null;

        var item = user.Folders
            .SelectMany(f => f.Items)
            .FirstOrDefault(i => i.MessageId == messageId);

        if (item == null)
            return null;

        var message = item.Message;
        var folder = user.Folders.FirstOrDefault(f => f.Id == item.FolderId);

        return new MailDetails(
            id: message.Id,
            sender: message.Sender.Email,
            senderId: message.SenderId,
            recipients: Array.Empty<string>(),
            sentAt: DateTime.Now,
            subject: message.Subject,
            body: message.Body,
            folderType: folder?.Type ?? FolderType.Inbox,
            isStarred: item.IsStarred,
            canReply: true
        );
    }

    public ResponseResult ValidateRecipients(int senderId, string input, out List<User> recipients)
    {
        recipients = [];

        if (!Validator.IsNotEmpty(input))
            return ResponseResult.ValidationError("Popis primatelja ne smije biti prazan.");

        var emailList = input.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(e => e.Trim())
            .ToList();

        if (emailList.Count == 0)
            return ResponseResult.ValidationError("Nije pronađen niti jedan ispravan email.");

        var foundUsers = _userRepository.GetByEmails(emailList);

        if (foundUsers.Count == 0)
            return ResponseResult.ValidationError("Niti jedan korisnik s danim email adresama nije pronađen.");

        var sender = _userRepository.GetById(senderId);
        if (sender != null && foundUsers.Contains(sender))
        {
            foundUsers.Remove(sender);
            if (foundUsers.Count == 0)
                return ResponseResult.ValidationError("Ne možete poslati poruku samima sebi.");
        }

        recipients = foundUsers;
        return ResponseResult.Valid();
    }

    public ResponseResult ValidateSubject(string subject)
    {
        if (!Validator.IsNotEmpty(subject))
            return ResponseResult.ValidationError("Naslov poruke ne smije biti prazan.");

        if (!Validator.IsWithinLength(subject, MaxSubjectLength))
            return ResponseResult.ValidationError($"Naslov poruke smije imati najviše {MaxSubjectLength} znakova.");

        return ResponseResult.Valid();
    }

    public ResponseResult ValidateBody(string body)
    {
        if (!Validator.IsNotEmpty(body))
            return ResponseResult.ValidationError("Sadržaj poruke ne smije biti prazan.");

        if (!Validator.IsWithinLength(body, MaxBodyLength))
            return ResponseResult.ValidationError($"Sadržaj poruke smije imati najviše {MaxBodyLength} znakova.");

        return ResponseResult.Valid();
    }

    public ResponseResult SendMail(int senderId, IReadOnlyCollection<int> recipientIds, string subject, string body)
    {
        var subjectValidation = ValidateSubject(subject);
        if (!subjectValidation.IsSuccess)
            return subjectValidation;

        var bodyValidation = ValidateBody(body);
        if (!bodyValidation.IsSuccess)
            return bodyValidation;

        if (recipientIds == null || recipientIds.Count == 0)
            return ResponseResult.ValidationError("Nije pronađen niti jedan primatelj.");

        var sender = _userRepository.GetById(senderId);
        if (sender == null)
            return ResponseResult.ValidationError("Pošiljač nije pronađen.");

        var message = new Message
        {
            Subject = subject.Trim(),
            Body = body.Trim(),
            SenderId = senderId,
            Sender = sender
        };

        var sentFolder = sender.Folders.FirstOrDefault(f => f.Type == FolderType.Sent);
        if (sentFolder == null)
            return ResponseResult.ValidationError("Mapa 'Poslano' nije pronađena.");

        var sentItem = new MailboxItem
        {
            Message = message,
            MessageId = message.Id,
            UserId = senderId,
            FolderId = sentFolder.Id,
            IsRead = true
        };
        sentFolder.Items.Add(sentItem);

        foreach (var recipientId in recipientIds)
        {
            var recipient = _userRepository.GetById(recipientId);
            if (recipient == null)
                continue;

            var inboxFolder = recipient.Folders.FirstOrDefault(f => f.Type == FolderType.Inbox);
            if (inboxFolder == null)
                continue;

            var recipientItem = new MailboxItem
            {
                Message = message,
                MessageId = message.Id,
                UserId = recipientId,
                FolderId = inboxFolder.Id,
                IsRead = false
            };
            inboxFolder.Items.Add(recipientItem);
        }

        var result = _userRepository.Update(sender);
        return ResponseResult.FromRepository(result, "Poruka je uspješno poslana.");
    }

    public ResponseResult ReplyToMail(int userId, int parentMessageId, string body)
    {
        var bodyValidation = ValidateBody(body);
        if (!bodyValidation.IsSuccess)
            return bodyValidation;

        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var parentItem = user.Folders
            .SelectMany(f => f.Items)
            .FirstOrDefault(i => i.MessageId == parentMessageId);

        if (parentItem == null)
            return ResponseResult.ValidationError("Izvorna poruka nije pronađena.");

        var parentMessage = parentItem.Message;
        var replySubject = BuildReplySubject(parentMessage.Subject);

        return SendMail(userId, [parentMessage.SenderId], replySubject, body);
    }

    public string BuildReplySubject(string subject)
    {
        if (subject.StartsWith("Re: "))
            return subject;
        return $"Re: {subject}";
    }

    public ResponseResult ToggleStar(int userId, int messageId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var item = user.Folders
            .SelectMany(f => f.Items)
            .FirstOrDefault(i => i.MessageId == messageId);

        if (item == null)
            return ResponseResult.ValidationError("Poruka nije pronađena.");

        item.IsStarred = !item.IsStarred;
        var result = _userRepository.Update(user);
        return ResponseResult.FromRepository(result, "Status zvijezde je ažuriran.");
    }

    public ResponseResult MoveMail(int userId, int messageId, int targetFolderId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var item = user.Folders
            .SelectMany(f => f.Items)
            .FirstOrDefault(i => i.MessageId == messageId);

        if (item == null)
            return ResponseResult.ValidationError("Poruka nije pronađena.");

        var targetFolder = user.Folders.FirstOrDefault(f => f.Id == targetFolderId);
        if (targetFolder == null)
            return ResponseResult.ValidationError("Ciljna mapa nije pronađena.");

        item.FolderId = targetFolderId;
        item.Folder = targetFolder;

        var result = _userRepository.Update(user);
        return ResponseResult.FromRepository(result, "Poruka je uspješno premještena.");
    }

    public ResponseResult DeleteMail(int userId, int messageId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var trashFolder = user.Folders.FirstOrDefault(f => f.Type == FolderType.Trash);
        if (trashFolder == null)
            return ResponseResult.ValidationError("Mapa 'Smeće' nije pronađena.");

        var item = user.Folders
            .SelectMany(f => f.Items)
            .FirstOrDefault(i => i.MessageId == messageId);

        if (item == null)
            return ResponseResult.ValidationError("Poruka nije pronađena.");

        if (item.FolderId == trashFolder.Id)
        {
            var currentFolder = user.Folders.FirstOrDefault(f => f.Id == item.FolderId);
            if (currentFolder != null)
                currentFolder.Items.Remove(item);
        }
        else
        {
            item.FolderId = trashFolder.Id;
            item.Folder = trashFolder;
        }

        var result = _userRepository.Update(user);
        return ResponseResult.FromRepository(result, "Poruka je obrisana.");
    }
}