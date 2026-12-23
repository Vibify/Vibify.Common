using Anthropic;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

using Vibify.Common.Infrastructure.Features.Summarizers.Helpers;
using Vibify.Common.Infrastructure.Features.Summarizers.Models;

namespace Vibify.Common.Infrastructure.Features.Summarizers.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddSummarizers(IConfiguration configuration)
		{
			serviceCollection.AddValidatedOptions<AnthropicOptions>(AnthropicOptions.SectionName);
			var options = configuration.GetOptions<AnthropicOptions>(AnthropicOptions.SectionName);

			serviceCollection.AddChatClient(new AnthropicClient { ApiKey = options.ApiKey }
				.AsIChatClient(options.Model))
				.Use((innerClient, serviceProvider) => new FallbackChatClient(
					innerClient,
					serviceProvider.GetRequiredService<ILogger<FallbackChatClient>>()));

			return serviceCollection;
		}
	}
}
