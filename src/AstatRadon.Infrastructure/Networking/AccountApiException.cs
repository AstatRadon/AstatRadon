using System;
using System.Net;

namespace AstatRadon.Infrastructure.Networking;

public sealed class AccountApiException(HttpStatusCode status, string message) : InvalidOperationException(message)
{
	public HttpStatusCode StatusCode { get; } = status;
}
