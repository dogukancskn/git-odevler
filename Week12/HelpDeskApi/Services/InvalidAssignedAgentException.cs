using System;

namespace HelpDeskApi.Services;

public class InvalidAssignedAgentException(string message):Exception(message)
{

}
