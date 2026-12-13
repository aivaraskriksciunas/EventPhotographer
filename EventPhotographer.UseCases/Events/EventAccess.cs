using EventPhotographer.Core;
using EventPhotographer.Core.Features.Events.Entities;
using EventPhotographer.Core.Features.Users.Entities;
using EventPhotographer.UseCases.Common;
using EventPhotographer.UseCases.Common.Authorization;
using EventPhotographer.UseCases.Events.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.UseCases.Events;

public class EventAccess(
    AppDbContext db,
    AuthorizationService authorizationService)
{
    public async Task<Result<Event>> GetEventAsync(Guid id, User user)
    {
        var @event = await db.Events.FindAsync(id);
        if (@event is null)
        {
            return Error.NotFound;
        }

        var authResult = await authorizationService.AuthorizeAsync(user, @event, new ManageEventRequirement());
        if (!authResult.IsAuthorized)
        {
            return authResult;
        }

        return @event;
    }
}
