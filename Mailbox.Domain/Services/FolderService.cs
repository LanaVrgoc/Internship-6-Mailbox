using Mailbox.Data.Entities;
using Mailbox.Domain.Interfaces.Repositories;
using Mailbox.Domain.Interfaces.Services;
using Mailbox.Domain.Models;
using Mailbox.Domain.Validation;

namespace Mailbox.Domain.Services;

public class FolderService : IFolderService
{
    private readonly IUserRepository _userRepository;
    public FolderService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<FolderSummary> GetFolderSummaries(int userId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return [];

        return user.Folders
            .Select(f => new FolderSummary(
                f,
                totalCount: f.Items.Count,
                unreadCount: f.Items.Count(item => !item.IsRead)
            ))
            .ToList();
    }

    public List<Folder> GetFoldersForMove(int userId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return [];

        return user.Folders
            .Where(f => f.Type == Mailbox.Data.Enums.FolderType.Custom)
            .ToList();
    }

    public ResponseResult ValidateNewFolder(int userId, string name)
    {
        if (!Validator.IsNotEmpty(name))
            return ResponseResult.ValidationError("Naziv mape ne smije biti prazan.");

        if (!Validator.IsWithinLength(name.Trim(), 100))
            return ResponseResult.ValidationError("Naziv mape smije imati najviše 100 znakova.");

        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        if (user.Folders.Any(f => f.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
            return ResponseResult.ValidationError("Mapa s tim nazivom već postoji.");

        return ResponseResult.Valid();
    }

    public ResponseResult CreateFolder(int userId, string name)
    {
        var validationResult = ValidateNewFolder(userId, name);
        if (!validationResult.IsSuccess)
            return validationResult;

        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var newFolder = Folder.CreateCustom(userId, name);
        user.Folders.Add(newFolder);

        var result = _userRepository.Update(user);
        return ResponseResult.FromRepository(result, "Mapa je uspješno kreirana.");
    }

    public ResponseResult FindDeletableFolder(int userId, string name, out Folder? folder)
    {
        folder = null;

        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        folder = user.Folders.FirstOrDefault(f =>
            f.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (folder == null)
            return ResponseResult.ValidationError("Mapa nije pronađena.");

        if (folder.IsSystem)
            return ResponseResult.ValidationError("Sistemske mape se ne mogu obrisati.");

        return ResponseResult.Valid();
    }

    public ResponseResult DeleteFolder(int userId, int folderId)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            return ResponseResult.ValidationError("Korisnik nije pronađen.");

        var folder = user.Folders.FirstOrDefault(f => f.Id == folderId);
        if (folder == null)
            return ResponseResult.ValidationError("Mapa nije pronađena.");

        if (folder.IsSystem)
            return ResponseResult.ValidationError("Sistemske mape se ne mogu obrisati.");

        user.Folders.Remove(folder);
        var result = _userRepository.Update(user);
        return ResponseResult.FromRepository(result, "Mapa je uspješno obrisana.");
    }
}