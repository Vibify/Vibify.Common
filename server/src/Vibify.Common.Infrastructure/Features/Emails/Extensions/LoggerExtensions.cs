using System.Net;

using Microsoft.Extensions.Logging;

namespace Vibify.Common.Infrastructure.Features.Emails.Extensions;

internal static partial class LoggerExtensions
{
	[LoggerMessage(LogLevel.Warning, "SendGrid did not accept the email: {StatusCode} {Details}")]
	public static partial void EmailNotSent(this ILogger logger, HttpStatusCode statusCode, string details);
}
