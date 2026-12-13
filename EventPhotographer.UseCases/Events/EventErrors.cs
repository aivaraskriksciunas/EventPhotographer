using EventPhotographer.UseCases.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.UseCases.Events;

public static class EventErrors
{
    public static readonly Error SpaceQuotaExceeded =
        new("Event.SpaceQuotaExceeded", ErrorType.BusinessLogicError);

    public static readonly Error ParticipantQuotaExceeded =
        new("Event.ParticipantQuotaExceeded", ErrorType.BusinessLogicError);
}