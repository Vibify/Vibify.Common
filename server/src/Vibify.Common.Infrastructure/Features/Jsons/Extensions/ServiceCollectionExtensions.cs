using Vibify.Common.Infrastructure.Features.Jsons.Abstractions;
using Vibify.Common.Infrastructure.Features.Jsons.Helpers;

namespace Vibify.Common.Infrastructure.Features.Jsons.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddJsons()
		{
			serviceCollection.AddScoped<IJsonConverter, JsonConverter>();

			return serviceCollection;
		}
	}
}
