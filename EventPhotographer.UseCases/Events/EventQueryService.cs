using EventPhotographer.Core;
using EventPhotographer.Core.Features.Events.Entities;
using EventPhotographer.Core.Features.Users.Entities;
using EventPhotographer.UseCases.Common;
using EventPhotographer.UseCases.Common.Authorization;
using EventPhotographer.UseCases.Common.Queries;
using EventPhotographer.UseCases.Events.Authorization;
using Microsoft.EntityFrameworkCore;

namespace EventPhotographer.UseCases.Events;

public record GetUserEventsQuery : PagedQuery, IQuery<PagedResult<EventDetailModel>>
{
    public required User User { get; init; }
}

public record EventDetailModel
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public int ParticipantCount { get; init; }
    public ulong SpaceUsed { get; init; }
    public int MediaCount { get; init; }
}

public class EventQueryService(
    AppDbContext db,
    EventAccess eventAccess)
{
    public async Task<Result<EventDetailModel>> GetDetailedEventAsync(Guid id, User user)
    {
        var authorized = await eventAccess.GetEventAsync(id, user);
        if (!authorized.IsSuccess)
        {
            return authorized.Error;
        }

        return await db.Events
            .Where(e => e.Id == id)
            .SelectDetailedModel()
            .FirstAsync();
    }

    public async Task<Result<PagedResult<EventDetailModel>>> GetEventListAsync(
        GetUserEventsQuery query, 
        CancellationToken cancellationToken = default)
    {
        return await db.Events.Where(e => e.UserId == query.User.Id)
            .SelectDetailedModel()
            .OrderByDescending(e => e.StartDate)
            .ThenBy(e => e.Id)
            .ToPagedResultAsync(query, cancellationToken);
    }

}

file static class Extensions
{
    public static IQueryable<EventDetailModel> SelectDetailedModel(this IQueryable<Event> query)
    {
        return query
            .Select(e => new EventDetailModel
            {
                Id = e.Id,
                Name = e.Name,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                ParticipantCount = e.Participants.Count(p => p.HasUploaded),
                MediaCount = e.Media.Count,
                SpaceUsed = (ulong)e.Media.Sum(m => m.Files.Sum(f => (long)f.FileSize))
            });
    }
}