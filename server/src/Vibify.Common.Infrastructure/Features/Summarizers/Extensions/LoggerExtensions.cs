using Microsoft.Extensions.Logging;

namespace Vibify.Common.Infrastructure.Features.Summarizers.Extensions;

internal static partial class LoggerExtensions
{
	[LoggerMessage(LogLevel.Warning, "The AI provider failed, so the content is saved without a summary")]
	public static partial void SummaryNotGenerated(this ILogger logger, Exception exception);
}
