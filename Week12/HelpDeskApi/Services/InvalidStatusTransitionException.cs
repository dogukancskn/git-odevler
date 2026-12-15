using System;

namespace HelpDeskApi.Services;

public class InvalidStatusTransitionException : Exception
{
    public InvalidStatusTransitionException(
        string currentStatus,
        string requestedStatus
    ) : base($"'{currentStatus}' durumundan '{requestedStatus}' durumuna geçiş yapılamaz.")
    {
    }
}
