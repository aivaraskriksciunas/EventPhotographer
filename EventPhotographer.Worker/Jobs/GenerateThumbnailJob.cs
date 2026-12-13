using Amazon.S3.Model;
using EasyNetQ;
using EventPhotographer.Core;
using EventPhotographer.Core.Features.Content.Entities;
using EventPhotographer.Core.Features.Content.Messages;
using EventPhotographer.Core.Features.Content.Services;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EventPhotographer.Worker.Jobs;

internal class GenerateThumbnailJob(
    AppDbContext db,
    MediaStorageService storageService,
    IBus bus)
{
    private const string MimeType = "image/png";

    public async Task ExecuteAsync(Guid mediaFileId)
    {
        MediaFile? mediaFile = mediaFile = await db.MediaFiles
            .Where(f => f.Id == mediaFileId)
            .Include(f => f.Media)
            .FirstOrDefaultAsync();
        if (mediaFile == null || !IsSupportedMimeType(mediaFile.MimeType))
        {
            return;
        }

        GetObjectResponse storageResponse;
        try
        {
            storageResponse = await storageService.GetFileAsync(mediaFile.Path);
        }
        catch (NoSuchKeyException)
        {
            // File doesn't exist in storage anymore
            return;
        }

        var tempDir = Path.Combine(Path.GetTempPath(), "EventPhotographer", "Thumbnails");
        Directory.CreateDirectory(tempDir);

        var inputPath = Path.Combine(tempDir, $"{Guid.NewGuid()}{Path.GetExtension(mediaFile.Path)}");
        var thumbPath = Path.Combine(tempDir, $"{Guid.NewGuid()}_thumbnail.png");
        var thumbStoragePath = $"thumbnails/{mediaFile.Id}.png";
        ulong thumbFileSize = 0;

        try
        {
            await using (var stream = File.Create(inputPath))
            {
                await storageResponse.ResponseStream.CopyToAsync(stream);
            }

            var psi = new ProcessStartInfo
            {
                FileName = "/usr/bin/ffmpeg",
                Arguments = $"-y -i \"{inputPath}\" -vf \"scale=300:300:force_original_aspect_ratio=increase,crop=300:300\" -frames:v 1 \"{thumbPath}\"",
                RedirectStandardError = true,
                UseShellExecute = false,
            };

            using var process = Process.Start(psi)!;
            var stderr = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();
            if (process.ExitCode != 0)
            {
                throw new Exception($"FFmpeg exited with code {process.ExitCode}. Stderr: {stderr}");
            }

            await using var thumbStream = File.OpenRead(thumbPath);
            thumbFileSize = (ulong)thumbStream.Length;

            await storageService.UploadFile(thumbStream, MimeType, thumbStoragePath);
        }
        finally
        {
            File.Delete(inputPath);
            File.Delete(thumbPath);
        }

        var thumbnailFile = new MediaFile
        {
            Media = mediaFile.Media,
            MimeType = MimeType,
            FileType = MediaFileType.Thumbnail,
            FileSize = thumbFileSize,
            Path = thumbStoragePath,
        };

        await db.AddAsync(thumbnailFile);
        await db.SaveChangesAsync();

        await bus.PubSub.PublishAsync(new UploadedFileThumbnailGeneratedMessage
        {
            MediaId = thumbnailFile.MediaId,
            ThumbnailFileId = thumbnailFile.Id,
        });
    }

    private bool IsSupportedMimeType(string mimeType)
    {
        return FileContentTypeReader.IsImage(mimeType)
            || FileContentTypeReader.IsVideo(mimeType);
    }
}
