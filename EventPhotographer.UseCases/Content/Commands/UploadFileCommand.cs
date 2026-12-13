using EasyNetQ;
using EventPhotographer.Core;
using EventPhotographer.Core.Features.Content.Entities;
using EventPhotographer.Core.Features.Content.Messages;
using EventPhotographer.Core.Features.Content.Services;
using EventPhotographer.Core.Features.Events.Entities;
using EventPhotographer.UseCases.Common;
using EventPhotographer.UseCases.Common.Commands;
using EventPhotographer.UseCases.Events;
using FluentValidation;

namespace EventPhotographer.UseCases.Content.Commands;

public record UploadFileCommand : ICommand<MediaFile>
{
    public required Event Event { get; init; }
    public Participant? Participant { get; init; }
    public MediaType MediaType { get; init; } = MediaType.UserUpload;
    public required Stream Stream { get; init; }
    public required FileContentTypeInfo FileContentTypeInfo { get; init; }
}

public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator()
    {
        RuleFor(x => x.Event).NotNull();
        RuleFor(x => x.Participant)
            .Must((command, participant)
                => participant == null || participant.EventId == command.Event.Id);
    }
}

internal class UploadFileHandler(
    AppDbContext dbContext,
    MediaStorageService mediaStorageService,
    EventLimitationsService eventLimitations,
    IBus bus)
    : ICommandHandler<UploadFileCommand, MediaFile>
{
    public async Task<Result<MediaFile>> HandleAsync(UploadFileCommand command, CancellationToken cancellationToken = default)
    {
        var media = new Media
        {
            Event = command.Event,
            Participant = command.Participant,
            UploadToken = Guid.NewGuid(),
            Type = command.MediaType,
        };

        if (command.MediaType == MediaType.UserUpload)
        {
            media.Status = MediaStatus.NeedsValidation;

            // Validate if we have not reached the quota
            if (await eventLimitations.CanUploadMediaAsync(command.Event) == false)
            {
                return EventErrors.SpaceQuotaExceeded;
            }
        }

        // Upload file to storage
        var fileLength = (ulong)command.Stream.Length;
        var path = await mediaStorageService.UploadFile(
            command.Stream,
            command.FileContentTypeInfo.MimeType,
            Guid.NewGuid().ToString() + command.FileContentTypeInfo.Extension
        );

        var mediaFile = new MediaFile
        {
            Media = media,
            MimeType = command.FileContentTypeInfo.MimeType,
            Path = path,
            FileSize = fileLength,
        };

        await dbContext.AddAsync(media, cancellationToken);
        await dbContext.AddAsync(mediaFile, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (media.Type == MediaType.UserUpload)
        {
            await bus.PubSub.PublishAsync(new ValidateUploadedFileMessage { MediaFileId = mediaFile.Id }, cancellationToken);
        }

        return mediaFile;
    }
}