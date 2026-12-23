using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

using Vibify.Common.Infrastructure.Features.Summarizers.Extensions;

namespace Vibify.Common.Infrastructure.Features.Summarizers.Helpers;

/// <summary>
/// Returns an empty response when the AI provider fails, so that content can be saved without a summary.
/// </summary>
internal class FallbackChatClient : DelegatingChatClient
{
	private readonly ILogger<FallbackChatClient> _logger;

	public FallbackChatClient(
		IChatClient innerClient,
		ILogger<FallbackChatClient> logger) : base(innerClient)
	{
		_logger = logger;
	}

	public override async Task<ChatResponse> GetResponseAsync(
		IEnumerable<ChatMessage> messages,
		ChatOptions? options = null,
		CancellationToken cancellationToken = default)
	{
		try
		{
			return await base.GetResponseAsync(messages, options, cancellationToken);
		}
		catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
		{
			_logger.SummaryNotGenerated(exception);

			return new();
		}
	}
}
