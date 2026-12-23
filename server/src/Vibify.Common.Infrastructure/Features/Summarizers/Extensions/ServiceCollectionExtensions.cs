using Anthropic;

using Microsoft.Extensions.AI;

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
				.AsIChatClient(options.Model));

			return serviceCollection;
		}
	}
}
