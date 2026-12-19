using System;

namespace HelpDeskApi.Services;

public class TicketForbiddenException : Exception
{
    public TicketForbiddenException()
      : base("Bu işlem için yetkiniz bulunmamaktadır.")
    {
    }
}
