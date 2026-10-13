using System.Security.Cryptography;
using JusticalLeagueWeb.Data;
using JusticalLeagueWeb.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace JusticalLeagueWeb.Services;

public sealed class AssistanceRequestAttachmentStorageService
{
    private readonly ApplicationDbContext dbContext;
    private readonly IDataProtector attachmentProtector;

    public AssistanceRequestAttachmentStorageService(ApplicationDbContext dbContext, IDataProtectionProvider protectionProvider)
    {
        this.dbContext = dbContext;
        attachmentProtector = protectionProvider.CreateProtector("JusticeLeague.AssistanceRequestAttachment.v1");
    }

    public async Task AddAsync(int requestId, string userId, string fileName, byte[] contents)
    {
        if (!await dbContext.AssistanceRequests.AnyAsync(request => request.Id == requestId && request.UserId == userId))
        {
            throw new InvalidOperationException("The assistance request could not be found for this account.");
        }

        var contentType = ValidateFile(fileName, contents);

        dbContext.AssistanceRequestAttachments.Add(new AssistanceRequestAttachment
        {
            AssistanceRequestId = requestId,
            UserId = userId,
            FileName = Path.GetFileName(fileName),
            ContentType = contentType,
            ProtectedContents = attachmentProtector.Protect(contents),
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();
    }

    public static string ValidateFile(string fileName, byte[] contents)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".pdf" when IsPdf(contents) => "application/pdf",
            ".jpg" or ".jpeg" when IsJpeg(contents) => "image/jpeg",
            ".png" when IsPng(contents) => "image/png",
            _ => throw new InvalidOperationException("The file does not match a supported PDF, JPG, or PNG type.")
        };
    }

    public async Task<List<AssistanceAttachmentInfo>> ListForUserAsync(string userId)
    {
        return await dbContext.AssistanceRequestAttachments
            .AsNoTracking()
            .Where(attachment => attachment.UserId == userId)
            .OrderBy(attachment => attachment.Id)
            .Select(attachment => new AssistanceAttachmentInfo(
                attachment.Id,
                attachment.AssistanceRequestId,
                attachment.FileName,
                attachment.CreatedAt))
            .ToListAsync();
    }

    public async Task<List<AssistanceAttachmentInfo>> ListForRequestAsync(int requestId)
    {
        return await dbContext.AssistanceRequestAttachments
            .AsNoTracking()
            .Where(attachment => attachment.AssistanceRequestId == requestId)
            .OrderBy(attachment => attachment.Id)
            .Select(attachment => new AssistanceAttachmentInfo(
                attachment.Id,
                attachment.AssistanceRequestId,
                attachment.FileName,
                attachment.CreatedAt))
            .ToListAsync();
    }

    public async Task<StoredAssistanceAttachment?> GetAsync(int attachmentId, string userId, bool administrator)
    {
        var record = await dbContext.AssistanceRequestAttachments
            .AsNoTracking()
            .Where(attachment => attachment.Id == attachmentId)
            .Join(
                dbContext.AssistanceRequests,
                attachment => attachment.AssistanceRequestId,
                request => request.Id,
                (attachment, request) => new { Attachment = attachment, request.UserId })
            .SingleOrDefaultAsync();

        if (record is null || (!administrator && record.UserId != userId))
        {
            return null;
        }

        try
        {
            return new StoredAssistanceAttachment(
                record.Attachment.FileName,
                record.Attachment.ContentType,
                attachmentProtector.Unprotect(record.Attachment.ProtectedContents));
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    private static bool IsPdf(byte[] contents) => contents.AsSpan().StartsWith("%PDF-"u8);

    private static bool IsJpeg(byte[] contents) => contents.Length >= 3
        && contents[0] == 0xFF && contents[1] == 0xD8 && contents[2] == 0xFF;

    private static bool IsPng(byte[] contents) => contents.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
}

public sealed record AssistanceAttachmentInfo(int Id, int AssistanceRequestId, string FileName, DateTime CreatedAt);

public sealed record StoredAssistanceAttachment(string FileName, string ContentType, byte[] Contents);