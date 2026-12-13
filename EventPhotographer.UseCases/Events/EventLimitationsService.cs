using EventPhotographer.Core;
using EventPhotographer.Core.Features.Events.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.UseCases.Events;

public class EventLimitationsService(
    AppDbContext db)
{
    const long MAX_BYTES = 20L * 1024 * 1024 * 1024; // 20 GB
    const int MAX_PARTICIPANTS = 20;

    public async Task<bool> CanUploadMediaAsync(Event @event)
    {
        var spaceUsed = await db.Media
            .Where(m => m.EventId == @event.Id)
            .SumAsync(m => m.Files.Sum(f => (long)f.FileSize));

        return spaceUsed < await GetAllowedSpaceForEvent(@event);
    }

    public async Task<bool> CanJoinNewParticipantAsync(Event @event)
    {
        var participantCount = await db.Participants
            .Where(p => p.EventId == @event.Id)
            .CountAsync();

        return participantCount < await GetAllowedParticipantsForEvent(@event);
    }

    public static bool IsEventUploadOpen(Event @event)
    {
        var now = DateTime.Now;

        return @event.StartDate <= now && @event.EndDate > now;
    }

    public async Task<long> GetAllowedSpaceForEvent(Event @event)
    {
        // TODO: calculations based on event tier.

        return MAX_BYTES;
    }

    public async Task<int> GetAllowedParticipantsForEvent(Event @event)
    {
        // TODO: calculations based on event tier.

        return MAX_PARTICIPANTS;
    }
}
