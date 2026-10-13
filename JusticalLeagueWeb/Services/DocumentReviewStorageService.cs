using System.Security.Cryptography;
using System.Text;
using JusticalLeagueWeb.Data;
using JusticalLeagueWeb.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace JusticalLeagueWeb.Services;

public sealed class DocumentReviewStorageService
{
    private const int MaxSavedReviewsPerUser = 25;
    private readonly ApplicationDbContext dbContext;
    private readonly IDataProtector documentProtector;
    private readonly IDataProtector reviewProtector;

    public DocumentReviewStorageService(ApplicationDbContext dbContext, IDataProtectionProvider protectionProvider)
    {
        this.dbContext = dbContext;
        documentProtector = protectionProvider.CreateProtector("JusticeLeague.DocumentReview.Document.v1");
        reviewProtector = protectionProvider.CreateProtector("JusticeLeague.DocumentReview.Result.v1");
    }

    public async Task EnsureCanStoreAsync(string userId)
    {
        if (await dbContext.DocumentReviewRecords.CountAsync(review => review.UserId == userId) >= MaxSavedReviewsPerUser)
        {
            throw new InvalidOperationException("You have reached the limit of 25 saved reviews. Delete a saved review before adding another.");
        }
    }

    public async Task SaveAsync(string userId, string fileName, byte[] document, string reviewText)
    {
        await EnsureCanStoreAsync(userId);

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".txt" => "text/plain",
            _ => throw new InvalidOperationException("Only PDF and text files can be saved.")
        };

        dbContext.DocumentReviewRecords.Add(new DocumentReviewRecord
        {
            UserId = userId,
            FileName = Path.GetFileName(fileName),
            ContentType = contentType,
            ProtectedDocument = documentProtector.Protect(document),
            ProtectedReview = reviewProtector.Protect(Encoding.UTF8.GetBytes(reviewText)),
            CreatedAt = DateTime.UtcNow
        });

        await dbContext.SaveChangesAsync();
    }

    public async Task<List<StoredDocumentReview>> GetForUserAsync(string userId)
    {
        var records = await dbContext.DocumentReviewRecords
            .AsNoTracking()
            .Where(review => review.UserId == userId)
            .OrderByDescending(review => review.CreatedAt)
            .Select(review => new
            {
                review.Id,
                review.FileName,
                review.CreatedAt,
                review.ProtectedReview
            })
            .ToListAsync();

        return records.Select(record => new StoredDocumentReview(
            record.Id,
            record.FileName,
            record.CreatedAt,
            UnprotectReview(record.ProtectedReview))).ToList();
    }

    public async Task<StoredDocumentFile?> GetDocumentAsync(int reviewId, string userId)
    {
        var record = await dbContext.DocumentReviewRecords
            .AsNoTracking()
            .SingleOrDefaultAsync(review => review.Id == reviewId && review.UserId == userId);

        if (record is null)
        {
            return null;
        }

        try
        {
            return new StoredDocumentFile(
                record.FileName,
                record.ContentType,
                documentProtector.Unprotect(record.ProtectedDocument));
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int reviewId, string userId)
    {
        var record = await dbContext.DocumentReviewRecords
            .SingleOrDefaultAsync(review => review.Id == reviewId && review.UserId == userId);

        if (record is null)
        {
            return false;
        }

        dbContext.DocumentReviewRecords.Remove(record);
        await dbContext.SaveChangesAsync();
        return true;
    }

    private string UnprotectReview(byte[] protectedReview)
    {
        try
        {
            return Encoding.UTF8.GetString(reviewProtector.Unprotect(protectedReview));
        }
        catch (CryptographicException)
        {
            return "This saved review could not be decrypted. The server's data-protection keys may have changed.";
        }
    }
}

public sealed record StoredDocumentReview(int Id, string FileName, DateTime CreatedAt, string ReviewText);

public sealed record StoredDocumentFile(string FileName, string ContentType, byte[] Contents);