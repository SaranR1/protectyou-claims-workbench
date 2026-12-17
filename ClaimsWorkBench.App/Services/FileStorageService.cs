using ClaimsWorkBench.App.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;

namespace ClaimsWorkBench.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _storagePath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _storagePath = Path.Combine(
            environment.ContentRootPath,
            "Storage",
            "ClaimDocuments");

        Directory.CreateDirectory(_storagePath);
    }

    public async Task<string> SaveFileAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var storageKey = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var filePath = GetSafePath(storageKey);

        await using var outputStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true);

        await fileStream.CopyToAsync(outputStream, cancellationToken);

        return storageKey;
    }

    public Task DeleteFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        var filePath = GetSafePath(storageKey);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }

    public Task<Stream?> GetFileAsync(
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        var filePath = GetSafePath(storageKey);

        Stream? stream = File.Exists(filePath)
            ? new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;

        return Task.FromResult(stream);
    }

    private string GetSafePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey) ||
            Path.GetFileName(storageKey) != storageKey)
        {
            throw new ArgumentException("Invalid storage key.");
        }

        return Path.Combine(_storagePath, storageKey);
    }
}