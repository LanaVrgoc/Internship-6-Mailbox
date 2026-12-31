using Mailbox.Data.Entities;
using Mailbox.Data.Enums;
using Mailbox.Domain.Factories;
using Mailbox.Domain.Models;
using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions.Mails;

public class MoveToFolderAction : IMenuAction
{
    private readonly AppServices _services;
    private readonly MailDetails _mail;
    private readonly Folder _folder;
    private readonly Action _onMoved;

    public MoveToFolderAction(AppServices services, MailDetails mail, Folder folder, Action onMoved)
    {
        _services = services;
        _mail = mail;
        _folder = folder;
        _onMoved = onMoved;
    }

    public string Description => _folder.Name;

    public bool Execute()
    {
        var result = _services.Mail.MoveMail(_services.Session.RequireUser().Id, _mail.Id, _folder.Id);

        Writer.Result(result);
        Reader.PressAnyKey();

        if (result.IsSuccess && _folder.Type != FolderType.Starred)
            _onMoved();

        return result.IsSuccess;
    }
}
